// ZarinCall .NET SDK
// هسته — تنها فایلی که درخواست HTTP ارسال می‌کند
// https://www.zarincall.ir

using System.Net.Http.Headers;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace ZarinCall;

/// <summary>هسته‌ی ارسال درخواست به وب‌سرویس زرین کال</summary>
public static class ZarinCallClient
{
    private static readonly HttpClient Http = CreateClient();

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,

        // متن فارسی بدون escape ارسال شود
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    };

    private static HttpClient CreateClient()
    {
        var handler = new HttpClientHandler();

        if (!ZarinCallConfig.SslVerify)
        {
            handler.ServerCertificateCustomValidationCallback =
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
        }

        // مقدار Timeout فقط با CancellationTokenSource کنترل می‌شود تا سقف ۱۰۰ ثانیه‌ای HttpClient زودتر قطع نکند
        return new HttpClient(handler) { Timeout = Timeout.InfiniteTimeSpan };
    }

    /// <summary>ارسال درخواست POST</summary>
    /// <param name="url">آدرس کامل و ثابت سرویس</param>
    /// <param name="body">بدنه‌ی درخواست</param>
    /// <param name="timeoutSeconds">مقدار Timeout به ثانیه؛ null یعنی مقدار سراسری</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    public static Task<T> SendAsync<T>(
        string url,
        object body,
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
        where T : ApiResult, new()
        => SendAsync<T>(HttpMethod.Post, url, body, timeoutSeconds, cancellationToken);

    /// <summary>ارسال درخواست GET یا POST</summary>
    /// <param name="method">متد HTTP</param>
    /// <param name="url">آدرس کامل و ثابت سرویس</param>
    /// <param name="input">ورودی سرویس؛ در POST بدنه‌ی JSON و در GET پارامترهای آدرس</param>
    /// <param name="timeoutSeconds">مقدار Timeout به ثانیه؛ null یعنی مقدار سراسری</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    public static async Task<T> SendAsync<T>(
        HttpMethod method,
        string url,
        object input,
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
        where T : ApiResult, new()
    {
        // ۱) نمونه‌ی خروجی — قبل از try ساخته می‌شود و در هر شرایطی همین برگردانده می‌شود
        var result = new T { R_Message = DefaultMessage };

        try
        {
            // ۲) ارتباط با سرور
            var timeout = TimeSpan.FromSeconds(timeoutSeconds ?? ZarinCallConfig.TimeoutSeconds);

            using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cts.CancelAfter(timeout);

            var isGet = method == HttpMethod.Get;
            using var request = new HttpRequestMessage(method, isGet ? url + ToQuery(input) : url);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", ZarinCallConfig.Token);
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            // درخواست GET بدنه و هدر Content-Type ندارد
            if (!isGet)
            {
                request.Content = new StringContent(
                    JsonSerializer.Serialize(input, JsonOptions), Encoding.UTF8, "application/json");
            }

            using var response = await Http.SendAsync(request, cts.Token);

            // پاسخ سرور، با هر کد HTTP، همان‌طور که رسیده برگردانده می‌شود
            // JSON نامعتبر یا بدون R_Success → استثنا → catch
            var raw = await response.Content.ReadAsStringAsync(cts.Token);

            // تنها پاسخ متنی، Connection/Check است که با ok شروع می‌شود؛ متن آن در R_Message می‌آید
            var text = raw.Trim().Trim('"');
            var isText = url.EndsWith("/Connection/Check", StringComparison.Ordinal)
                && text.StartsWith("ok", StringComparison.OrdinalIgnoreCase);
            var answer = isText ? null : JsonNode.Parse(raw) as JsonObject;

            if (!isText && answer?["R_Success"]?.GetValueKind() is not (JsonValueKind.True or JsonValueKind.False))
            {
                throw new JsonException("پاسخ سرور قالب استاندارد ندارد.");
            }

            // پر کردن result — آخرین دستور داخل try
            result = isText
                ? new T { R_Success = true, R_Message = text }
                : answer.Deserialize<T>(JsonOptions)!;
        }
        catch (Exception ex)
        {
            // ۳) هر خطایی (اتصال، Timeout، لغو، JSON نامعتبر) — فقط R_Message پر می‌شود
            result = new T { R_Message = string.IsNullOrWhiteSpace(ex.Message) ? ex.GetType().Name : ex.Message };
        }

        // ۴) تنها نقطه‌ی بازگشت
        return result;
    }

    /// <summary>تبدیل ورودی GET به query string؛ پارامتر بدون مقدار ارسال نمی‌شود</summary>
    private static string ToQuery(object input)
    {
        var fields = JsonSerializer.SerializeToNode(input, JsonOptions)!.AsObject()
            .Select(field => $"{field.Key}={Uri.EscapeDataString(field.Value!.ToString())}");
        var query = string.Join("&", fields);

        return query.Length > 0 ? "?" + query : "";
    }

    /// <summary>پیام پیش‌فرض خطا پیش از دریافت پاسخ سرور</summary>
    private const string DefaultMessage = "درخواست ناموفق بود.";
}

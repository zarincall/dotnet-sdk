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
    public static Task<ApiResult<T>> SendAsync<T>(
        string url,
        object body,
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
        => SendAsync<T>(HttpMethod.Post, url, body, timeoutSeconds, cancellationToken);

    /// <summary>ارسال درخواست GET یا POST</summary>
    /// <param name="method">متد HTTP</param>
    /// <param name="url">آدرس کامل و ثابت سرویس</param>
    /// <param name="input">ورودی سرویس؛ در POST بدنه‌ی JSON و در GET پارامترهای آدرس</param>
    /// <param name="timeoutSeconds">مقدار Timeout به ثانیه؛ null یعنی مقدار سراسری</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    public static async Task<ApiResult<T>> SendAsync<T>(
        HttpMethod method,
        string url,
        object input,
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
    {
        // ۱) نمونه‌ی خروجی — قبل از try ساخته می‌شود و در هر شرایطی همین برگردانده می‌شود
        var result = ApiResult<T>.Fail(DefaultMessage);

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

            // پاسخ سرور، با هر کد HTTP، به قالب استاندارد تبدیل می‌شود
            // JSON نامعتبر یا خارج از قالب → استثنا → catch
            var raw = await response.Content.ReadAsStringAsync(cts.Token);

            // تنها پاسخ متنی، Connection/Check است که با ok شروع می‌شود و فیلد R_Success ندارد
            var text = raw.Trim().Trim('"');
            var isText = typeof(T) == typeof(string) && text.StartsWith("ok", StringComparison.OrdinalIgnoreCase);
            var node = isText ? new JsonObject { ["R_Success"] = true } : JsonNode.Parse(raw);
            if (node is not JsonObject root || !root.ContainsKey("R_Success"))
            {
                throw new JsonException("پاسخ سرور قالب استاندارد ندارد.");
            }

            var success = root["R_Success"]?.GetValue<bool>() ?? false;
            var code = root["R_Code"]?.GetValue<int>() ?? 0;
            var message = root["R_Message"]?.GetValue<string>();

            // اگر پیام خالی بود، متن خطای سرویس جای آن می‌نشیند
            if (string.IsNullOrWhiteSpace(message))
            {
                message = root["R_Error"]?.GetValue<string>();
            }

            // کاربر هرگز نباید خطای بی‌پیام ببیند
            if (string.IsNullOrWhiteSpace(message))
            {
                message = success ? null : DefaultMessage;
            }

            // هر فیلدی به‌جز چهار فیلد وضعیت، نتیجه‌ی سرویس است
            foreach (var field in StatusFields)
            {
                root.Remove(field);
            }

            var data = success && root.Count > 0 ? root.Deserialize<T>(JsonOptions) : default;
            if (isText)
            {
                data = (T)(object)text;
            }

            // پر کردن result — آخرین دستور داخل try
            result = new ApiResult<T>(success, code, message, data);
        }
        catch (Exception ex)
        {
            // ۳) هر خطایی (اتصال، Timeout، لغو، JSON نامعتبر) — فقط Message پر می‌شود
            result = result with
            {
                Message = string.IsNullOrWhiteSpace(ex.Message) ? ex.GetType().Name : ex.Message
            };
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

    /// <summary>پیام پیش‌فرض خطا وقتی سرویس پیامی نداده باشد</summary>
    private const string DefaultMessage = "درخواست ناموفق بود.";

    /// <summary>چهار فیلد وضعیت پاسخ؛ بقیه‌ی فیلدها نتیجه‌ی سرویس هستند</summary>
    private static readonly string[] StatusFields = ["R_Success", "R_Code", "R_Error", "R_Message"];
}

// ZarinCall .NET SDK
// هسته — تنها فایلی که درخواست HTTP ارسال می‌کند
// https://www.zarincall.ir

using System.Net.Http.Headers;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace ZarinCall;

/// <summary>هسته‌ی ارسال درخواست به وب‌سرویس زرین کال</summary>
public static class ZarinCallClient
{
    /// <summary>پیام پیش‌فرض خطا وقتی سرویس پیامی نداده باشد</summary>
    private const string DefaultMessage = "درخواست ناموفق بود.";

    /// <summary>چهار فیلد وضعیت پاسخ؛ بقیه‌ی فیلدها نتیجه‌ی سرویس هستند</summary>
    private static readonly string[] StatusFields = ["R_Success", "R_Code", "R_Error", "R_Message"];

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,

        // متن فارسی بدون escape ارسال شود
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,

        // پارامتر اختیاری بدون مقدار ارسال نشود
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    /// <summary>تنها نمونه‌ی HttpClient در کل SDK</summary>
    private static readonly HttpClient Http = CreateClient();

    private static HttpClient CreateClient()
    {
        var handler = new HttpClientHandler();

        if (!ZarinCallConfig.SslVerify)
        {
            handler.ServerCertificateCustomValidationCallback =
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
        }

        return new HttpClient(handler)
        {
            // مهلت پاسخ هر درخواست در SendAsync تعیین می‌شود، نه در HttpClient
            Timeout = Timeout.InfiniteTimeSpan
        };
    }

    /// <summary>ارسال درخواست به وب‌سرویس‌های زرین کال</summary>
    /// <typeparam name="T">نوع نتیجه‌ی سرویس</typeparam>
    /// <param name="url">آدرس کامل و ثابت سرویس</param>
    /// <param name="body">بدنه‌ی درخواست</param>
    /// <param name="timeoutSeconds">مهلت پاسخ به ثانیه — از سرویس می‌آید؛ null یعنی مقدار سراسری</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    /// <returns>نتیجه‌ی استاندارد؛ در هیچ شرایطی استثنا پرتاب نمی‌شود</returns>
    public static async Task<ApiResult<T>> SendAsync<T>(
        string url,
        object body,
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

            using var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", ZarinCallConfig.Token);
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            request.Content = new StringContent(
                JsonSerializer.Serialize(body, JsonOptions), Encoding.UTF8, "application/json");

            using var response = await Http.SendAsync(request, cts.Token);

            // پاسخ سرور، با هر کد HTTP، به قالب استاندارد تبدیل می‌شود
            // JSON نامعتبر یا خارج از قالب → استثنا → catch
            var raw = await response.Content.ReadAsStringAsync(cts.Token);
            if (JsonNode.Parse(raw) is not JsonObject root || !root.ContainsKey("R_Success"))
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

            // پر کردن result — آخرین دستور داخل try
            result = new ApiResult<T>(success, code, message, data);
        }
        catch (Exception ex)
        {
            // ۳) هر خطایی (اتصال، مهلت پاسخ، لغو، JSON نامعتبر) — فقط Message پر می‌شود
            result = result with
            {
                Message = string.IsNullOrWhiteSpace(ex.Message) ? ex.GetType().Name : ex.Message
            };
        }

        // ۴) تنها نقطه‌ی بازگشت
        return result;
    }
}

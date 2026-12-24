// ZarinCall .NET SDK
// بررسی اعتبار نشست
// https://www.zarincall.ir

namespace ZarinCall.Services;

/// <summary>بررسی معتبر بودن یک نشست</summary>
public static class ConnectionIsValidService
{
    private const string Url = "https://ws.zarincall.ir/apiv2/Connection/IsValid";

    /// <summary>مهلت پیش‌فرض این سرویس به ثانیه — سرویس سبک، از تنظیم سراسری</summary>
    private static int DefaultTimeoutSeconds => ZarinCallConfig.TimeoutSeconds;

    /// <summary>بررسی معتبر بودن یک نشست</summary>
    /// <param name="id">شناسه‌ی نشست</param>
    /// <param name="timeoutSeconds">مهلت پاسخ به ثانیه؛ null = پیش‌فرض این سرویس (۳۰ ثانیه، سرویس سبک)</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    /// <returns>نتیجه در Success؛ این سرویس Data ندارد</returns>
    public static Task<ApiResult<object>> PostAsync(
        string id,
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
    {
        var body = new
        {
            ID = id
        };

        return ZarinCallClient.SendAsync<object>(
            Url, body, timeoutSeconds ?? DefaultTimeoutSeconds, cancellationToken);
    }
}

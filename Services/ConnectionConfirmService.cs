// ZarinCall .NET SDK
// تایید نشست
// https://www.zarincall.ir

using System.Text.Json.Serialization;

namespace ZarinCall.Services;

/// <summary>نتیجه‌ی سرویس تایید نشست</summary>
/// <param name="ID">شناسه‌ی نشست</param>
public sealed record ConnectionConfirmData(
    [property: JsonPropertyName("ID")] string? ID);

/// <summary>تایید توکن موقت با کد پیامک‌شده و دریافت شناسه‌ی نشست</summary>
public static class ConnectionConfirmService
{
    private const string Url = "https://ws.zarincall.ir/apiv2/Connection/Confirm";

    /// <summary>مهلت پیش‌فرض این سرویس به ثانیه — سرویس سبک، از تنظیم سراسری</summary>
    private static int DefaultTimeoutSeconds => ZarinCallConfig.TimeoutSeconds;

    /// <summary>تایید توکن موقت با کد پیامک‌شده و دریافت شناسه‌ی نشست</summary>
    /// <param name="token">توکن موقت دریافت‌شده از سرویس Connection/New</param>
    /// <param name="verifyCode">کد پیامک‌شده به کاربر</param>
    /// <param name="timeoutSeconds">مهلت پاسخ به ثانیه؛ null = پیش‌فرض این سرویس (۳۰ ثانیه، سرویس سبک)</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    /// <returns>شناسه‌ی نشست در Data.ID</returns>
    public static Task<ApiResult<ConnectionConfirmData>> PostAsync(
        string token,
        string verifyCode,
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
    {
        var body = new
        {
            Token = token,
            VerifyCode = verifyCode
        };

        return ZarinCallClient.SendAsync<ConnectionConfirmData>(
            Url, body, timeoutSeconds ?? DefaultTimeoutSeconds, cancellationToken);
    }
}

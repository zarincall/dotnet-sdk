// ZarinCall .NET SDK
// تایید نشست
// https://www.zarincall.ir

using System.Text.Json.Serialization;

namespace ZarinCall.Services;

/// <summary>نتیجه‌ی سرویس تایید نشست</summary>
public sealed record ConnectionConfirmData : ApiResult
{
    /// <summary>شناسه‌ی نشست</summary>
    [JsonPropertyName("ID")]
    public string? ID { get; init; }
}

/// <summary>تایید توکن موقت با کد پیامک‌شده و دریافت شناسه‌ی نشست</summary>
public static class ConnectionConfirmService
{
    private const string Url = "https://ws.zarincall.ir/apiv2/Connection/Confirm";

    /// <summary>تایید توکن موقت با کد پیامک‌شده و دریافت شناسه‌ی نشست</summary>
    /// <param name="token">توکن موقت دریافت‌شده از سرویس Connection/New</param>
    /// <param name="verifyCode">کد پیامک‌شده به کاربر</param>
    /// <param name="timeoutSeconds">مقدار Timeout به ثانیه؛ null یعنی مقدار سراسری</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    /// <returns>شناسه‌ی نشست در ID</returns>
    public static Task<ConnectionConfirmData> PostAsync(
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
            Url, body, timeoutSeconds, cancellationToken);
    }
}

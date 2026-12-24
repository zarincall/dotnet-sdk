// ZarinCall .NET SDK
// ارسال کد تایید تلفنی (OTP)
// https://www.zarincall.ir

using System.Text.Json.Serialization;

namespace ZarinCall.Services;

/// <summary>نتیجه‌ی ارسال کد تایید تلفنی</summary>
/// <param name="MsgID">شناسه‌ی پیام صوتی</param>
public sealed record MessageSendOTPData(
    [property: JsonPropertyName("MsgID")] string? MsgID);

/// <summary>خواندن کد تایید برای گیرنده با تماس تلفنی</summary>
public static class MessageSendOTPService
{
    private const string Url = "https://ws.zarincall.ir/apiv2/Message/SendOTP";

    /// <param name="code">کد تاییدی که برای گیرنده خوانده می‌شود</param>
    /// <param name="number">شماره‌ی موبایل یا تلفن ثابت گیرنده با صفر ابتدایی</param>
    /// <param name="timeoutSeconds">مقدار Timeout به ثانیه؛ null یعنی مقدار سراسری</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    /// <returns>شناسه‌ی پیام در Data.MsgID</returns>
    public static Task<ApiResult<MessageSendOTPData>> PostAsync(
        string code,
        string number,
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
    {
        var body = new
        {
            Code = code,
            Number = number
        };

        return ZarinCallClient.SendAsync<MessageSendOTPData>(
            Url, body, timeoutSeconds, cancellationToken);
    }
}

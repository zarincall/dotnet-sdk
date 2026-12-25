// ZarinCall .NET SDK
// ارسال کد تایید تلفنی (OTP)
// https://www.zarincall.ir

using System.Text.Json.Serialization;

namespace ZarinCall.Services;

/// <summary>نتیجه‌ی ارسال کد تایید تلفنی</summary>
public sealed record MessageSendOTPData : ApiResult
{
    /// <summary>شناسه‌ی پیام صوتی</summary>
    [JsonPropertyName("MsgID")]
    public string? MsgID { get; init; }
}

/// <summary>خواندن کد تایید برای گیرنده با تماس تلفنی</summary>
public static class MessageSendOTPService
{
    private const string Url = "https://ws.zarincall.ir/apiv2/Message/SendOTP";

    /// <param name="code">کد تاییدی که برای گیرنده خوانده می‌شود</param>
    /// <param name="number">شماره‌ی موبایل یا تلفن ثابت گیرنده با صفر ابتدایی</param>
    /// <param name="timeoutSeconds">مقدار Timeout به ثانیه؛ null یعنی مقدار سراسری</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    /// <returns>شناسه‌ی پیام در MsgID</returns>
    public static Task<MessageSendOTPData> PostAsync(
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

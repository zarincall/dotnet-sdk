// ZarinCall .NET SDK
// ارسال کد تایید با پیش‌اعلان (OTP2)
// https://www.zarincall.ir

using System.Text.Json.Serialization;

namespace ZarinCall.Services;

/// <summary>نتیجه‌ی سرویس ارسال کد تایید با پیش‌اعلان (OTP2)</summary>
/// <param name="MsgID">شناسه‌ی پیام صوتی</param>
public sealed record MessageSendOTP2Data(
    [property: JsonPropertyName("MsgID")] string? MsgID);

/// <summary>پخش پیام صوتی دلخواه پیش از خواندن کد تایید</summary>
public static class MessageSendOTP2Service
{
    private const string Url = "https://ws.zarincall.ir/apiv2/Message/SendOTP2";

    /// <summary>مهلت پیش‌فرض این سرویس به ثانیه — سرویس سبک، از تنظیم سراسری</summary>
    private static int DefaultTimeoutSeconds => ZarinCallConfig.TimeoutSeconds;

    /// <summary>پخش پیام صوتی دلخواه پیش از خواندن کد تایید</summary>
    /// <remarks>این سرویس تماس واقعی برقرار می‌کند و اعتبار حساب شما را مصرف می‌کند.</remarks>
    /// <param name="voiceId">شناسه‌ی فایل صوتی پیش‌اعلان</param>
    /// <param name="code">کد تاییدی که برای گیرنده خوانده می‌شود</param>
    /// <param name="number">شماره‌ی موبایل یا تلفن ثابت گیرنده با صفر ابتدایی</param>
    /// <param name="timeoutSeconds">مهلت پاسخ به ثانیه؛ null = پیش‌فرض این سرویس (۳۰ ثانیه، سرویس سبک)</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    /// <returns>شناسه‌ی پیام در Data.MsgID</returns>
    public static Task<ApiResult<MessageSendOTP2Data>> PostAsync(
        string voiceId,
        string code,
        string number,
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
    {
        var body = new
        {
            VoiceId = voiceId,
            Code = code,
            Number = number
        };

        return ZarinCallClient.SendAsync<MessageSendOTP2Data>(
            Url, body, timeoutSeconds ?? DefaultTimeoutSeconds, cancellationToken);
    }
}

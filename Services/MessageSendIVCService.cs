// ZarinCall .NET SDK
// ارسال پیام صوتی تعاملی
// https://www.zarincall.ir

using System.Text.Json.Serialization;

namespace ZarinCall.Services;

/// <summary>نتیجه‌ی سرویس ارسال پیام صوتی تعاملی</summary>
/// <param name="MsgID">شناسه‌ی پیام صوتی</param>
public sealed record MessageSendIVCData(
    [property: JsonPropertyName("MsgID")] string? MsgID);

/// <summary>تماس تعاملی با دریافت عدد از مخاطب و ارسال پیامک</summary>
public static class MessageSendIVCService
{
    private const string Url = "https://ws.zarincall.ir/apiv2/Message/SendIVC";

    /// <summary>مهلت پیش‌فرض این سرویس به ثانیه — ارسال گروهی و پردازش فهرست گیرندگان</summary>
    private static int DefaultTimeoutSeconds => 120;

    /// <summary>تماس تعاملی با دریافت عدد از مخاطب و ارسال پیامک</summary>
    /// <remarks>این سرویس تماس واقعی برقرار می‌کند و اعتبار حساب شما را مصرف می‌کند.</remarks>
    /// <param name="voiceId">شناسه‌ی فایل صوتی</param>
    /// <param name="numbers">فهرست شماره‌ی گیرندگان با صفر ابتدایی</param>
    /// <param name="digit">عدد تعاملی که مخاطب شماره‌گیری می‌کند</param>
    /// <param name="sms">متن پیامک تعاملی</param>
    /// <param name="timeoutSeconds">مهلت پاسخ به ثانیه؛ null = پیش‌فرض این سرویس (۱۲۰ ثانیه، به دلیل ارسال گروهی و پردازش فهرست گیرندگان)</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    /// <returns>شناسه‌ی پیام در Data.MsgID</returns>
    public static Task<ApiResult<MessageSendIVCData>> PostAsync(
        string voiceId,
        IReadOnlyList<string> numbers,
        int digit,
        string sms,
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
    {
        var body = new
        {
            VoiceId = voiceId,
            Numbers = numbers,
            Digit = digit,
            Sms = sms
        };

        return ZarinCallClient.SendAsync<MessageSendIVCData>(
            Url, body, timeoutSeconds ?? DefaultTimeoutSeconds, cancellationToken);
    }
}

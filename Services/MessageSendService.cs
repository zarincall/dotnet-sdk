// ZarinCall .NET SDK
// ارسال پیام صوتی
// https://www.zarincall.ir

using System.Text.Json.Serialization;

namespace ZarinCall.Services;

/// <summary>نتیجه‌ی سرویس ارسال پیام صوتی</summary>
/// <param name="MsgID">شناسه‌ی پیام صوتی</param>
public sealed record MessageSendData(
    [property: JsonPropertyName("MsgID")] string? MsgID);

/// <summary>ارسال پیام صوتی به یک یا چند گیرنده</summary>
public static class MessageSendService
{
    private const string Url = "https://ws.zarincall.ir/apiv2/Message/Send";

    /// <summary>مهلت پیش‌فرض این سرویس به ثانیه — ارسال گروهی و پردازش فهرست گیرندگان</summary>
    private static int DefaultTimeoutSeconds => 120;

    /// <summary>ارسال پیام صوتی به یک یا چند گیرنده</summary>
    /// <remarks>این سرویس تماس واقعی برقرار می‌کند و اعتبار حساب شما را مصرف می‌کند.</remarks>
    /// <param name="voiceId">شناسه‌ی فایل صوتی</param>
    /// <param name="numbers">فهرست شماره‌ی گیرندگان با صفر ابتدایی</param>
    /// <param name="timeoutSeconds">مهلت پاسخ به ثانیه؛ null = پیش‌فرض این سرویس (۱۲۰ ثانیه، به دلیل ارسال گروهی و پردازش فهرست گیرندگان)</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    /// <returns>شناسه‌ی پیام در Data.MsgID</returns>
    public static Task<ApiResult<MessageSendData>> PostAsync(
        string voiceId,
        IReadOnlyList<string> numbers,
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
    {
        var body = new
        {
            VoiceId = voiceId,
            Numbers = numbers
        };

        return ZarinCallClient.SendAsync<MessageSendData>(
            Url, body, timeoutSeconds ?? DefaultTimeoutSeconds, cancellationToken);
    }
}

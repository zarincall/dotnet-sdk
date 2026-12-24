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

    /// <summary>ارسال پیام صوتی به یک یا چند گیرنده</summary>
    /// <remarks>این سرویس تماس واقعی برقرار می‌کند و اعتبار حساب شما را مصرف می‌کند.</remarks>
    /// <param name="voiceId">شناسه‌ی فایل صوتی</param>
    /// <param name="numbers">فهرست شماره‌ی گیرندگان با صفر ابتدایی</param>
    /// <param name="timeoutSeconds">مقدار Timeout به ثانیه؛ null یعنی مقدار سراسری</param>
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
            Url, body, timeoutSeconds, cancellationToken);
    }

    /// <summary>ارسال پیام صوتی با متد GET</summary>
    /// <remarks>کلید در آدرس ارسال می‌شود و ممکن است در لاگ سرور یا پروکسی بماند؛ PostAsync پیشنهاد می‌شود.</remarks>
    /// <param name="voiceId">شناسه‌ی فایل صوتی</param>
    /// <param name="numbers">شماره‌ی گیرنده با صفر ابتدایی</param>
    /// <param name="timeoutSeconds">مقدار Timeout به ثانیه؛ null یعنی مقدار سراسری</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    /// <returns>شناسه‌ی پیام در Data.MsgID</returns>
    public static Task<ApiResult<MessageSendData>> GetAsync(
        string voiceId,
        string numbers,
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
    {
        var query = new
        {
            apikey = ZarinCallConfig.Token,
            voiceId,
            numbers
        };

        return ZarinCallClient.SendAsync<MessageSendData>(
            HttpMethod.Get, Url, query, timeoutSeconds, cancellationToken);
    }
}

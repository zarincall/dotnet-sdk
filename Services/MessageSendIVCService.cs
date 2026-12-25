// ZarinCall .NET SDK
// ارسال پیام صوتی تعاملی
// https://www.zarincall.ir

using System.Text.Json.Serialization;

namespace ZarinCall.Services;

/// <summary>نتیجه‌ی سرویس ارسال پیام صوتی تعاملی</summary>
public sealed record MessageSendIVCData : ApiResult
{
    /// <summary>شناسه‌ی پیام صوتی</summary>
    [JsonPropertyName("MsgID")]
    public string? MsgID { get; init; }
}

/// <summary>تماس تعاملی با دریافت عدد از مخاطب و ارسال پیامک</summary>
public static class MessageSendIVCService
{
    private const string Url = "https://ws.zarincall.ir/apiv2/Message/SendIVC";

    /// <summary>تماس تعاملی با دریافت عدد از مخاطب و ارسال پیامک</summary>
    /// <remarks>این سرویس تماس واقعی برقرار می‌کند و اعتبار حساب شما را مصرف می‌کند.</remarks>
    /// <param name="voiceId">شناسه‌ی فایل صوتی</param>
    /// <param name="numbers">فهرست شماره‌ی گیرندگان با صفر ابتدایی</param>
    /// <param name="digit">عدد تعاملی که مخاطب شماره‌گیری می‌کند</param>
    /// <param name="sms">متن پیامک تعاملی</param>
    /// <param name="timeoutSeconds">مقدار Timeout به ثانیه؛ null یعنی مقدار سراسری</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    /// <returns>شناسه‌ی پیام در MsgID</returns>
    public static Task<MessageSendIVCData> PostAsync(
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
            Url, body, timeoutSeconds, cancellationToken);
    }

    /// <summary>تماس تعاملی با متد GET</summary>
    /// <remarks>کلید در آدرس ارسال می‌شود و ممکن است در لاگ سرور یا پروکسی بماند؛ PostAsync پیشنهاد می‌شود.</remarks>
    /// <param name="voiceId">شناسه‌ی فایل صوتی</param>
    /// <param name="numbers">شماره‌ی گیرنده با صفر ابتدایی</param>
    /// <param name="digit">عدد تعاملی که مخاطب شماره‌گیری می‌کند</param>
    /// <param name="sms">متن پیامک تعاملی</param>
    /// <param name="timeoutSeconds">مقدار Timeout به ثانیه؛ null یعنی مقدار سراسری</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    /// <returns>شناسه‌ی پیام در MsgID</returns>
    public static Task<MessageSendIVCData> GetAsync(
        string voiceId,
        string numbers,
        int digit,
        string? sms = null,
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
    {
        var query = new
        {
            apikey = ZarinCallConfig.Token,
            voiceId,
            numbers,
            digit,
            sms
        };

        return ZarinCallClient.SendAsync<MessageSendIVCData>(
            HttpMethod.Get, Url, query, timeoutSeconds, cancellationToken);
    }
}

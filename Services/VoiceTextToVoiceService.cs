// ZarinCall .NET SDK
// تبدیل متن به فایل صوتی
// https://www.zarincall.ir

using System.Text.Json.Serialization;

namespace ZarinCall.Services;

/// <summary>نتیجه‌ی سرویس تبدیل متن به فایل صوتی</summary>
/// <param name="VoiceID">شناسه‌ی فایل صوتی؛ وقتی SaveDays بزرگ‌تر از صفر باشد</param>
/// <param name="VoiceBase64">محتوای فایل صوتی به‌صورت Base64؛ وقتی SaveDays صفر باشد</param>
public sealed record VoiceTextToVoiceData(
    [property: JsonPropertyName("VoiceID")] string? VoiceID,
    [property: JsonPropertyName("VoiceBase64")] string? VoiceBase64);

/// <summary>ساخت فایل صوتی از متن با گوینده‌ی آقا یا خانم</summary>
public static class VoiceTextToVoiceService
{
    private const string Url = "https://ws.zarincall.ir/apiv2/Voice/TextToVoice";

    /// <summary>مهلت پیش‌فرض این سرویس به ثانیه — پردازش و تبدیل متن به صوت</summary>
    private static int DefaultTimeoutSeconds => 120;

    /// <summary>ساخت فایل صوتی از متن با گوینده‌ی آقا یا خانم</summary>
    /// <param name="title">عنوان فایل صوتی</param>
    /// <param name="gender">گوینده: آقا = 1، خانم = 2</param>
    /// <param name="text">متن فایل صوتی</param>
    /// <param name="saveDays">مدت نگه‌داری فایل به روز؛ 0 یعنی فقط تبدیل</param>
    /// <param name="speechType">موتور تبدیل متن به صوت: هوش مصنوعی = 1، نسل قبل = 2</param>
    /// <param name="timeoutSeconds">مهلت پاسخ به ثانیه؛ null = پیش‌فرض این سرویس (۱۲۰ ثانیه، به دلیل پردازش و تبدیل متن به صوت)</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    /// <returns>شناسه‌ی فایل در Data.VoiceID یا محتوای آن در Data.VoiceBase64</returns>
    public static Task<ApiResult<VoiceTextToVoiceData>> PostAsync(
        string title,
        int gender,
        string text,
        int saveDays,
        int speechType,
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
    {
        var body = new
        {
            Title = title,
            Gender = gender,
            Text = text,
            SaveDays = saveDays,
            SpeechType = speechType
        };

        return ZarinCallClient.SendAsync<VoiceTextToVoiceData>(
            Url, body, timeoutSeconds ?? DefaultTimeoutSeconds, cancellationToken);
    }
}

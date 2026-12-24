// ZarinCall .NET SDK
// ارسال پیام صوتی هوشمند
// https://www.zarincall.ir

using System.Text.Json.Serialization;

namespace ZarinCall.Services;

/// <summary>نتیجه‌ی سرویس ارسال پیام صوتی هوشمند</summary>
/// <param name="MsgIDs">شناسه‌های پیام صوتی</param>
public sealed record MessageSendSmartData(
    [property: JsonPropertyName("MsgIDs")] IReadOnlyList<string>? MsgIDs);

/// <summary>پیام صوتی هوشمند برای یک گیرنده</summary>
/// <param name="Text">متن پیام صوتی همین گیرنده</param>
/// <param name="Number">شماره‌ی موبایل یا تلفن ثابت گیرنده با صفر ابتدایی</param>
/// <param name="Gender">گوینده: آقا = 1، خانم = 2</param>
/// <param name="SpeechType">موتور تبدیل متن به صوت: هوش مصنوعی = 1، نسل قبل = 2</param>
/// <param name="Digit">عدد تعاملی که مخاطب شماره‌گیری می‌کند</param>
/// <param name="Sms">متن پیامک تعاملی</param>
public sealed record SmartModel(
    [property: JsonPropertyName("Text")] string Text,
    [property: JsonPropertyName("Number")] string Number,
    [property: JsonPropertyName("Gender")] int Gender,
    [property: JsonPropertyName("SpeechType")] int SpeechType,
    [property: JsonPropertyName("Digit")] int Digit,
    [property: JsonPropertyName("Sms")] string? Sms = null);

/// <summary>تبدیل متن اختصاصی هر گیرنده به صوت و برقراری تماس</summary>
public static class MessageSendSmartService
{
    private const string Url = "https://ws.zarincall.ir/apiv2/Message/SendSmart";

    /// <summary>مهلت پیش‌فرض این سرویس به ثانیه — تبدیل متن هر گیرنده به صوت</summary>
    private static int DefaultTimeoutSeconds => 120;

    /// <summary>تبدیل متن اختصاصی هر گیرنده به صوت و برقراری تماس</summary>
    /// <remarks>این سرویس تماس واقعی برقرار می‌کند و اعتبار حساب شما را مصرف می‌کند.</remarks>
    /// <param name="data">فهرست پیام‌ها؛ برای هر گیرنده یک عضو</param>
    /// <param name="timeoutSeconds">مهلت پاسخ به ثانیه؛ null = پیش‌فرض این سرویس (۱۲۰ ثانیه، به دلیل تبدیل متن هر گیرنده به صوت)</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    /// <returns>شناسه‌ی پیام‌ها در Data.MsgIDs</returns>
    public static Task<ApiResult<MessageSendSmartData>> PostAsync(
        IReadOnlyList<SmartModel> data,
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
    {
        var body = new
        {
            Data = data
        };

        return ZarinCallClient.SendAsync<MessageSendSmartData>(
            Url, body, timeoutSeconds ?? DefaultTimeoutSeconds, cancellationToken);
    }
}

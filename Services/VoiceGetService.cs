// ZarinCall .NET SDK
// دریافت مشخصات فایل صوتی
// https://www.zarincall.ir

using System.Text.Json.Serialization;

namespace ZarinCall.Services;

/// <summary>نتیجه‌ی سرویس دریافت مشخصات فایل صوتی</summary>
public sealed record VoiceGetData : ApiResult
{
    /// <summary>مشخصات فایل صوتی</summary>
    [JsonPropertyName("Data")]
    public VoiceDataModel? Data { get; init; }
}

/// <summary>مشخصات یک فایل صوتی</summary>
/// <param name="VoiceID">شناسه‌ی فایل صوتی</param>
/// <param name="AddDate">تاریخ درج (میلادی)</param>
/// <param name="AddDateFarsi">تاریخ درج (شمسی)</param>
/// <param name="Title">عنوان فایل صوتی</param>
/// <param name="Duration">مدت فایل صوتی به ثانیه</param>
/// <param name="VoiceStatus">وضعیت فایل صوتی: 0، 2 یا 3</param>
/// <param name="MediaTypeName">نوع محتوای فایل</param>
/// <param name="DataSize">حجم فایل به بایت</param>
/// <param name="StoreForEver">وضعیت ذخیره‌ی بلندمدت</param>
public sealed record VoiceDataModel(
    [property: JsonPropertyName("VoiceID")] string? VoiceID,
    [property: JsonPropertyName("AddDate")] string? AddDate,
    [property: JsonPropertyName("AddDateFarsi")] string? AddDateFarsi,
    [property: JsonPropertyName("Title")] string? Title,
    [property: JsonPropertyName("Duration")] int Duration,
    [property: JsonPropertyName("VoiceStatus")] int VoiceStatus,
    [property: JsonPropertyName("MediaTypeName")] string? MediaTypeName,
    [property: JsonPropertyName("DataSize")] long DataSize,
    [property: JsonPropertyName("StoreForEver")] bool StoreForEver);

/// <summary>مشخصات یک فایل صوتی ذخیره‌شده</summary>
public static class VoiceGetService
{
    private const string Url = "https://ws.zarincall.ir/apiv2/Voice/Get";

    /// <summary>مشخصات یک فایل صوتی ذخیره‌شده</summary>
    /// <param name="voiceId">شناسه‌ی فایل صوتی</param>
    /// <param name="timeoutSeconds">مقدار Timeout به ثانیه؛ null یعنی مقدار سراسری</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    /// <returns>مشخصات فایل در Data</returns>
    public static Task<VoiceGetData> PostAsync(
        string voiceId,
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
    {
        var body = new
        {
            VoiceID = voiceId
        };

        return ZarinCallClient.SendAsync<VoiceGetData>(
            Url, body, timeoutSeconds, cancellationToken);
    }
}

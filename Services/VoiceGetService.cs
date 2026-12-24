// ZarinCall .NET SDK
// دریافت مشخصات فایل صوتی
// https://www.zarincall.ir

using System.Text.Json.Serialization;

namespace ZarinCall.Services;

/// <summary>نتیجه‌ی سرویس دریافت مشخصات فایل صوتی</summary>
/// <param name="Data">مشخصات فایل صوتی</param>
public sealed record VoiceGetData(
    [property: JsonPropertyName("Data")] VoiceDataModel? Data);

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

    /// <summary>مهلت پیش‌فرض این سرویس به ثانیه — سرویس سبک، از تنظیم سراسری</summary>
    private static int DefaultTimeoutSeconds => ZarinCallConfig.TimeoutSeconds;

    /// <summary>مشخصات یک فایل صوتی ذخیره‌شده</summary>
    /// <param name="voiceId">شناسه‌ی فایل صوتی</param>
    /// <param name="timeoutSeconds">مهلت پاسخ به ثانیه؛ null = پیش‌فرض این سرویس (۳۰ ثانیه، سرویس سبک)</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    /// <returns>مشخصات فایل در Data.Data</returns>
    public static Task<ApiResult<VoiceGetData>> PostAsync(
        string voiceId,
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
    {
        var body = new
        {
            VoiceID = voiceId
        };

        return ZarinCallClient.SendAsync<VoiceGetData>(
            Url, body, timeoutSeconds ?? DefaultTimeoutSeconds, cancellationToken);
    }
}

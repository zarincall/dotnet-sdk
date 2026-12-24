// ZarinCall .NET SDK
// دریافت محتوای فایل صوتی
// https://www.zarincall.ir

using System.Text.Json.Serialization;

namespace ZarinCall.Services;

/// <summary>نتیجه‌ی سرویس دریافت محتوای فایل صوتی</summary>
/// <param name="FileName">نام فایل صوتی</param>
/// <param name="FileByteBase64">محتوای فایل صوتی به‌صورت Base64</param>
public sealed record VoiceDownloadData(
    [property: JsonPropertyName("FileName")] string? FileName,
    [property: JsonPropertyName("FileByteBase64")] string? FileByteBase64);

/// <summary>دریافت نام و محتوای Base64 فایل صوتی</summary>
public static class VoiceDownloadService
{
    private const string Url = "https://ws.zarincall.ir/apiv2/Voice/Download";

    /// <summary>مهلت پیش‌فرض این سرویس به ثانیه — دریافت فایل حجیم</summary>
    private static int DefaultTimeoutSeconds => 120;

    /// <summary>دریافت نام و محتوای Base64 فایل صوتی</summary>
    /// <param name="voiceId">شناسه‌ی فایل صوتی</param>
    /// <param name="timeoutSeconds">مهلت پاسخ به ثانیه؛ null = پیش‌فرض این سرویس (۱۲۰ ثانیه، به دلیل دریافت فایل حجیم)</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    /// <returns>نام فایل در Data.FileName و محتوای آن در Data.FileByteBase64</returns>
    public static Task<ApiResult<VoiceDownloadData>> PostAsync(
        string voiceId,
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
    {
        var body = new
        {
            VoiceId = voiceId
        };

        return ZarinCallClient.SendAsync<VoiceDownloadData>(
            Url, body, timeoutSeconds ?? DefaultTimeoutSeconds, cancellationToken);
    }
}

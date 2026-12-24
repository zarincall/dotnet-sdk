// ZarinCall .NET SDK
// بارگذاری فایل صوتی
// https://www.zarincall.ir

using System.Text.Json.Serialization;

namespace ZarinCall.Services;

/// <summary>نتیجه‌ی سرویس بارگذاری فایل صوتی</summary>
/// <param name="VoiceID">شناسه‌ی فایل صوتی</param>
public sealed record VoiceUploadBase64Data(
    [property: JsonPropertyName("VoiceID")] string? VoiceID);

/// <summary>بارگذاری فایل صوتی با محتوای Base64</summary>
public static class VoiceUploadBase64Service
{
    private const string Url = "https://ws.zarincall.ir/apiv2/Voice/UploadBase64";

    /// <summary>مهلت پیش‌فرض این سرویس به ثانیه — ارسال فایل حجیم</summary>
    private static int DefaultTimeoutSeconds => 120;

    /// <summary>بارگذاری فایل صوتی با محتوای Base64</summary>
    /// <param name="fileName">نام فایل همراه با پسوند</param>
    /// <param name="fileByteBase64">محتوای فایل به‌صورت Base64</param>
    /// <param name="timeoutSeconds">مهلت پاسخ به ثانیه؛ null = پیش‌فرض این سرویس (۱۲۰ ثانیه، به دلیل ارسال فایل حجیم)</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    /// <returns>شناسه‌ی فایل صوتی در Data.VoiceID</returns>
    public static Task<ApiResult<VoiceUploadBase64Data>> PostAsync(
        string fileName,
        string fileByteBase64,
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
    {
        var body = new
        {
            FileName = fileName,
            FileByteBase64 = fileByteBase64
        };

        return ZarinCallClient.SendAsync<VoiceUploadBase64Data>(
            Url, body, timeoutSeconds ?? DefaultTimeoutSeconds, cancellationToken);
    }

    /// <summary>بارگذاری فایل صوتی از روی مسیر فایل</summary>
    /// <param name="filePath">مسیر فایل صوتی روی سرور شما</param>
    /// <param name="timeoutSeconds">مهلت پاسخ به ثانیه؛ null = پیش‌فرض این سرویس (۱۲۰ ثانیه، به دلیل ارسال فایل حجیم)</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    /// <returns>شناسه‌ی فایل صوتی در Data.VoiceID</returns>
    public static Task<ApiResult<VoiceUploadBase64Data>> PostAsync(
        string filePath,
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
    {
        var body = new FileBody(filePath);

        return ZarinCallClient.SendAsync<VoiceUploadBase64Data>(
            Url, body, timeoutSeconds ?? DefaultTimeoutSeconds, cancellationToken);
    }

    /// <summary>
    /// بدنه‌ی بارگذاری از روی مسیر فایل.
    /// فایل هنگام ساخت JSON در هسته خوانده می‌شود؛ پس خطای خواندن فایل هم در Message برمی‌گردد.
    /// </summary>
    private sealed class FileBody(string filePath)
    {
        public string FileName => Path.GetFileName(filePath);

        public string FileByteBase64 => Convert.ToBase64String(File.ReadAllBytes(filePath));
    }
}

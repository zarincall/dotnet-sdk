// ZarinCall .NET SDK
// دریافت محتوای فایل صوتی
// https://www.zarincall.ir

using System.Text.Json.Serialization;

namespace ZarinCall.Services;

/// <summary>نتیجه‌ی سرویس دریافت محتوای فایل صوتی</summary>
public sealed record VoiceDownloadData : ApiResult
{
    /// <summary>نام فایل صوتی</summary>
    [JsonPropertyName("FileName")]
    public string? FileName { get; init; }

    /// <summary>محتوای فایل صوتی به‌صورت Base64</summary>
    [JsonPropertyName("FileByteBase64")]
    public string? FileByteBase64 { get; init; }
}

/// <summary>دریافت نام و محتوای Base64 فایل صوتی</summary>
public static class VoiceDownloadService
{
    private const string Url = "https://ws.zarincall.ir/apiv2/Voice/Download";

    /// <summary>دریافت نام و محتوای Base64 فایل صوتی</summary>
    /// <param name="voiceId">شناسه‌ی فایل صوتی</param>
    /// <param name="timeoutSeconds">مقدار Timeout به ثانیه؛ null یعنی مقدار سراسری</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    /// <returns>نام فایل در FileName و محتوای آن در FileByteBase64</returns>
    public static Task<VoiceDownloadData> PostAsync(
        string voiceId,
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
    {
        var body = new
        {
            VoiceId = voiceId
        };

        return ZarinCallClient.SendAsync<VoiceDownloadData>(
            Url, body, timeoutSeconds, cancellationToken);
    }
}

// ZarinCall .NET SDK
// حذف فایل صوتی
// https://www.zarincall.ir

namespace ZarinCall.Services;

/// <summary>حذف یک فایل صوتی ذخیره‌شده</summary>
public static class VoiceDeleteService
{
    private const string Url = "https://ws.zarincall.ir/apiv2/Voice/Delete";

    /// <summary>مهلت پیش‌فرض این سرویس به ثانیه — سرویس سبک، از تنظیم سراسری</summary>
    private static int DefaultTimeoutSeconds => ZarinCallConfig.TimeoutSeconds;

    /// <summary>حذف یک فایل صوتی ذخیره‌شده</summary>
    /// <remarks>این سرویس فایل صوتی را از حساب شما حذف می‌کند؛ پیش از فراخوانی از درستی شناسه مطمئن شوید.</remarks>
    /// <param name="voiceId">شناسه‌ی فایل صوتی</param>
    /// <param name="timeoutSeconds">مهلت پاسخ به ثانیه؛ null = پیش‌فرض این سرویس (۳۰ ثانیه، سرویس سبک)</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    /// <returns>نتیجه در Success؛ این سرویس Data ندارد</returns>
    public static Task<ApiResult<object>> PostAsync(
        string voiceId,
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
    {
        var body = new
        {
            VoiceID = voiceId
        };

        return ZarinCallClient.SendAsync<object>(
            Url, body, timeoutSeconds ?? DefaultTimeoutSeconds, cancellationToken);
    }
}

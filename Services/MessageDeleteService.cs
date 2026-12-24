// ZarinCall .NET SDK
// حذف پیام صوتی
// https://www.zarincall.ir

namespace ZarinCall.Services;

/// <summary>حذف یک پیام ارسالی</summary>
public static class MessageDeleteService
{
    private const string Url = "https://ws.zarincall.ir/apiv2/Message/Delete";

    /// <summary>مهلت پیش‌فرض این سرویس به ثانیه — سرویس سبک، از تنظیم سراسری</summary>
    private static int DefaultTimeoutSeconds => ZarinCallConfig.TimeoutSeconds;

    /// <summary>حذف یک پیام ارسالی</summary>
    /// <remarks>این سرویس پیام را از حساب شما حذف می‌کند؛ پیش از فراخوانی از درستی شناسه مطمئن شوید.</remarks>
    /// <param name="msgId">شناسه‌ی پیام صوتی</param>
    /// <param name="timeoutSeconds">مهلت پاسخ به ثانیه؛ null = پیش‌فرض این سرویس (۳۰ ثانیه، سرویس سبک)</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    /// <returns>نتیجه در Success؛ این سرویس Data ندارد</returns>
    public static Task<ApiResult<object>> PostAsync(
        string msgId,
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
    {
        var body = new
        {
            MsgID = msgId
        };

        return ZarinCallClient.SendAsync<object>(
            Url, body, timeoutSeconds ?? DefaultTimeoutSeconds, cancellationToken);
    }
}

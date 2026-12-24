// ZarinCall .NET SDK
// انتقال اعتبار به کاربر
// https://www.zarincall.ir

namespace ZarinCall.Services;

/// <summary>انتقال پالس از حساب کسب‌وکار به کاربر زیرمجموعه</summary>
public static class UserTransferPulseService
{
    private const string Url = "https://ws.zarincall.ir/apiv2/User/TransferPulse";

    /// <summary>مهلت پیش‌فرض این سرویس به ثانیه — سرویس سبک، از تنظیم سراسری</summary>
    private static int DefaultTimeoutSeconds => ZarinCallConfig.TimeoutSeconds;

    /// <summary>انتقال پالس از حساب کسب‌وکار به کاربر زیرمجموعه</summary>
    /// <remarks>این سرویس اعتبار را از حساب شما منتقل می‌کند؛ پیش از فراخوانی، شناسه‌ی کاربر و مقدار پالس را بررسی کنید.</remarks>
    /// <param name="userId">شناسه‌ی کاربر گیرنده‌ی اعتبار</param>
    /// <param name="pulseAmount">مقدار پالس برای انتقال</param>
    /// <param name="description">شرح انتقال</param>
    /// <param name="timeoutSeconds">مهلت پاسخ به ثانیه؛ null = پیش‌فرض این سرویس (۳۰ ثانیه، سرویس سبک)</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    /// <returns>نتیجه در Success؛ این سرویس Data ندارد</returns>
    public static Task<ApiResult<object>> PostAsync(
        string userId,
        int pulseAmount,
        string description,
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
    {
        var body = new
        {
            UserID = userId,
            PulseAmount = pulseAmount,
            Description = description
        };

        return ZarinCallClient.SendAsync<object>(
            Url, body, timeoutSeconds ?? DefaultTimeoutSeconds, cancellationToken);
    }
}

// ZarinCall .NET SDK
// ایجاد نشست
// https://www.zarincall.ir

using System.Text.Json.Serialization;

namespace ZarinCall.Services;

/// <summary>نتیجه‌ی سرویس ایجاد نشست</summary>
/// <param name="Token">توکن موقت</param>
public sealed record ConnectionNewData(
    [property: JsonPropertyName("Token")] string? Token);

/// <summary>ایجاد توکن موقت برای اتصال سامانه‌ی شما به زرین کال</summary>
public static class ConnectionNewService
{
    private const string Url = "https://ws.zarincall.ir/apiv2/Connection/New";

    /// <summary>مهلت پیش‌فرض این سرویس به ثانیه — سرویس سبک، از تنظیم سراسری</summary>
    private static int DefaultTimeoutSeconds => ZarinCallConfig.TimeoutSeconds;

    /// <summary>ایجاد توکن موقت برای اتصال سامانه‌ی شما به زرین کال</summary>
    /// <param name="businessId">شناسه‌ی کسب‌وکار؛ از پشتیبانی زرین کال دریافت می‌شود</param>
    /// <param name="userId">شناسه‌ی کاربر</param>
    /// <param name="mobile">شماره‌ی موبایل کاربر</param>
    /// <param name="description">شرح اتصال</param>
    /// <param name="timeoutSeconds">مهلت پاسخ به ثانیه؛ null = پیش‌فرض این سرویس (۳۰ ثانیه، سرویس سبک)</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    /// <returns>توکن موقت در Data.Token</returns>
    public static Task<ApiResult<ConnectionNewData>> PostAsync(
        string businessId,
        string userId,
        string mobile,
        string description,
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
    {
        var body = new
        {
            BusinessID = businessId,
            UserID = userId,
            Mobile = mobile,
            Description = description
        };

        return ZarinCallClient.SendAsync<ConnectionNewData>(
            Url, body, timeoutSeconds ?? DefaultTimeoutSeconds, cancellationToken);
    }
}

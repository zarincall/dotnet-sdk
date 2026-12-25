// ZarinCall .NET SDK
// ایجاد نشست
// https://www.zarincall.ir

using System.Text.Json.Serialization;

namespace ZarinCall.Services;

/// <summary>نتیجه‌ی سرویس ایجاد نشست</summary>
public sealed record ConnectionNewData : ApiResult
{
    /// <summary>توکن موقت</summary>
    [JsonPropertyName("Token")]
    public string? Token { get; init; }
}

/// <summary>ایجاد توکن موقت برای اتصال سامانه‌ی شما به زرین کال</summary>
public static class ConnectionNewService
{
    private const string Url = "https://ws.zarincall.ir/apiv2/Connection/New";

    /// <summary>ایجاد توکن موقت برای اتصال سامانه‌ی شما به زرین کال</summary>
    /// <param name="businessId">شناسه‌ی کسب‌وکار؛ از پشتیبانی زرین کال دریافت می‌شود</param>
    /// <param name="userId">شناسه‌ی کاربر</param>
    /// <param name="mobile">شماره‌ی موبایل کاربر</param>
    /// <param name="description">شرح اتصال</param>
    /// <param name="timeoutSeconds">مقدار Timeout به ثانیه؛ null یعنی مقدار سراسری</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    /// <returns>توکن موقت در Token</returns>
    public static Task<ConnectionNewData> PostAsync(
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
            Url, body, timeoutSeconds, cancellationToken);
    }
}

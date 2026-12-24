// ZarinCall .NET SDK
// ثبت‌نام کاربر
// https://www.zarincall.ir

using System.Text.Json.Serialization;

namespace ZarinCall.Services;

/// <summary>نتیجه‌ی سرویس ثبت‌نام کاربر</summary>
/// <param name="ID">شناسه‌ی کاربر</param>
public sealed record UserSignUpData(
    [property: JsonPropertyName("ID")] string? ID);

/// <summary>ثبت‌نام کاربر زیرمجموعه‌ی کسب‌وکار</summary>
public static class UserSignUpService
{
    private const string Url = "https://ws.zarincall.ir/apiv2/User/SignUp";

    /// <summary>مهلت پیش‌فرض این سرویس به ثانیه — سرویس سبک، از تنظیم سراسری</summary>
    private static int DefaultTimeoutSeconds => ZarinCallConfig.TimeoutSeconds;

    /// <summary>ثبت‌نام کاربر زیرمجموعه‌ی کسب‌وکار</summary>
    /// <param name="mobile">شماره‌ی موبایل</param>
    /// <param name="domain">دامنه‌ی کسب‌وکار؛ از پشتیبانی زرین کال دریافت می‌شود</param>
    /// <param name="ownerCode">کد کاربر معرف، برای کارمزد معرفی</param>
    /// <param name="firstName">نام</param>
    /// <param name="lastName">نام خانوادگی</param>
    /// <param name="company">نام شرکت یا کسب‌وکار</param>
    /// <param name="email">نشانی ایمیل</param>
    /// <param name="timeoutSeconds">مهلت پاسخ به ثانیه؛ null = پیش‌فرض این سرویس (۳۰ ثانیه، سرویس سبک)</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    /// <returns>شناسه‌ی کاربر در Data.ID</returns>
    public static Task<ApiResult<UserSignUpData>> PostAsync(
        string mobile,
        string? domain = null,
        string? ownerCode = null,
        string? firstName = null,
        string? lastName = null,
        string? company = null,
        string? email = null,
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
    {
        var body = new
        {
            Mobile = mobile,
            Domain = domain,
            OwnerCode = ownerCode,
            FirstName = firstName,
            LastName = lastName,
            Company = company,
            Email = email
        };

        return ZarinCallClient.SendAsync<UserSignUpData>(
            Url, body, timeoutSeconds ?? DefaultTimeoutSeconds, cancellationToken);
    }
}

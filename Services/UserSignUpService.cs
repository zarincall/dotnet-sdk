// ZarinCall .NET SDK
// ثبت‌نام کاربر
// https://www.zarincall.ir

using System.Text.Json.Serialization;

namespace ZarinCall.Services;

/// <summary>نتیجه‌ی سرویس ثبت‌نام کاربر</summary>
public sealed record UserSignUpData : ApiResult
{
    /// <summary>شناسه‌ی کاربر</summary>
    [JsonPropertyName("ID")]
    public string? ID { get; init; }
}

/// <summary>ثبت‌نام کاربر زیرمجموعه‌ی کسب‌وکار</summary>
public static class UserSignUpService
{
    private const string Url = "https://ws.zarincall.ir/apiv2/User/SignUp";

    /// <summary>ثبت‌نام کاربر زیرمجموعه‌ی کسب‌وکار</summary>
    /// <param name="mobile">شماره‌ی موبایل</param>
    /// <param name="domain">دامنه‌ی کسب‌وکار؛ از پشتیبانی زرین کال دریافت می‌شود</param>
    /// <param name="ownerCode">کد کاربر معرف، برای کارمزد معرفی</param>
    /// <param name="firstName">نام</param>
    /// <param name="lastName">نام خانوادگی</param>
    /// <param name="company">نام شرکت یا کسب‌وکار</param>
    /// <param name="email">نشانی ایمیل</param>
    /// <param name="timeoutSeconds">مقدار Timeout به ثانیه؛ null یعنی مقدار سراسری</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    /// <returns>شناسه‌ی کاربر در ID</returns>
    public static Task<UserSignUpData> PostAsync(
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
            Url, body, timeoutSeconds, cancellationToken);
    }
}

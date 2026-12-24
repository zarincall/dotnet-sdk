// ZarinCall .NET SDK
// دریافت مانده‌ی اعتبار
// https://www.zarincall.ir

using System.Text.Json.Serialization;

namespace ZarinCall.Services;

/// <summary>نتیجه‌ی سرویس دریافت مانده‌ی اعتبار</summary>
/// <param name="Pulse">مانده‌ی اعتبار بر حسب پالس</param>
public sealed record UserGetPulseData(
    [property: JsonPropertyName("Pulse")] int Pulse);

/// <summary>مانده‌ی اعتبار حساب بر حسب پالس</summary>
public static class UserGetPulseService
{
    private const string Url = "https://ws.zarincall.ir/apiv2/User/GetPulse";

    /// <summary>مهلت پیش‌فرض این سرویس به ثانیه — سرویس سبک، از تنظیم سراسری</summary>
    private static int DefaultTimeoutSeconds => ZarinCallConfig.TimeoutSeconds;

    /// <summary>مانده‌ی اعتبار حساب بر حسب پالس</summary>
    /// <param name="timeoutSeconds">مهلت پاسخ به ثانیه؛ null = پیش‌فرض این سرویس (۳۰ ثانیه، سرویس سبک)</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    /// <returns>مانده‌ی اعتبار در Data.Pulse</returns>
    public static Task<ApiResult<UserGetPulseData>> PostAsync(
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
    {
        // این سرویس ورودی ندارد؛ بدنه‌ی {} ارسال می‌شود
        var body = new { };

        return ZarinCallClient.SendAsync<UserGetPulseData>(
            Url, body, timeoutSeconds ?? DefaultTimeoutSeconds, cancellationToken);
    }
}

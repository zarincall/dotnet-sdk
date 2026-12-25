// ZarinCall .NET SDK
// دریافت مانده‌ی اعتبار
// https://www.zarincall.ir

using System.Text.Json.Serialization;

namespace ZarinCall.Services;

/// <summary>نتیجه‌ی سرویس دریافت مانده‌ی اعتبار</summary>
public sealed record UserGetPulseData : ApiResult
{
    /// <summary>مانده‌ی اعتبار بر حسب پالس</summary>
    [JsonPropertyName("Pulse")]
    public int Pulse { get; init; }
}

/// <summary>مانده‌ی اعتبار حساب بر حسب پالس</summary>
public static class UserGetPulseService
{
    private const string Url = "https://ws.zarincall.ir/apiv2/User/GetPulse";

    /// <summary>مانده‌ی اعتبار حساب بر حسب پالس</summary>
    /// <param name="timeoutSeconds">مقدار Timeout به ثانیه؛ null یعنی مقدار سراسری</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    /// <returns>مانده‌ی اعتبار در Pulse</returns>
    public static Task<UserGetPulseData> PostAsync(
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
    {
        // این سرویس ورودی ندارد؛ بدنه‌ی {} ارسال می‌شود
        var body = new { };

        return ZarinCallClient.SendAsync<UserGetPulseData>(
            Url, body, timeoutSeconds, cancellationToken);
    }
}

// ZarinCall .NET SDK
// بررسی اتصال
// https://www.zarincall.ir

namespace ZarinCall.Services;

/// <summary>بررسی در دسترس بودن سرور زرین کال</summary>
public static class ConnectionCheckService
{
    private const string Url = "https://ws.zarincall.ir/apiv2/Connection/Check";

    /// <param name="timeoutSeconds">مقدار Timeout به ثانیه؛ null یعنی مقدار سراسری</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    /// <returns>متن پاسخ سرور در R_Message</returns>
    public static Task<ApiResult> GetAsync(
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
    {
        return ZarinCallClient.SendAsync<ApiResult>(
            HttpMethod.Get, Url, new { }, timeoutSeconds, cancellationToken);
    }
}

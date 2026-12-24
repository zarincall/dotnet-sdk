// ZarinCall .NET SDK
// پایان نشست
// https://www.zarincall.ir

namespace ZarinCall.Services;

/// <summary>خاتمه دادن به یک نشست</summary>
public static class ConnectionTerminateService
{
    private const string Url = "https://ws.zarincall.ir/apiv2/Connection/Terminate";

    /// <summary>خاتمه دادن به یک نشست</summary>
    /// <param name="userId">شناسه‌ی کاربر</param>
    /// <param name="id">شناسه‌ی نشست</param>
    /// <param name="timeoutSeconds">مقدار Timeout به ثانیه؛ null یعنی مقدار سراسری</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    /// <returns>نتیجه در Success؛ این سرویس Data ندارد</returns>
    public static Task<ApiResult<object>> PostAsync(
        string userId,
        string id,
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
    {
        var body = new
        {
            UserID = userId,
            ID = id
        };

        return ZarinCallClient.SendAsync<object>(
            Url, body, timeoutSeconds, cancellationToken);
    }
}

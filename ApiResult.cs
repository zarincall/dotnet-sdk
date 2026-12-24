// ZarinCall .NET SDK
// قرارداد خروجی همه‌ی سرویس‌ها
// https://www.zarincall.ir

namespace ZarinCall;

/// <summary>نتیجه‌ی یکسان همه‌ی فراخوانی‌های زرین کال</summary>
/// <typeparam name="T">نوع نتیجه‌ی سرویس</typeparam>
/// <param name="Success">فقط وقتی true است که R_Success سرویس true باشد</param>
/// <param name="Code">مقدار R_Code سرویس</param>
/// <param name="Message">در حالت خطا هرگز خالی نیست</param>
/// <param name="Data">فیلدهای نتیجه‌ی سرویس؛ در حالت خطا خالی است</param>
public sealed record ApiResult<T>(
    bool Success,
    int Code,
    string? Message,
    T? Data)
{
    /// <summary>ساخت خروجی خطا با همان ساختار پاسخ موفق</summary>
    /// <param name="message">متن خطا</param>
    /// <param name="code">کد خطا</param>
    public static ApiResult<T> Fail(string message, int code = 0)
        => new(false, code, message, default);
}

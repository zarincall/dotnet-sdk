// ZarinCall .NET SDK
// تنظیمات — تنها فایلی که برای شروع کار باید ویرایش کنید
// https://www.zarincall.ir

namespace ZarinCall;

/// <summary>تنظیمات SDK زرین کال</summary>
/// <remarks>
/// این SDK فقط سمت سرور اجرا می‌شود. کلید را در برنامه‌ی توزیع‌شده (دسکتاپ، موبایل، Blazor WebAssembly) قرار ندهید؛
/// کلید از باینری قابل استخراج است.
/// </remarks>
public static class ZarinCallConfig
{
    /// <summary>کلید خود را از پنل کاربری https://my.zarincall.ir بسازید</summary>
    public static string Token { get; set; } =
        Environment.GetEnvironmentVariable("ZARINCALL_TOKEN") ?? "YOUR_API_TOKEN";

    /// <summary>
    /// مهلت سراسری پاسخ به ثانیه — پیش‌فرض سرویس‌های سبک.
    /// هر سرویس پیش‌فرض خودش را دارد (سرویس‌های حجیم بیشتر) و در هر فراخوانی
    /// با آرگومان timeoutSeconds قابل تغییر است.
    /// </summary>
    public static int TimeoutSeconds { get; set; } = 30;

    /// <summary>
    /// اعتبارسنجی SSL — فقط اگر سرور شما خطای گواهی می‌دهد این را false کنید.
    /// هشدار: خاموش کردن آن امنیت ارتباط را از بین می‌برد.
    /// این تنظیم سراسری است، برای همه‌ی سرویس‌ها به‌صورت یکسان اعمال می‌شود
    /// و باید قبل از اولین فراخوانی مقدار بگیرد.
    /// </summary>
    public static bool SslVerify { get; set; } = true;

    // آدرس سرویس ثابت است و در فایل‌های پوشه Services تعریف شده است
}

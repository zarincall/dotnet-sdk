// ZarinCall .NET SDK
// قرارداد خروجی همه‌ی سرویس‌ها
// https://www.zarincall.ir

using System.Text.Json.Serialization;

namespace ZarinCall;

/// <summary>
/// فیلدهای وضعیت؛ با همان نام OpenAPI در پاسخ همه‌ی سرویس‌ها.
/// نتیجه‌ی هر سرویس از همین نوع ارث می‌برد و فیلدهای خود را کنار آن‌ها دارد.
/// </summary>
public record ApiResult
{
    /// <summary>فقط وقتی true است که سرویس موفق بوده باشد</summary>
    [JsonPropertyName("R_Success")]
    public bool R_Success { get; init; }

    /// <summary>کد نتیجه‌ی سرویس</summary>
    [JsonPropertyName("R_Code")]
    public int R_Code { get; init; }

    /// <summary>عنوان خطای سرویس</summary>
    [JsonPropertyName("R_Error")]
    public string? R_Error { get; init; }

    /// <summary>پیام سرویس یا دلیل خطا</summary>
    [JsonPropertyName("R_Message")]
    public string? R_Message { get; init; }
}

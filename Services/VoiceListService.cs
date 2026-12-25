// ZarinCall .NET SDK
// فهرست فایل‌های صوتی
// https://www.zarincall.ir

using System.Text.Json.Serialization;

namespace ZarinCall.Services;

/// <summary>نتیجه‌ی سرویس فهرست فایل‌های صوتی</summary>
public sealed record VoiceListData : ApiResult
{
    /// <summary>فهرست فایل‌های صوتی</summary>
    [JsonPropertyName("DataList")]
    public IReadOnlyList<VoiceDataModel>? DataList { get; init; }
}

/// <summary>فهرست صفحه‌بندی‌شده‌ی فایل‌های صوتی حساب</summary>
public static class VoiceListService
{
    private const string Url = "https://ws.zarincall.ir/apiv2/Voice/List";

    /// <summary>فهرست صفحه‌بندی‌شده‌ی فایل‌های صوتی حساب</summary>
    /// <param name="addDateFrom">فیلتر از تاریخ درج (میلادی)</param>
    /// <param name="addDateTo">فیلتر تا تاریخ درج (میلادی)</param>
    /// <param name="voiceStatus">فیلتر وضعیت فایل صوتی: 0، 2 یا 3</param>
    /// <param name="page">شماره‌ی صفحه؛ پیش‌فرض 1</param>
    /// <param name="pageSize">تعداد در هر صفحه؛ پیش‌فرض 100</param>
    /// <param name="search">کلیدواژه‌ی جستجو</param>
    /// <param name="timeoutSeconds">مقدار Timeout به ثانیه؛ null یعنی مقدار سراسری</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    /// <returns>فهرست فایل‌ها در DataList</returns>
    public static Task<VoiceListData> PostAsync(
        string? addDateFrom = null,
        string? addDateTo = null,
        int? voiceStatus = null,
        int page = 1,
        int pageSize = 100,
        string? search = null,
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
    {
        var body = new
        {
            AddDateFrom = addDateFrom,
            AddDateTo = addDateTo,
            VoiceStatus = voiceStatus,
            Page = page,
            PageSize = pageSize,
            Search = search
        };

        return ZarinCallClient.SendAsync<VoiceListData>(
            Url, body, timeoutSeconds, cancellationToken);
    }
}

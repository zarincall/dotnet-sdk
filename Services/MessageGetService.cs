// ZarinCall .NET SDK
// دریافت اطلاعات پیام صوتی
// https://www.zarincall.ir

using System.Text.Json.Serialization;

namespace ZarinCall.Services;

/// <summary>نتیجه‌ی سرویس دریافت اطلاعات پیام صوتی</summary>
/// <param name="Data">اطلاعات پیام صوتی</param>
public sealed record MessageGetData(
    [property: JsonPropertyName("Data")] MessageDataModel? Data);

/// <summary>اطلاعات یک پیام صوتی</summary>
/// <param name="MsgID">شناسه‌ی پیام صوتی</param>
/// <param name="VoiceID">شناسه‌ی فایل صوتی</param>
/// <param name="Title">عنوان پیام صوتی یا کمپین</param>
/// <param name="AddDate">تاریخ ثبت (میلادی)</param>
/// <param name="AddDateFarsi">تاریخ ثبت (شمسی)</param>
/// <param name="ScheduleDate">تاریخ تنظیم‌شده برای ارسال (میلادی)</param>
/// <param name="ScheduleDateFarsi">تاریخ تنظیم‌شده برای ارسال (شمسی)</param>
/// <param name="RecCount">تعداد درخواست</param>
/// <param name="SendStatus">وضعیت ارسال: 0، 1، 2، 3، 4، 5، 6 یا 8</param>
/// <param name="SendDate">تاریخ انجام ارسال (میلادی)</param>
/// <param name="SendDateFarsi">تاریخ انجام ارسال (شمسی)</param>
/// <param name="RecSuccess">تعداد ارسال موفق</param>
/// <param name="RecFailed">تعداد ارسال ناموفق</param>
/// <param name="SendDes">شرح ارسال</param>
public sealed record MessageDataModel(
    [property: JsonPropertyName("MsgID")] string? MsgID,
    [property: JsonPropertyName("VoiceID")] string? VoiceID,
    [property: JsonPropertyName("Title")] string? Title,
    [property: JsonPropertyName("AddDate")] string? AddDate,
    [property: JsonPropertyName("AddDateFarsi")] string? AddDateFarsi,
    [property: JsonPropertyName("ScheduleDate")] string? ScheduleDate,
    [property: JsonPropertyName("ScheduleDateFarsi")] string? ScheduleDateFarsi,
    [property: JsonPropertyName("RecCount")] int RecCount,
    [property: JsonPropertyName("SendStatus")] int SendStatus,
    [property: JsonPropertyName("SendDate")] string? SendDate,
    [property: JsonPropertyName("SendDateFarsi")] string? SendDateFarsi,
    [property: JsonPropertyName("RecSuccess")] int RecSuccess,
    [property: JsonPropertyName("RecFailed")] int RecFailed,
    [property: JsonPropertyName("SendDes")] string? SendDes);

/// <summary>وضعیت ارسال و تعداد موفق و ناموفق یک پیام</summary>
public static class MessageGetService
{
    private const string Url = "https://ws.zarincall.ir/apiv2/Message/Get";

    /// <summary>مهلت پیش‌فرض این سرویس به ثانیه — سرویس سبک، از تنظیم سراسری</summary>
    private static int DefaultTimeoutSeconds => ZarinCallConfig.TimeoutSeconds;

    /// <summary>وضعیت ارسال و تعداد موفق و ناموفق یک پیام</summary>
    /// <param name="msgId">شناسه‌ی پیام صوتی</param>
    /// <param name="timeoutSeconds">مهلت پاسخ به ثانیه؛ null = پیش‌فرض این سرویس (۳۰ ثانیه، سرویس سبک)</param>
    /// <param name="cancellationToken">لغو درخواست توسط برنامه</param>
    /// <returns>اطلاعات پیام در Data.Data</returns>
    public static Task<ApiResult<MessageGetData>> PostAsync(
        string msgId,
        int? timeoutSeconds = null,
        CancellationToken cancellationToken = default)
    {
        var body = new
        {
            MsgID = msgId
        };

        return ZarinCallClient.SendAsync<MessageGetData>(
            Url, body, timeoutSeconds ?? DefaultTimeoutSeconds, cancellationToken);
    }
}

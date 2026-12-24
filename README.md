<div dir="rtl">

# زرین کال – SDK رسمی برای &lrm;.NET

## ۱. معرفی زرین کال

**زرین کال** پلتفرم تخصصی **پیام صوتی، تماس تعاملی و هوشمند و کد تایید تلفنی (OTP)** است که صدای کسب‌وکار شما را در چند ثانیه به مشتریانتان می‌رساند. با یک **وب‌سرویس RESTful**، نرم‌افزار شما مستقیماً با موبایل و تلفن ثابت تماس می‌گیرد؛ از ارسال کد تایید تا اطلاع‌رسانی گروهی و گفت‌وگوی تعاملی. با **پایداری ۹۹.۹٪**، پیام‌های مهم خود را با اطمینان به زرین کال بسپارید. همین امروز رایگان ثبت‌نام کنید و با **تماس هدیه** شروع کنید.

### ویژگی‌های کلیدی

- **کد تایید تلفنی (OTP)** روی موبایل و تلفن ثابت
- **کد تایید با پیش‌اعلان صوتی (OTP2)** برای پخش نام برند یا نکات امنیتی پیش از کد
- **پیام صوتی تکی و گروهی** برای اطلاع‌رسانی و کمپین‌های تلفنی
- **تماس تعاملی** با شماره‌گیری مخاطب و پاسخ پیامکی
- **تماس هوشمند**؛ تبدیل متن به صوت با هوش مصنوعی و برقراری تماس
- **شروع رایگان با تماس هدیه** از پنل `https://my.zarincall.ir`
- **کلید به تعداد نامحدود** و امکان **محدودیت IP برای هر کلید**
- احراز هویت استاندارد **Bearer Token** و ورودی و خروجی **JSON**
- **نمونه‌کد آماده برای زبان‌های برنامه‌نویسی** در `https://ws.zarincall.ir/code`
- **محیط تست و مدل‌های JSON** در `https://ws.zarincall.ir/test` و **OpenAPI** در `https://ws.zarincall.ir/json`
- **مستندات Postman** در `https://documenter.getpostman.com/view/15680541/TzRPjUYw`
- **پایداری ۹۹.۹٪**


## ۲. ثبت‌نام و دریافت کلید

1. **ثبت‌نام**: حساب کاربری رایگان خود را در [https://my.zarincall.ir](https://my.zarincall.ir) بسازید. حساب جدید **تماس هدیه** دارد.
2. **ساخت کلید**: وارد پنل [https://my.zarincall.ir](https://my.zarincall.ir) شوید و از منوی **وب سرویس ← کلیدها** کلید بسازید. تعداد کلیدها **نامحدود** است و برای هر کلید می‌توانید **محدودیت IP** تعیین کنید.
3. **قرار دادن کلید در SDK**: کلید را کپی کنید و در متغیر محیطی `ZARINCALL_TOKEN` (یا `ZarinCallConfig.Token`) قرار دهید، سپس به بخش ۳ «شروع سریع» بروید. مانده‌ی اعتبار نیز در همان پنل [https://my.zarincall.ir](https://my.zarincall.ir) و با سرویس `User/GetPulse` دیده می‌شود.

> برای هر نرم‌افزار یک کلید مجزا بسازید و پس از تحویل پروژه کلید را حذف کنید.

## ۳. شروع سریع

پیش‌نیاز: **&lrm;.NET 10 SDK** و کلیدی که در [https://my.zarincall.ir](https://my.zarincall.ir) ساخته‌اید.

**گام ۱ — دریافت SDK و افزودن آن به پروژه.** دستورهای زیر SDK را دریافت می‌کنند، یک پروژه‌ی Console جدا می‌سازند و به `ZarinCall.csproj` ارجاع می‌دهند:

</div>

```bash
git clone https://github.com/zarincall/dotnet-sdk.git ZarinCall
dotnet new console --name MyApp --framework net10.0
dotnet add MyApp reference ZarinCall/ZarinCall.csproj
```

<div dir="rtl">

**گام ۲ — تنظیم کلید.** در PowerShell:

</div>

```powershell
$env:ZARINCALL_TOKEN = "YOUR_API_TOKEN"
```

<div dir="rtl">

در Linux و macOS:

</div>

```bash
export ZARINCALL_TOKEN="YOUR_API_TOKEN"
```

<div dir="rtl">

**گام ۳ — اجرا.** نمونه کد زیر را در `MyApp/Program.cs` قرار دهید، شماره‌ی خود را بنویسید و دستور `dotnet run --project MyApp` را اجرا کنید.

### نمونه کد شروع سریع

</div>

```csharp
using ZarinCall.Services;

var result = await MessageSendOTPService.PostAsync(code: "482615", number: "09120000000");

if (result.Success)
    Console.WriteLine($"تماس ثبت شد. شناسه‌ی پیام: {result.Data?.MsgID}");
else
    Console.WriteLine($"خطا: {result.Message}");
```

<div dir="rtl">

این نمونه یک تماس واقعی با شماره‌ی واردشده برقرار می‌کند و اعتبار حساب شما را مصرف می‌کند.

سه تنظیم `Token`، `TimeoutSeconds` و `SslVerify` کنار هم در `ZarinCallConfig` قرار دارند. مقدار Timeout علاوه بر آن، در هر فراخوانی نیز قابل تغییر است:

</div>

```csharp
using ZarinCall;

ZarinCallConfig.Token = Environment.GetEnvironmentVariable("ZARINCALL_TOKEN") ?? "YOUR_API_TOKEN";
ZarinCallConfig.TimeoutSeconds = 90;
ZarinCallConfig.SslVerify = true;
```

<div dir="rtl">

### احراز هویت

احراز هویت با استاندارد **Bearer Token** انجام می‌شود. کلید را در پنل [https://my.zarincall.ir](https://my.zarincall.ir) از منوی **وب سرویس ← کلیدها** و به تعداد نامحدود بسازید.

- کافی است `ZarinCallConfig.Token` یا متغیر محیطی `ZARINCALL_TOKEN` را تنظیم کنید. SDK کلید را به‌صورت خودکار در هدر <code dir="ltr">Authorization: Bearer {token}</code> همه‌ی درخواست‌ها قرار می‌دهد و هیچ متد سرویسی پارامتر کلید ندارد.
- کلید نامعتبر یا تنظیم‌نشده با `Success == false` و `Code == 403` برمی‌گردد (بخش ۹).
- محدودیت IP هر کلید از همان پنل قابل تنظیم است.
- کلید فقط سمت سرور نگه‌داری می‌شود و نباید در برنامه‌ای قرار بگیرد که به دست کاربر نهایی می‌رسد.

### تنظیم Timeout

مقدار سراسری `ZarinCallConfig.TimeoutSeconds` برای همه‌ی سرویس‌ها ۹۰ ثانیه است. در هر فراخوانی می‌توانید آن را با آرگومان `timeoutSeconds` تغییر دهید:

</div>

```csharp
var result = await ZarinCall.Services.UserGetPulseService.PostAsync(timeoutSeconds: 10);
```

<div dir="rtl">

با پایان این زمان، خروجی همان <code dir="ltr">ApiResult&lt;T&gt;</code> با `Success == false` و متن خطا در `Message` است و هیچ استثنایی پرتاب نمی‌شود.

### اعتبارسنجی SSL

تنظیم `ZarinCallConfig.SslVerify` به‌صورت پیش‌فرض `true` است و گواهی سرور `ws.zarincall.ir` را بررسی می‌کند.

- این تنظیم سراسری است، برای همه‌ی متدها یکسان اعمال می‌شود و در هر فراخوانی قابل تغییر نیست.
- شیء `HttpClient` یک بار ساخته می‌شود؛ بنابراین مقدار `SslVerify` را **قبل از اولین فراخوانی** تنظیم کنید.
- فقط اگر محیط داخلی شما خطای گواهی می‌دهد و **فقط به‌صورت موقت** آن را `false` کنید. راه‌حل درست، نصب گواهی معتبر روی سرور است.

> **هشدار:** خاموش کردن اعتبارسنجی SSL امنیت ارتباط را از بین می‌برد.

## ۴. قرارداد خروجی

خروجی همه‌ی سرویس‌ها یک شیء <code dir="ltr">ApiResult&lt;T&gt;</code> با چهار عضو است:

| عضو | نوع | توضیح |
|---|---|---|
| `Success` | `bool` | فقط در صورت موفق بودن سرویس `true` است |
| `Code` | `int` | کد نتیجه‌ی سرویس |
| `Message` | <code dir="ltr">string?</code> | پیام سرویس؛ در حالت خطا هرگز خالی نیست |
| `Data` | <code dir="ltr">T?</code> | نتیجه‌ی سرویس؛ در حالت خطا `null` است |

> همیشه اول `Success` را بررسی کنید، سپس در صورت `null` نبودن `Data`، مقدار آن را بخوانید.

الگوی استاندارد مدیریت خطا:

</div>

```csharp
using ZarinCall.Services;

var result = await UserGetPulseService.PostAsync();

if (!result.Success)
{
    Console.WriteLine($"خطا {result.Code}: {result.Message}");
    return;
}

if (result.Data is not null)
    Console.WriteLine($"مانده‌ی اعتبار: {result.Data.Pulse}");
```

<div dir="rtl">

هیچ متدی استثنا پرتاب نمی‌کند و به `try/catch` نیازی نیست. در هر شرایطی (خطای شبکه، پاسخ غیر ۲۰۰ یا پاسخ غیرقابل تبدیل) همین شیء برمی‌گردد و اگر استثنایی رخ داده باشد، متن آن در `Message` است.

## ۵. فهرست کامل وب‌سرویس‌ها

| سرویس | نام فارسی | شرح مختصر | پیاده‌سازی |
|---|---|---|---|
| `Connection/New` | ایجاد نشست | ایجاد توکن موقت برای اتصال سامانه‌ی شما به زرین کال | [ConnectionNewService.cs](Services/ConnectionNewService.cs) |
| `Connection/Confirm` | تایید نشست | تایید توکن موقت با کد پیامک‌شده و دریافت شناسه‌ی نشست | [ConnectionConfirmService.cs](Services/ConnectionConfirmService.cs) |
| `Connection/IsValid` | بررسی اعتبار نشست | بررسی معتبر بودن یک نشست | [ConnectionIsValidService.cs](Services/ConnectionIsValidService.cs) |
| `Connection/Terminate` | پایان نشست | خاتمه دادن به یک نشست | [ConnectionTerminateService.cs](Services/ConnectionTerminateService.cs) |
| `Connection/Check` | بررسی اتصال | بررسی در دسترس بودن سرور زرین کال | [ConnectionCheckService.cs](Services/ConnectionCheckService.cs) |
| `Message/Send` (GET) | ارسال پیام صوتی | ارسال پیام صوتی با متد GET | [MessageSendService.cs](Services/MessageSendService.cs) |
| `Message/Send` (POST) | ارسال پیام صوتی | ارسال پیام صوتی به یک یا چند گیرنده | [MessageSendService.cs](Services/MessageSendService.cs) |
| `Message/SendIVC` (GET) | ارسال پیام صوتی تعاملی | تماس تعاملی با متد GET | [MessageSendIVCService.cs](Services/MessageSendIVCService.cs) |
| `Message/SendIVC` (POST) | ارسال پیام صوتی تعاملی | تماس تعاملی با دریافت عدد از مخاطب و ارسال پیامک | [MessageSendIVCService.cs](Services/MessageSendIVCService.cs) |
| `Message/SendSmart` | ارسال پیام صوتی هوشمند | تبدیل متن اختصاصی هر گیرنده به صوت و برقراری تماس | [MessageSendSmartService.cs](Services/MessageSendSmartService.cs) |
| `Message/SendOTP` | ارسال کد تایید تلفنی (OTP) | خواندن کد تایید برای گیرنده با تماس تلفنی | [MessageSendOTPService.cs](Services/MessageSendOTPService.cs) |
| `Message/SendOTP2` | ارسال کد تایید با پیش‌اعلان (OTP2) | پخش پیام صوتی دلخواه پیش از خواندن کد تایید | [MessageSendOTP2Service.cs](Services/MessageSendOTP2Service.cs) |
| `Message/Delete` | حذف پیام صوتی | حذف یک پیام ارسالی | [MessageDeleteService.cs](Services/MessageDeleteService.cs) |
| `Message/Get` | دریافت اطلاعات پیام صوتی | وضعیت ارسال و تعداد موفق و ناموفق یک پیام | [MessageGetService.cs](Services/MessageGetService.cs) |
| `User/GetPulse` | دریافت مانده‌ی اعتبار | مانده‌ی اعتبار حساب بر حسب پالس | [UserGetPulseService.cs](Services/UserGetPulseService.cs) |
| `User/TransferPulse` | انتقال اعتبار به کاربر | انتقال پالس از حساب کسب‌وکار به کاربر زیرمجموعه | [UserTransferPulseService.cs](Services/UserTransferPulseService.cs) |
| `User/SignUp` | ثبت‌نام کاربر | ثبت‌نام کاربر زیرمجموعه‌ی کسب‌وکار | [UserSignUpService.cs](Services/UserSignUpService.cs) |
| `Voice/UploadBase64` | بارگذاری فایل صوتی | بارگذاری فایل صوتی با محتوای Base64 | [VoiceUploadBase64Service.cs](Services/VoiceUploadBase64Service.cs) |
| `Voice/Get` | دریافت مشخصات فایل صوتی | مشخصات یک فایل صوتی ذخیره‌شده | [VoiceGetService.cs](Services/VoiceGetService.cs) |
| `Voice/Delete` | حذف فایل صوتی | حذف یک فایل صوتی ذخیره‌شده | [VoiceDeleteService.cs](Services/VoiceDeleteService.cs) |
| `Voice/List` | فهرست فایل‌های صوتی | فهرست صفحه‌بندی‌شده‌ی فایل‌های صوتی حساب | [VoiceListService.cs](Services/VoiceListService.cs) |
| `Voice/Download` | دریافت محتوای فایل صوتی | دریافت نام و محتوای Base64 فایل صوتی | [VoiceDownloadService.cs](Services/VoiceDownloadService.cs) |
| `Voice/TextToVoice` | تبدیل متن به فایل صوتی | ساخت فایل صوتی از متن با گوینده‌ی آقا یا خانم | [VoiceTextToVoiceService.cs](Services/VoiceTextToVoiceService.cs) |

## ۶. راهنمای هر سرویس

همه‌ی کلاس‌ها در فضای نام `ZarinCall.Services` قرار دارند و متد هر کدام `PostAsync` است.

### ایجاد نشست — Connection/New

ایجاد توکن موقت برای اتصال سامانه‌ی شما به زرین کال.

| نام | نوع | اجباری | توضیح | نمونه‌مقدار |
|---|---|---|---|---|
| `businessId` | `string` | بله | شناسه‌ی کسب‌وکار؛ از پشتیبانی زرین کال دریافت می‌شود | `94d26e0b-b7c1-4f83-8a59-f0137bc68e2d` |
| `userId` | `string` | بله | شناسه‌ی کاربر | `3e8b5c71-0f4a-4962-a7d3-91c6e2f80b54` |
| `mobile` | `string` | بله | شماره‌ی موبایل کاربر | `09120000000` |
| `description` | `string` | بله | شرح اتصال | `اتصال نرم‌افزار فروش` |

</div>

```csharp
using ZarinCall.Services;

var result = await ConnectionNewService.PostAsync(
    businessId: "94d26e0b-b7c1-4f83-8a59-f0137bc68e2d",
    userId: "3e8b5c71-0f4a-4962-a7d3-91c6e2f80b54",
    mobile: "09120000000",
    description: "اتصال نرم‌افزار فروش");

if (result.Success)
    Console.WriteLine(result.Data?.Token);
else
    Console.WriteLine(result.Message);
```

<div dir="rtl">

نمونه‌ی `Data`:

</div>

```json
{
  "Token": "5B8E10D7-42FA-4C39-B6A5-7D93E1F0C284"
}
```

<div dir="rtl">

> **نکته:** توکن موقت را نگه دارید؛ این مقدار همراه با کد پیامک‌شده به سرویس `Connection/Confirm` داده می‌شود.

### تایید نشست — Connection/Confirm

تایید توکن موقت با کد پیامک‌شده و دریافت شناسه‌ی نشست.

| نام | نوع | اجباری | توضیح | نمونه‌مقدار |
|---|---|---|---|---|
| `token` | `string` | بله | توکن موقت دریافت‌شده از سرویس Connection/New | `5B8E10D7-42FA-4C39-B6A5-7D93E1F0C284` |
| `verifyCode` | `string` | بله | کد پیامک‌شده به کاربر | `574026` |

</div>

```csharp
using ZarinCall.Services;

var result = await ConnectionConfirmService.PostAsync(
    token: "5B8E10D7-42FA-4C39-B6A5-7D93E1F0C284",
    verifyCode: "574026");

if (result.Success)
    Console.WriteLine(result.Data?.ID);
else
    Console.WriteLine(result.Message);
```

<div dir="rtl">

نمونه‌ی `Data`:

</div>

```json
{
  "ID": "c07f1a96-8d32-4e5b-b148-5a6e93d7204f"
}
```

<div dir="rtl">

> **نکته:** شناسه‌ی نشست را نگه دارید؛ سرویس‌های `Connection/IsValid` و `Connection/Terminate` به آن نیاز دارند.

### بررسی اعتبار نشست — Connection/IsValid

بررسی معتبر بودن یک نشست.

| نام | نوع | اجباری | توضیح | نمونه‌مقدار |
|---|---|---|---|---|
| `id` | `string` | بله | شناسه‌ی نشست | `c07f1a96-8d32-4e5b-b148-5a6e93d7204f` |

</div>

```csharp
using ZarinCall.Services;

var result = await ConnectionIsValidService.PostAsync(id: "c07f1a96-8d32-4e5b-b148-5a6e93d7204f");

if (result.Success)
    Console.WriteLine("نشست معتبر است.");
else
    Console.WriteLine(result.Message);
```

<div dir="rtl">

این سرویس فیلد نتیجه ندارد و `Data` همیشه `null` است.

> **نکته:** معتبر بودن نشست با `Success` مشخص می‌شود.

### پایان نشست — Connection/Terminate

خاتمه دادن به یک نشست.

| نام | نوع | اجباری | توضیح | نمونه‌مقدار |
|---|---|---|---|---|
| `userId` | `string` | بله | شناسه‌ی کاربر | `3e8b5c71-0f4a-4962-a7d3-91c6e2f80b54` |
| `id` | `string` | بله | شناسه‌ی نشست | `c07f1a96-8d32-4e5b-b148-5a6e93d7204f` |

</div>

```csharp
using ZarinCall.Services;

var result = await ConnectionTerminateService.PostAsync(
    userId: "3e8b5c71-0f4a-4962-a7d3-91c6e2f80b54",
    id: "c07f1a96-8d32-4e5b-b148-5a6e93d7204f");

if (result.Success)
    Console.WriteLine("نشست خاتمه یافت.");
else
    Console.WriteLine(result.Message);
```

<div dir="rtl">

این سرویس فیلد نتیجه ندارد و `Data` همیشه `null` است.

### بررسی اتصال — Connection/Check

بررسی در دسترس بودن سرور زرین کال.

این سرویس پارامتر ورودی ندارد.

</div>

```csharp
using ZarinCall.Services;

var result = await ConnectionCheckService.GetAsync();

if (result.Success)
    Console.WriteLine(result.Data);
else
    Console.WriteLine(result.Message);
```

<div dir="rtl">

نمونه‌ی `Data` یک متن است که با `ok` شروع می‌شود: `ok-639337525814345107`

> **نکته:** این سرویس به کلید نیاز ندارد، پس درستی کلید را نشان نمی‌دهد.

### ارسال پیام صوتی — Message/Send (GET)

ارسال پیام صوتی با متد GET.

| نام | نوع | اجباری | توضیح | نمونه‌مقدار |
|---|---|---|---|---|
| `voiceId` | `string` | بله | شناسه‌ی فایل صوتی | `6F2C9A14-73B8-4D05-9E61-C8A7150B3D92` |
| `numbers` | `string` | بله | شماره‌ی گیرنده با صفر ابتدایی | `09120000000` |

</div>

```csharp
using ZarinCall.Services;

var result = await MessageSendService.GetAsync("6F2C9A14-73B8-4D05-9E61-C8A7150B3D92", "09120000000");

if (result.Success)
    Console.WriteLine(result.Data?.MsgID);
else
    Console.WriteLine(result.Message);
```

<div dir="rtl">

نمونه‌ی `Data`:

</div>

```json
{
  "MsgID": "A41D7E30-5C96-4B28-8F17-2E90B6D4735C"
}
```

<div dir="rtl">

> **نکته:** این سرویس تماس واقعی برقرار می‌کند و اعتبار حساب شما را مصرف می‌کند. در متد GET، کلید در آدرس ارسال می‌شود و ممکن است در لاگ سرور یا پروکسی بماند؛ نسخه‌ی POST پیشنهاد می‌شود.

### ارسال پیام صوتی — Message/Send (POST)

ارسال پیام صوتی به یک یا چند گیرنده.

| نام | نوع | اجباری | توضیح | نمونه‌مقدار |
|---|---|---|---|---|
| `voiceId` | `string` | بله | شناسه‌ی فایل صوتی | `6F2C9A14-73B8-4D05-9E61-C8A7150B3D92` |
| `numbers` | <code dir="ltr">IReadOnlyList&lt;string&gt;</code> | بله | فهرست شماره‌ی گیرندگان با صفر ابتدایی | <code dir="ltr">["09120000000", "02100000000"]</code> |

</div>

```csharp
using ZarinCall.Services;

var result = await MessageSendService.PostAsync(
    voiceId: "6F2C9A14-73B8-4D05-9E61-C8A7150B3D92",
    numbers: ["09120000000", "02100000000"]);

if (result.Success)
    Console.WriteLine(result.Data?.MsgID);
else
    Console.WriteLine(result.Message);
```

<div dir="rtl">

نمونه‌ی `Data`:

</div>

```json
{
  "MsgID": "A41D7E30-5C96-4B28-8F17-2E90B6D4735C"
}
```

<div dir="rtl">

> **نکته:** این سرویس تماس واقعی برقرار می‌کند و اعتبار حساب شما را مصرف می‌کند. `MsgID` را برای دریافت وضعیت با `Message/Get` نگه دارید.

### ارسال پیام صوتی تعاملی — Message/SendIVC (GET)

تماس تعاملی با متد GET.

| نام | نوع | اجباری | توضیح | نمونه‌مقدار |
|---|---|---|---|---|
| `voiceId` | `string` | بله | شناسه‌ی فایل صوتی | `6F2C9A14-73B8-4D05-9E61-C8A7150B3D92` |
| `numbers` | `string` | بله | شماره‌ی گیرنده با صفر ابتدایی | `09120000000` |
| `digit` | `int` | بله | عدد تعاملی که مخاطب شماره‌گیری می‌کند | `2` |
| `sms` | `string` | خیر | متن پیامک تعاملی | `درخواست شما ثبت شد.` |

</div>

```csharp
using ZarinCall.Services;

var result = await MessageSendIVCService.GetAsync("6F2C9A14-73B8-4D05-9E61-C8A7150B3D92", "09120000000", 2);

if (result.Success)
    Console.WriteLine(result.Data?.MsgID);
else
    Console.WriteLine(result.Message);
```

<div dir="rtl">

نمونه‌ی `Data`:

</div>

```json
{
  "MsgID": "A41D7E30-5C96-4B28-8F17-2E90B6D4735C"
}
```

<div dir="rtl">

> **نکته:** این سرویس تماس واقعی برقرار می‌کند و اعتبار حساب شما را مصرف می‌کند. در متد GET، کلید در آدرس ارسال می‌شود و ممکن است در لاگ سرور یا پروکسی بماند؛ نسخه‌ی POST پیشنهاد می‌شود.

### ارسال پیام صوتی تعاملی — Message/SendIVC (POST)

تماس تعاملی با دریافت عدد از مخاطب و ارسال پیامک.

| نام | نوع | اجباری | توضیح | نمونه‌مقدار |
|---|---|---|---|---|
| `voiceId` | `string` | بله | شناسه‌ی فایل صوتی | `6F2C9A14-73B8-4D05-9E61-C8A7150B3D92` |
| `numbers` | <code dir="ltr">IReadOnlyList&lt;string&gt;</code> | بله | فهرست شماره‌ی گیرندگان با صفر ابتدایی | <code dir="ltr">["09120000000", "02100000000"]</code> |
| `digit` | `int` | بله | عدد تعاملی که مخاطب شماره‌گیری می‌کند | `5` |
| `sms` | `string` | بله | متن پیامک تعاملی | `از همراهی شما سپاسگزاریم.` |

</div>

```csharp
using ZarinCall.Services;

var result = await MessageSendIVCService.PostAsync(
    voiceId: "6F2C9A14-73B8-4D05-9E61-C8A7150B3D92",
    numbers: ["09120000000"],
    digit: 5,
    sms: "از همراهی شما سپاسگزاریم.");

if (result.Success)
    Console.WriteLine(result.Data?.MsgID);
else
    Console.WriteLine(result.Message);
```

<div dir="rtl">

نمونه‌ی `Data`:

</div>

```json
{
  "MsgID": "A41D7E30-5C96-4B28-8F17-2E90B6D4735C"
}
```

<div dir="rtl">

> **نکته:** این سرویس تماس واقعی برقرار می‌کند و اعتبار حساب شما را مصرف می‌کند. در فایل صوتی، عدد تعاملی را به مخاطب اعلام کنید.

### ارسال پیام صوتی هوشمند — Message/SendSmart

تبدیل متن اختصاصی هر گیرنده به صوت و برقراری تماس.

| نام | نوع | اجباری | توضیح | نمونه‌مقدار |
|---|---|---|---|---|
| `data` | <code dir="ltr">IReadOnlyList&lt;SmartModel&gt;</code> | بله | فهرست پیام‌ها؛ برای هر گیرنده یک عضو | جدول SmartModel |

عضوهای `SmartModel`:

| نام | نوع | اجباری | توضیح | نمونه‌مقدار |
|---|---|---|---|---|
| `Text` | `string` | بله | متن پیام صوتی همین گیرنده | `نوبت شما فردا ساعت ده صبح است.` |
| `Number` | `string` | بله | شماره‌ی موبایل یا تلفن ثابت گیرنده با صفر ابتدایی | `09120000000` |
| `Gender` | `int` | بله | گوینده: آقا = 1، خانم = 2 | `2` |
| `SpeechType` | `int` | بله | موتور تبدیل متن به صوت: هوش مصنوعی = 1، نسل قبل = 2 | `1` |
| `Digit` | `int` | بله | عدد تعاملی که مخاطب شماره‌گیری می‌کند | `5` |
| `Sms` | <code dir="ltr">string?</code> | خیر | متن پیامک تعاملی | `از همراهی شما سپاسگزاریم.` |

</div>

```csharp
using ZarinCall.Services;

var result = await MessageSendSmartService.PostAsync([
    new SmartModel("نوبت شما فردا ساعت ده صبح است.", "09120000000", Gender: 2, SpeechType: 1, Digit: 5),
    new SmartModel("سفارش شما آماده‌ی تحویل است.", "02100000000", Gender: 2, SpeechType: 1, Digit: 5)
]);

if (result.Success)
    Console.WriteLine(string.Join(", ", result.Data?.MsgIDs ?? []));
else
    Console.WriteLine(result.Message);
```

<div dir="rtl">

نمونه‌ی `Data`:

</div>

```json
{
  "MsgIDs": [
    "A41D7E30-5C96-4B28-8F17-2E90B6D4735C",
    "D95B0F62-18E4-47AC-93D0-6B7F2CA8E513"
  ]
}
```

<div dir="rtl">

> **نکته:** این سرویس تماس واقعی برقرار می‌کند و اعتبار حساب شما را مصرف می‌کند. `Digit` برای هر گیرنده اجباری و `Sms` اختیاری است.

### ارسال کد تایید تلفنی (OTP) — Message/SendOTP

خواندن کد تایید برای گیرنده با تماس تلفنی.

| نام | نوع | اجباری | توضیح | نمونه‌مقدار |
|---|---|---|---|---|
| `code` | `string` | بله | کد تاییدی که برای گیرنده خوانده می‌شود | `482615` |
| `number` | `string` | بله | شماره‌ی موبایل یا تلفن ثابت گیرنده با صفر ابتدایی | `09120000000` |

</div>

```csharp
using ZarinCall.Services;

var result = await MessageSendOTPService.PostAsync(code: "482615", number: "09120000000");

if (result.Success)
    Console.WriteLine(result.Data?.MsgID);
else
    Console.WriteLine(result.Message);
```

<div dir="rtl">

نمونه‌ی `Data`:

</div>

```json
{
  "MsgID": "A41D7E30-5C96-4B28-8F17-2E90B6D4735C"
}
```

<div dir="rtl">

> **نکته:** این سرویس تماس واقعی برقرار می‌کند و اعتبار حساب شما را مصرف می‌کند. کد را سمت سرور خود تولید و نگه‌داری کنید (سناریوی ۱ در بخش ۷).

### ارسال کد تایید با پیش‌اعلان (OTP2) — Message/SendOTP2

پخش پیام صوتی دلخواه پیش از خواندن کد تایید.

| نام | نوع | اجباری | توضیح | نمونه‌مقدار |
|---|---|---|---|---|
| `voiceId` | `string` | بله | شناسه‌ی فایل صوتی پیش‌اعلان | `6F2C9A14-73B8-4D05-9E61-C8A7150B3D92` |
| `code` | `string` | بله | کد تاییدی که برای گیرنده خوانده می‌شود | `482615` |
| `number` | `string` | بله | شماره‌ی موبایل یا تلفن ثابت گیرنده با صفر ابتدایی | `09120000000` |

</div>

```csharp
using ZarinCall.Services;

var result = await MessageSendOTP2Service.PostAsync(
    voiceId: "6F2C9A14-73B8-4D05-9E61-C8A7150B3D92",
    code: "482615",
    number: "09120000000");

if (result.Success)
    Console.WriteLine(result.Data?.MsgID);
else
    Console.WriteLine(result.Message);
```

<div dir="rtl">

نمونه‌ی `Data`:

</div>

```json
{
  "MsgID": "A41D7E30-5C96-4B28-8F17-2E90B6D4735C"
}
```

<div dir="rtl">

> **نکته:** این سرویس تماس واقعی برقرار می‌کند و اعتبار حساب شما را مصرف می‌کند. فایل پیش‌اعلان را یک بار با `Voice/UploadBase64` یا `Voice/TextToVoice` بسازید و شناسه‌ی آن را نگه دارید.

### حذف پیام صوتی — Message/Delete

حذف یک پیام ارسالی.

| نام | نوع | اجباری | توضیح | نمونه‌مقدار |
|---|---|---|---|---|
| `msgId` | `string` | بله | شناسه‌ی پیام صوتی | `A41D7E30-5C96-4B28-8F17-2E90B6D4735C` |

</div>

```csharp
using ZarinCall.Services;

var result = await MessageDeleteService.PostAsync(msgId: "A41D7E30-5C96-4B28-8F17-2E90B6D4735C");

if (result.Success)
    Console.WriteLine("پیام حذف شد.");
else
    Console.WriteLine(result.Message);
```

<div dir="rtl">

این سرویس فیلد نتیجه ندارد و `Data` همیشه `null` است.

> **نکته:** این سرویس پیام را از حساب شما حذف می‌کند؛ پیش از فراخوانی از درستی شناسه مطمئن شوید.

### دریافت اطلاعات پیام صوتی — Message/Get

وضعیت ارسال و تعداد موفق و ناموفق یک پیام.

| نام | نوع | اجباری | توضیح | نمونه‌مقدار |
|---|---|---|---|---|
| `msgId` | `string` | بله | شناسه‌ی پیام صوتی | `A41D7E30-5C96-4B28-8F17-2E90B6D4735C` |

</div>

```csharp
using ZarinCall.Services;

var result = await MessageGetService.PostAsync(msgId: "A41D7E30-5C96-4B28-8F17-2E90B6D4735C");

if (result.Success)
    Console.WriteLine($"موفق: {result.Data?.Data?.RecSuccess}، ناموفق: {result.Data?.Data?.RecFailed}");
else
    Console.WriteLine(result.Message);
```

<div dir="rtl">

نمونه‌ی `Data`:

</div>

```json
{
  "Data": {
    "MsgID": "A41D7E30-5C96-4B28-8F17-2E90B6D4735C",
    "VoiceID": "6F2C9A14-73B8-4D05-9E61-C8A7150B3D92",
    "Title": "یادآوری نوبت",
    "AddDate": "2026-12-20T09:15:00",
    "AddDateFarsi": "1405/9/29 09:15:00",
    "ScheduleDate": "2026-12-20T09:15:00",
    "ScheduleDateFarsi": "1405/9/29 09:15:00",
    "RecCount": 250,
    "SendStatus": 3,
    "SendDate": "2026-12-20T09:16:00",
    "SendDateFarsi": "1405/9/29 09:16:00",
    "RecSuccess": 243,
    "RecFailed": 7,
    "SendDes": null
  }
}
```

<div dir="rtl">

> **نکته:** اطلاعات پیام داخل `result.Data.Data` است. `SendStatus` عدد صحیح و یکی از مقدارهای `0`، `1`، `2`، `3`، `4`، `5`، `6` و `8` است.

### دریافت مانده‌ی اعتبار — User/GetPulse

مانده‌ی اعتبار حساب بر حسب پالس.

این سرویس پارامتر ورودی ندارد.

</div>

```csharp
using ZarinCall.Services;

var result = await UserGetPulseService.PostAsync();

if (result.Success)
    Console.WriteLine(result.Data?.Pulse);
else
    Console.WriteLine(result.Message);
```

<div dir="rtl">

نمونه‌ی `Data`:

</div>

```json
{
  "Pulse": 52400
}
```

<div dir="rtl">

> **نکته:** این سرویس تماسی برقرار نمی‌کند و برای بررسی درستی کلید نیز مناسب است (بخش ۸).

### انتقال اعتبار به کاربر — User/TransferPulse

انتقال پالس از حساب کسب‌وکار به کاربر زیرمجموعه.

| نام | نوع | اجباری | توضیح | نمونه‌مقدار |
|---|---|---|---|---|
| `userId` | `string` | بله | شناسه‌ی کاربر گیرنده‌ی اعتبار | `3e8b5c71-0f4a-4962-a7d3-91c6e2f80b54` |
| `pulseAmount` | `int` | بله | مقدار پالس برای انتقال | `5000` |
| `description` | `string` | بله | شرح انتقال | `شارژ ماهانه‌ی شعبه` |

</div>

```csharp
using ZarinCall.Services;

var result = await UserTransferPulseService.PostAsync(
    userId: "3e8b5c71-0f4a-4962-a7d3-91c6e2f80b54",
    pulseAmount: 5000,
    description: "شارژ ماهانه‌ی شعبه");

if (result.Success)
    Console.WriteLine("اعتبار منتقل شد.");
else
    Console.WriteLine(result.Message);
```

<div dir="rtl">

این سرویس فیلد نتیجه ندارد و `Data` همیشه `null` است.

> **نکته:** این سرویس اعتبار را از حساب شما منتقل می‌کند؛ پیش از فراخوانی، شناسه‌ی کاربر و مقدار پالس را بررسی کنید.

### ثبت‌نام کاربر — User/SignUp

ثبت‌نام کاربر زیرمجموعه‌ی کسب‌وکار.

| نام | نوع | اجباری | توضیح | نمونه‌مقدار |
|---|---|---|---|---|
| `mobile` | `string` | بله | شماره‌ی موبایل | `09120000000` |
| `domain` | <code dir="ltr">string?</code> | خیر | دامنه‌ی کسب‌وکار؛ از پشتیبانی زرین کال دریافت می‌شود | `دامنه‌ی دریافتی از پشتیبانی` |
| `ownerCode` | <code dir="ltr">string?</code> | خیر | کد کاربر معرف، برای کارمزد معرفی | `کد معرف` |
| `firstName` | <code dir="ltr">string?</code> | خیر | نام | `نام کاربر` |
| `lastName` | <code dir="ltr">string?</code> | خیر | نام خانوادگی | `نام خانوادگی کاربر` |
| `company` | <code dir="ltr">string?</code> | خیر | نام شرکت یا کسب‌وکار | `نام شرکت کاربر` |
| `email` | <code dir="ltr">string?</code> | خیر | نشانی ایمیل | `نشانی ایمیل کاربر` |

</div>

```csharp
using ZarinCall.Services;

var result = await UserSignUpService.PostAsync(
    mobile: "09120000000",
    domain: "دامنه‌ی دریافتی از پشتیبانی",
    firstName: "نام کاربر",
    lastName: "نام خانوادگی کاربر");

if (result.Success)
    Console.WriteLine(result.Data?.ID);
else
    Console.WriteLine(result.Message);
```

<div dir="rtl">

نمونه‌ی `Data`:

</div>

```json
{
  "ID": "3e8b5c71-0f4a-4962-a7d3-91c6e2f80b54"
}
```

<div dir="rtl">

> **نکته:** مقدار `domain` را پیش از استفاده از پشتیبانی زرین کال دریافت کنید. پارامترهای اختیاری بدون مقدار، ارسال نمی‌شوند.

### بارگذاری فایل صوتی — Voice/UploadBase64

بارگذاری فایل صوتی با محتوای Base64.

| نام | نوع | اجباری | توضیح | نمونه‌مقدار |
|---|---|---|---|---|
| `fileName` | `string` | بله | نام فایل همراه با پسوند | `welcome.wav` |
| `fileByteBase64` | `string` | بله | محتوای فایل به‌صورت Base64 | رشته‌ی Base64 فایل |

</div>

```csharp
using ZarinCall.Services;

var result = await VoiceUploadBase64Service.PostAsync(filePath: "welcome.wav");

if (result.Success)
    Console.WriteLine(result.Data?.VoiceID);
else
    Console.WriteLine(result.Message);
```

<div dir="rtl">

نمونه‌ی `Data`:

</div>

```json
{
  "VoiceID": "6F2C9A14-73B8-4D05-9E61-C8A7150B3D92"
}
```

<div dir="rtl">

> **نکته:** برای بارگذاری از روی دیسک کافی است مسیر فایل را به <code dir="ltr">PostAsync(filePath: ...)</code> بدهید؛ SDK نام و محتوای Base64 را خودش آماده می‌کند. اگر فایل در دسترس نباشد، `Success` برابر `false` است و دلیل در `Message` می‌آید. اگر محتوای Base64 را از پیش دارید، از <code dir="ltr">PostAsync(fileName: ..., fileByteBase64: ...)</code> استفاده کنید.

### دریافت مشخصات فایل صوتی — Voice/Get

مشخصات یک فایل صوتی ذخیره‌شده.

| نام | نوع | اجباری | توضیح | نمونه‌مقدار |
|---|---|---|---|---|
| `voiceId` | `string` | بله | شناسه‌ی فایل صوتی | `6F2C9A14-73B8-4D05-9E61-C8A7150B3D92` |

</div>

```csharp
using ZarinCall.Services;

var result = await VoiceGetService.PostAsync(voiceId: "6F2C9A14-73B8-4D05-9E61-C8A7150B3D92");

if (result.Success)
    Console.WriteLine($"{result.Data?.Data?.Title}: {result.Data?.Data?.Duration} ثانیه");
else
    Console.WriteLine(result.Message);
```

<div dir="rtl">

نمونه‌ی `Data`:

</div>

```json
{
  "Data": {
    "VoiceID": "6F2C9A14-73B8-4D05-9E61-C8A7150B3D92",
    "AddDate": "2026-12-20T09:15:00",
    "AddDateFarsi": "1405/9/29 09:15:00",
    "Title": "یادآوری نوبت",
    "Duration": 18,
    "VoiceStatus": 2,
    "MediaTypeName": "audio/mpeg",
    "DataSize": 288044,
    "StoreForEver": true
  }
}
```

<div dir="rtl">

> **نکته:** مشخصات فایل داخل `result.Data.Data` است. `VoiceStatus` عدد صحیح و یکی از مقدارهای `0`، `2` و `3` است.

### حذف فایل صوتی — Voice/Delete

حذف یک فایل صوتی ذخیره‌شده.

| نام | نوع | اجباری | توضیح | نمونه‌مقدار |
|---|---|---|---|---|
| `voiceId` | `string` | بله | شناسه‌ی فایل صوتی | `6F2C9A14-73B8-4D05-9E61-C8A7150B3D92` |

</div>

```csharp
using ZarinCall.Services;

var result = await VoiceDeleteService.PostAsync(voiceId: "6F2C9A14-73B8-4D05-9E61-C8A7150B3D92");

if (result.Success)
    Console.WriteLine("فایل صوتی حذف شد.");
else
    Console.WriteLine(result.Message);
```

<div dir="rtl">

این سرویس فیلد نتیجه ندارد و `Data` همیشه `null` است.

> **نکته:** این سرویس فایل صوتی را از حساب شما حذف می‌کند؛ پیش از فراخوانی از درستی شناسه مطمئن شوید.

### فهرست فایل‌های صوتی — Voice/List

فهرست صفحه‌بندی‌شده‌ی فایل‌های صوتی حساب.

| نام | نوع | اجباری | توضیح | نمونه‌مقدار |
|---|---|---|---|---|
| `addDateFrom` | <code dir="ltr">string?</code> | خیر | فیلتر از تاریخ درج (میلادی) | `2026-12-01T00:00:00` |
| `addDateTo` | <code dir="ltr">string?</code> | خیر | فیلتر تا تاریخ درج (میلادی) | `2026-12-20T23:59:59` |
| `voiceStatus` | <code dir="ltr">int?</code> | خیر | فیلتر وضعیت فایل صوتی: 0، 2 یا 3 | `2` |
| `page` | `int` | خیر | شماره‌ی صفحه؛ پیش‌فرض 1 | `1` |
| `pageSize` | `int` | خیر | تعداد در هر صفحه؛ پیش‌فرض 100 | `20` |
| `search` | <code dir="ltr">string?</code> | خیر | کلیدواژه‌ی جستجو | `نوبت` |

</div>

```csharp
using ZarinCall.Services;

var result = await VoiceListService.PostAsync(page: 1, pageSize: 20, search: "نوبت");

if (result.Success)
    Console.WriteLine($"تعداد: {result.Data?.DataList?.Count}");
else
    Console.WriteLine(result.Message);
```

<div dir="rtl">

نمونه‌ی `Data`:

</div>

```json
{
  "DataList": [
    {
      "VoiceID": "6F2C9A14-73B8-4D05-9E61-C8A7150B3D92",
      "AddDate": "2026-12-20T09:15:00",
      "AddDateFarsi": "1405/9/29 09:15:00",
      "Title": "یادآوری نوبت",
      "Duration": 18,
      "VoiceStatus": 2,
      "MediaTypeName": "audio/mpeg",
      "DataSize": 288044,
      "StoreForEver": true
    }
  ]
}
```

<div dir="rtl">

> **نکته:** فهرست فایل‌ها داخل `result.Data.DataList` است و مشخصات هر عضو با خروجی `Voice/Get` یکسان است.

### دریافت محتوای فایل صوتی — Voice/Download

دریافت نام و محتوای Base64 فایل صوتی.

| نام | نوع | اجباری | توضیح | نمونه‌مقدار |
|---|---|---|---|---|
| `voiceId` | `string` | بله | شناسه‌ی فایل صوتی | `6F2C9A14-73B8-4D05-9E61-C8A7150B3D92` |

</div>

```csharp
using ZarinCall.Services;

var result = await VoiceDownloadService.PostAsync(voiceId: "6F2C9A14-73B8-4D05-9E61-C8A7150B3D92");

if (result.Success)
    Console.WriteLine($"{result.Data?.FileName}: {result.Data?.FileByteBase64?.Length}");
else
    Console.WriteLine(result.Message);
```

<div dir="rtl">

نمونه‌ی `Data`:

</div>

```json
{
  "FileName": "welcome.wav",
  "FileByteBase64": "UklGRiQAAABXQVZF..."
}
```

<div dir="rtl">

> **نکته:** برای ذخیره‌ی فایل، `FileByteBase64` را با `Convert.FromBase64String` به بایت تبدیل کنید و نام و مسیر فایل را خود برنامه تعیین کند.

### تبدیل متن به فایل صوتی — Voice/TextToVoice

ساخت فایل صوتی از متن با گوینده‌ی آقا یا خانم.

| نام | نوع | اجباری | توضیح | نمونه‌مقدار |
|---|---|---|---|---|
| `title` | `string` | بله | عنوان فایل صوتی | `یادآوری نوبت` |
| `gender` | `int` | بله | گوینده: آقا = 1، خانم = 2 | `2` |
| `text` | `string` | بله | متن فایل صوتی | `نوبت شما فردا ساعت ده صبح است.` |
| `saveDays` | `int` | بله | مدت نگه‌داری فایل به روز؛ 0 یعنی فقط تبدیل | `7` |
| `speechType` | `int` | بله | موتور تبدیل متن به صوت: هوش مصنوعی = 1، نسل قبل = 2 | `1` |

</div>

```csharp
using ZarinCall.Services;

var result = await VoiceTextToVoiceService.PostAsync(
    title: "یادآوری نوبت", gender: 2,
    text: "نوبت شما فردا ساعت ده صبح است.",
    saveDays: 7, speechType: 1);

if (result.Success)
    Console.WriteLine(result.Data?.VoiceID);
else
    Console.WriteLine(result.Message);
```

<div dir="rtl">

نمونه‌ی `Data`:

</div>

```json
{
  "VoiceID": "6F2C9A14-73B8-4D05-9E61-C8A7150B3D92",
  "VoiceBase64": null
}
```

<div dir="rtl">

> **نکته:** با `saveDays` بزرگ‌تر از صفر، `VoiceID` و با `saveDays: 0`، `VoiceBase64` برمی‌گردد.

## ۷. سناریوهای پرکاربرد

در هر سه سناریو ورودی پیش از ارسال بررسی می‌شود، هر مرحله یک فراخوانی دارد و پس از `Success == false` برنامه پیام را نمایش می‌دهد و متوقف می‌شود.

### سناریو ۱ — ورود با کد تایید تلفنی

کد سمت برنامه تولید می‌شود، پنج دقیقه اعتبار دارد، پس از مصرف حذف می‌شود و ارسال مجدد آن تا دو دقیقه ممکن نیست. این کلاس برای پروژه‌ی ASP.NET Core است؛ آن را با <code dir="ltr">builder.Services.AddMemoryCache()</code> و <code dir="ltr">builder.Services.AddSingleton&lt;OtpLogin&gt;()</code> ثبت کنید.

</div>

```csharp
using System.Security.Cryptography;
using Microsoft.Extensions.Caching.Memory;
using ZarinCall.Services;

public sealed class OtpLogin(IMemoryCache cache)
{
    public async Task<string> SendAsync(string number)
    {
        if (number.Length != 11 || number[0] != '0' || !number.All(char.IsAsciiDigit)) return "شماره معتبر نیست.";
        if (cache.TryGetValue($"wait:{number}", out _)) return "برای ارسال مجدد کمی صبر کنید.";
        cache.Set($"wait:{number}", true, TimeSpan.FromMinutes(2));
        var code = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
        var result = await MessageSendOTPService.PostAsync(code, number);
        if (!result.Success) return result.Message ?? "ارسال ناموفق بود.";

        cache.Set($"code:{number}", code, TimeSpan.FromMinutes(5));
        return "کد تایید با تماس تلفنی برای شما خوانده می‌شود.";
    }
    public bool Verify(string number, string input)
    {
        if (!cache.TryGetValue($"code:{number}", out string? code) || code != input) return false;
        cache.Remove($"code:{number}");
        return true;
    }
}
```

<div dir="rtl">

> **هشدار:** کد تایید را در پاسخ HTTP یا لاگ برنگردانید. تعداد دفعات بررسی کد را نیز برای هر شماره محدود کنید. اگر برنامه روی چند سرور اجرا می‌شود، به‌جای `IMemoryCache` از `IDistributedCache` استفاده کنید.

### سناریو ۲ — پیام صوتی از روی متن

متن به فایل صوتی تبدیل و سپس ارسال می‌شود. `MsgID` را نگه دارید و وضعیت را بعداً، در یک درخواست جداگانه، با `GetStatusAsync` دریافت کنید.

</div>

```csharp
using ZarinCall.Services;

public static class VoiceMessage
{
    public static async Task<string> SendAsync(string text, string number)
    {
        if (string.IsNullOrWhiteSpace(text) || number.Length != 11) return "متن یا شماره معتبر نیست.";

        var voice = await VoiceTextToVoiceService.PostAsync("یادآوری نوبت", 2, text, saveDays: 7, speechType: 1);
        if (!voice.Success) return $"خطا در ساخت صوت: {voice.Message}";
        if (voice.Data?.VoiceID is not string voiceId) return "شناسه‌ی فایل صوتی دریافت نشد.";

        var message = await MessageSendService.PostAsync(voiceId, [number]);
        if (!message.Success) return $"خطا در ارسال: {message.Message}";
        return $"شناسه‌ی پیام (MsgID): {message.Data?.MsgID}";
    }

    public static async Task<string> GetStatusAsync(string msgId)
    {
        var status = await MessageGetService.PostAsync(msgId);
        if (!status.Success) return $"خطا در دریافت وضعیت: {status.Message}";
        return $"موفق: {status.Data?.Data?.RecSuccess}، ناموفق: {status.Data?.Data?.RecFailed}";
    }
}
```

<div dir="rtl">

### سناریو ۳ — بررسی مانده‌ی اعتبار پیش از ارسال گروهی

حداقل اعتبار لازم را خود برنامه تعیین می‌کند و ارسال فقط در صورت کافی بودن مانده انجام می‌شود.

</div>

```csharp
using ZarinCall.Services;

const int minimumPulse = 1000;
const string voiceId = "6F2C9A14-73B8-4D05-9E61-C8A7150B3D92";
string[] numbers = ["09120000000", "02100000000"];

if (numbers.Length == 0 || numbers.Any(number => number.Length != 11))
{
    Console.WriteLine("فهرست گیرندگان معتبر نیست.");
    return;
}

var balance = await UserGetPulseService.PostAsync();
if (!balance.Success || balance.Data is null)
{
    Console.WriteLine($"خطا در دریافت اعتبار: {balance.Message}");
    return;
}
if (balance.Data.Pulse < minimumPulse)
{
    Console.WriteLine($"اعتبار کافی نیست. مانده: {balance.Data.Pulse}");
    return;
}
var message = await MessageSendService.PostAsync(voiceId, numbers);
Console.WriteLine(message.Success ? $"MsgID: {message.Data?.MsgID}" : $"خطا در ارسال: {message.Message}");
```

<div dir="rtl">

## ۸. بررسی اتصال و کلید

این دو گام هیچ تماسی برقرار نمی‌کنند.

**گام ۱ — مسیر شبکه.** دستور زیر را روی سرور خود اجرا کنید:

</div>

```bash
curl https://ws.zarincall.ir/apiv2/Connection/Check
```

<div dir="rtl">

پاسخ متنی که با `ok` شروع می‌شود یعنی سرور زرین کال در دسترس است. این سرویس به کلید نیاز ندارد، پس درستی کلید را نشان نمی‌دهد. همین بررسی با سرویس `Connection/Check` در خود SDK هم انجام می‌شود.

**گام ۲ — درستی کلید.** این قطعه کد برای health check سرویس شما نیز مناسب است:

</div>

```csharp
using ZarinCall.Services;

var result = await UserGetPulseService.PostAsync();

Console.WriteLine(result.Success
    ? $"کلید معتبر است. مانده‌ی اعتبار: {result.Data?.Pulse}"
    : $"خطا {result.Code}: {result.Message}");
```

<div dir="rtl">

موفق بودن یعنی کلید معتبر است و مانده‌ی اعتبار در `Pulse` برمی‌گردد. کد `403` یعنی کلید نامعتبر است یا IP سرور شما مجاز نیست.

## ۹. مدیریت خطا

فقط `Success` را بررسی کنید:

- مقدار `Success == true` یعنی پاسخ پردازش شده و قابل استفاده است و `Data` نتیجه‌ی موردنظر را دارد.
- هر چیزی غیر از آن یعنی ناموفق؛ دلیل در `Message` و معادل عددی همان دلیل در `Code` است.

مقدار `Code == 403` یعنی مشکل در کلید یا محدودیت IP آن. کد HTTP در این SDK وجود ندارد و همه‌ی پاسخ‌ها، حتی ۴۰۳، با همان قالب <code dir="ltr">ApiResult&lt;T&gt;</code> برمی‌گردند.

خطاهای رایج:

| مشکل | راه‌حل |
|---|---|
| کلید تنظیم نشده است | متغیر محیطی `ZARINCALL_TOKEN` یا `ZarinCallConfig.Token` را تنظیم کنید و پس از تغییر متغیر محیطی، برنامه را دوباره اجرا کنید |
| IP سرور مجاز نیست | محدودیت IP کلید را در پنل [https://my.zarincall.ir](https://my.zarincall.ir) بررسی کنید |
| مسیر خروجی سرور بسته است | دسترسی خروجی به `ws.zarincall.ir` روی پورت ۴۴۳ را باز کنید و گام ۱ بخش ۸ را اجرا کنید |
| خطای گواهی در محیط داخلی | گواهی معتبر را روی سرور نصب کنید (زیربخش «اعتبارسنجی SSL» در بخش ۳) |

> **مهم:** فراخوانی سرویس‌ها را در حلقه‌ی بی‌نهایت قرار ندهید. استفاده از Polly یا هر سازوکار Retry برای این سرویس‌ها توصیه نمی‌شود، چون هر فراخوانی هزینه دارد.

## ۱۰. نکات امنیتی و عملیاتی

- این SDK را فقط سمت سرور (ASP.NET، Worker Service یا کنسول روی سرور) اجرا کنید. آن را در برنامه‌ای که به دست کاربر نهایی می‌رسد (WPF، WinForms، MAUI، Blazor WebAssembly یا موبایل) قرار ندهید، چون کلید از باینری قابل استخراج است.
- کلید را در `appsettings.json` عمومی یا گیت نگذارید؛ از متغیر محیطی یا User Secrets استفاده کنید.
- پس از تحویل پروژه کلید را حذف کنید و مالک پروژه کلید خودش را بسازد.
- روی فرم‌ها قفل ضد ارسال دوباره بگذارید تا یک درخواست دو بار ثبت نشود.
- ورودی کاربر را قبل از ارسال اعتبارسنجی کنید.
- شیء `HttpClient` در SDK مشترک است و نباید به‌ازای هر درخواست ساخته شود.

## ۱۱. پشتیبانی و منابع

- وب‌سایت: [https://www.zarincall.ir](https://www.zarincall.ir)
- پنل کاربری: [https://my.zarincall.ir](https://my.zarincall.ir)
- نمونه‌کد سایر زبان‌ها: [https://ws.zarincall.ir/code](https://ws.zarincall.ir/code)
- محیط تست: [https://ws.zarincall.ir/test](https://ws.zarincall.ir/test)
- مشخصات OpenAPI: [https://ws.zarincall.ir/json](https://ws.zarincall.ir/json)
- مستندات Postman: [https://documenter.getpostman.com/view/15680541/TzRPjUYw](https://documenter.getpostman.com/view/15680541/TzRPjUYw)
- مخزن: [https://github.com/zarincall/dotnet-sdk](https://github.com/zarincall/dotnet-sdk)
- بسته‌ی NuGet: [https://www.nuget.org/packages/ZarinCall](https://www.nuget.org/packages/ZarinCall)
- تعرفه‌ها: [https://www.zarincall.ir/pricing/&lrm;](https://www.zarincall.ir/pricing/)
- تلفن: `90009955`
- ایمیل: [info@zarincall.ir](mailto:info@zarincall.ir)
- نشانی: تهران، خیابان مطهری، پلاک ۲۸
- شبکه‌های اجتماعی: [تلگرام](https://t.me/zarincall)، [بله](https://ble.ir/zarincall)، [روبیکا](https://rubika.ir/zarincall)، [اینستاگرام](https://instagram.com/zarincall)، [لینکدین](https://linkedin.com/company/zarincall)

</div>

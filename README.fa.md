<div dir="rtl">

# Monitoring XS

[English](README.md) | **فارسی**

</div>

[![CI](https://github.com/rezamxs/MonitoringXS/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/rezamxs/MonitoringXS/actions/workflows/ci.yml)
[![CodeQL](https://github.com/rezamxs/MonitoringXS/actions/workflows/codeql.yml/badge.svg?branch=main)](https://github.com/rezamxs/MonitoringXS/actions/workflows/codeql.yml)
[![Release](https://img.shields.io/github/v/release/rezamxs/MonitoringXS?sort=semver&include_prereleases=true&style=flat-square&color=087F8C)](https://github.com/rezamxs/MonitoringXS/releases)
[![Release asset downloads](https://img.shields.io/github/downloads/rezamxs/MonitoringXS/total?style=flat-square&label=asset%20downloads&color=4267AC)](https://github.com/rezamxs/MonitoringXS/releases)
[![MIT license](https://img.shields.io/badge/license-MIT-42526A?style=flat-square)](LICENSE)

<div dir="rtl">

وقتی مرورگر ده‌ها فرایند دارد، کدام برنامه بیشترین حافظه را مصرف می‌کند؟ **Monitoring XS** مصرف پردازنده، حافظه، دیسک، شبکه و GPU را برای هر برنامه یک‌جا نشان می‌دهد. دادهٔ ناموجود با صفر تفاوت دارد و در برنامه جداگانه مشخص می‌شود.

[دریافت نسخهٔ بتای ویندوز](https://github.com/rezamxs/MonitoringXS/releases/tag/v1.0.2) · [معماری](docs/ARCHITECTURE.md) · [گزارش عملکرد](docs/PERFORMANCE.md)

![نمای واقعی Monitoring XS در ویندوز با دسته‌بندی برنامه‌ها و متریک‌های زنده CPU، حافظه، دیسک، شبکه و GPU](docs/images/running-apps.png)

<details>
<summary>مثال تصویری از تجمیع چهار فرایند</summary>

![تجمیع مصرف پردازنده و حافظهٔ چهار فرایند مرورگر در یک کارت](docs/images/process-grouping.png)

*نمای شماتیک با دادهٔ نمونه. چهار فرایند مرورگر در مجموع ۱۲٫۴٪ از پردازنده و ۱٬۰۲۴ مگابایت حافظه مصرف می‌کنند.*

</details>

---

## دانلود و نصب

آخرین پیش‌انتشار بتا: **[v1.0.2 — MonitoringXS-1.0.2-x64.msi](https://github.com/rezamxs/MonitoringXS/releases/tag/v1.0.2)** ([همه‌ی نسخه‌ها](https://github.com/rezamxs/MonitoringXS/releases)).

۱. فایل `MonitoringXS-1.0.2-x64.msi` را دانلود و اجرا کنید. نصب برای همه‌ی کاربران سیستم انجام می‌شود و یک بار تأیید مدیر (UAC) می‌خواهد.
۲. نصب‌کننده **هنوز امضای دیجیتال ندارد**، پس ممکن است Windows SmartScreen پیام *«Windows protected your PC»* را نشان دهد. فقط اگر فایل را از صفحه‌ی Releases همین مخزن گرفته‌اید، روی **More info ← Run anyway** بزنید.
۳. **Monitoring XS** را از منوی Start باز کنید (میان‌بر دسکتاپ اختیاری است).

این MSI مستقل است (به نصب جداگانه‌ی `.NET` یا Windows App SDK نیاز ندارد) و از نصب، تعمیر، ارتقا، نصب بی‌صدا (`/qn`) و حذف پشتیبانی می‌کند ([جزئیات](docs/INSTALLER.md)). تنظیمات و تاریخچه در `%LOCALAPPDATA%\MonitoringXS` هنگام حذف باقی می‌مانند؛ برای پاک‌سازی کامل آن پوشه را دستی حذف کنید.

### پیش‌نیازها

| حالت | نیازمندی‌ها |
| --- | --- |
| **اجرا** | ویندوز ۱۰ نسخه‌ی 1809 (build 17763) یا جدیدتر، یا ویندوز ۱۱ — x64 (معماری ARM64 هدف‌گذاری شده اما هنوز بسته‌بندی نشده) |
| **ساخت از سورس** | `.NET 10 SDK` (`10.0.100` یا feature band جدیدتر؛ ببینید [`global.json`](global.json))، Visual Studio 2026 با workload **WinUI application development** و Windows SDK به‌روز |

---

## قابلیت‌ها در یک نگاه

| بخش | وضعیت فعلی در `main` |
| --- | --- |
| **کشف برنامه‌ها** | کشف Win32 و MSIX، جداسازی برنامه‌های پرتابل/ثبت‌نشده، گروه‌بندی برنامه‌های منطقی با شواهد، سطح اطمینان و نماهای Beginner/Advanced |
| **معیارهای اصلی** | CPU، working set و Process I/O به تفکیک برنامه از شمارنده‌های ویندوز |
| **دیسک و شبکه** | نسبت‌دادن مصرف دیسک فیزیکی و TCP/UDP از طریق ETW کرنل در سرویس اختیاری `PrivilegedEtwBroker` (`LocalSystem`) |
| **GPU** | میزان استفاده از موتورهای GPU و حافظه‌ی اختصاصی/مشترک از طریق شمارنده‌های WDDM ویندوز (`GPU Engine` و `GPU Process Memory`) |
| **تاریخچه (History)** | پایگاه داده‌ی محلی SQLite (`WAL` + `auto_vacuum` افزایشی) با نگهداری ۲۴ ساعته، خلاصه‌سازی ۵ دقیقه‌ای، نشست‌های PID + زمان شروع، بازه‌های ۵ دقیقه تا ۲۴ ساعت، نمودارهایی با نمایش شکاف داده و tooltip — برنامه‌های بسته‌شده هم در بازه‌ی نگهداری قابل مشاهده‌اند |
| **Process Intelligence** | جستجو، ناشر، نسخه‌ی فایل، معماری، والد، threadها/handleها، کپی امن جزئیات و عملیات End Task / End Process Tree / Open File Location با اعتبارسنجی مجدد PID + زمان شروع |
| **مرکز Diagnostics** | نمایش وضعیت سلامت روی همان snapshot/broker/history موجود (بدون حلقه‌ی پایش دوم) |
| **بومی‌سازی و ظاهر** | انگلیسی و فارسی (`fa-IR`، کاملاً راست‌به‌چپ)، تم‌های System/Light/Dark، چیدمان واکنش‌گرا و نمایش صریح وضعیت در دسترس بودن معیارها |
| **کارایی و نصب** | یک runtime واحد (`MonitoringRuntime` / snapshot hub)، کاهش نمونه‌برداری هنگام minimize شدن، GC غیرهم‌زمان، سرویس فشرده و نصب‌کننده‌ی MSI |

### کارهای باقی‌مانده

- صفحه‌های Dashboard و Portable Apps هنوز پیاده‌سازی نشده‌اند و در منو دیده نمی‌شوند.
- عملیات روی برنامه‌های متوقف‌شده (بستن عادی، راه‌اندازی مجدد، حذف).
- اعتبارسنجی گسترده‌تر روی درایورهای GPU، نشست‌های remote، آداپتورهای مجازی، High Contrast، مقیاس ۱۵۰–۲۰۰٪، Snap Layouts و صفحه‌خوان‌ها.
- امضای دیجیتال نسخه‌ها و مدیریت پویای تغییر نشست broker در سناریوهای چندنشستی/RDP.

---

## نحوه‌ی کار

```mermaid
flowchart TD
  A["Windows collectors"] --> C["Capture pipeline"]
  B["Optional ETW broker"] --> C
  C --> D["Application snapshots"]
  D --> E["WinUI views"]
  D --> F["Local history queue"]
  F --> G["SQLite"]
```

### تصمیم فنی و نتیجهٔ آزمون

[مسیر جمع‌آوری داده](src/MonitoringXS.Application/MonitoringCapturePipeline.cs) برای هر منبع محدودیت زمانی دارد تا یک منبع کند چرخهٔ بعدی را متوقف نکند. [آزمون‌ها](tests/MonitoringXS.Application.Tests/MonitoringCapturePipelineTests.cs) رفتار برنامه را هنگام تأخیر و لغو درخواست بررسی می‌کنند.

در [آزمون ۲۶ ژوئیهٔ ۲۰۲۶](docs/PERFORMANCE.md#2026-07-26-gpu-stabilization-rerun) روی یک دستگاه با ویندوز ۱۰، رابط کاربری در هر ۹۰ نمونه پاسخ‌گو بود. میانگین مصرف CPU در دو بازهٔ ۳۰ ثانیه‌ای پس از گرم‌شدن به‌ترتیب ۰٫۶۷٪ و ۰٫۶۴٪ بود. این اعداد به اجرای آزمایشی همان دستگاه با بیلد Debug مربوط‌اند.

### اجزای برنامه

۱. **runtime واحد جمع‌آوری:** `MonitoringRuntime` snapshotهای تغییرناپذیر را جمع‌آوری و در `MonitoringSnapshotHub` منتشر می‌کند؛ صفحه‌های UI بدون ساختن collector تکراری مشترک می‌شوند.
۲. **برنامه‌ی بدون دسترسی مدیر + broker محدود:** خود برنامه همیشه با سطح `asInvoker` اجرا می‌شود. دیسک فیزیکی و شبکه به ETW کرنل نیاز دارند که داخل `MonitoringXS.PrivilegedEtwBroker` (`LocalSystem`) و از طریق named pipe مخصوص هر کاربر/نشست (با ACL صریح، بررسی مسیر/ACL فایل اجرایی و پروتکل v1) کار می‌کند. ببینید: [docs/SECURITY.md](docs/SECURITY.md) و [ADR 0004](docs/adr/0004-privileged-etw-broker-service.md).
۳. **تاریخچه‌ی کاملاً محلی:** داده‌ها به‌صورت ناهمگام در `%LOCALAPPDATA%\MonitoringXS\history.db` ذخیره می‌شوند و UI فقط از طریق `IMetricHistoryStore` می‌خواند.

### مجوز آمار ویژه (نسخه‌های بتای بدون امضا)

نسخه‌ی امضاشده فقط به برنامه‌ای با گواهی معتبر هم‌ناشر اعتماد می‌کند. در نسخه‌های بتای بدون امضا، سرویس تا پیش از اجازهٔ صریح مدیر سیستم به برنامه اعتماد نمی‌کند:

- در اولین اجرا، دکمه‌ی **Allow** یک بار UAC نشان می‌دهد و مقدار `AllowUnsignedClient = 1` را در `HKLM\SOFTWARE\MonitoringXS\PrivilegedMetrics` (با DACL محافظت‌شده مخصوص مدیر) ثبت می‌کند.
- **Not now** باعث می‌شود CPU، حافظه، Process I/O، GPU و تاریخچه عادی کار کنند و فقط دیسک و شبکه ناموجود بمانند.
- هر زمان خواستید می‌توانید از **تنظیمات ← پایش پیشرفته** اجازه را تغییر دهید یا لغو کنید. حذف برنامه و ارتقاهای اصلی این تنظیم را پاک می‌کنند.

هیچ داده‌ای از کامپیوتر شما ارسال نمی‌شود.

---

## ساخت از سورس

</div>

```powershell
git clone https://github.com/rezamxs/MonitoringXS.git
cd MonitoringXS
dotnet restore MonitoringXS.sln
# Integration tests build this helper outside the solution, matching CI:
dotnet restore tests/MonitoringXS.ProcessActionTestHelper/MonitoringXS.ProcessActionTestHelper.csproj
dotnet build MonitoringXS.sln -c Release --no-restore
dotnet test MonitoringXS.sln -c Release --no-build
```

<div dir="rtl">

اجرای محلی (x64):

</div>

```powershell
dotnet run --project src/MonitoringXS.App/MonitoringXS.App.csproj -c Debug -p:Platform=x64
```

<div dir="rtl">

### مدیریت broker هنگام اجرا از سورس

نصب (از PowerShell با دسترسی مدیر):

</div>

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File ".\scripts\privileged-broker\Manage-PrivilegedBroker.ps1" -Mode Install
```

<div dir="rtl">

وضعیت (بدون دسترسی مدیر) و حذف (با دسترسی مدیر):

</div>

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File ".\scripts\privileged-broker\Manage-PrivilegedBroker.ps1" -Mode Status
powershell.exe -NoProfile -ExecutionPolicy Bypass -File ".\scripts\privileged-broker\Manage-PrivilegedBroker.ps1" -Mode Remove
```

<div dir="rtl">

ساخت محلی MSI (خروجی در `.artifacts\validation\installer-packaging\package`):

</div>

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File ".\scripts\installer\Build-Installer.ps1" -Configuration Release
```

<div dir="rtl">

---

## ساختار پروژه

| پروژه | نقش |
| --- | --- |
| `src/MonitoringXS.Core` | مدل‌های تغییرناپذیر و interfaceها |
| `src/MonitoringXS.Application` | runtime، snapshot hub و use caseها |
| `src/MonitoringXS.Platform.Windows` | کشف، متادیتا، ETW/PDH، ارتباط broker و عملیات پروسه |
| `src/MonitoringXS.Collectors` | نمونه‌برداری، محاسبه‌ی نرخ و تجمیع معیارها |
| `src/MonitoringXS.Storage` | تاریخچه‌ی SQLite و تنظیمات/overrideهای JSON |
| `src/MonitoringXS.DesignSystem` | توکن‌های بصری Precision Glass |
| `src/MonitoringXS.App` | viewها، view modelها و منابع فارسی/انگلیسی WinUI 3 |
| `src/MonitoringXS.PrivilegedBroker` | سرویس اختیاری ETW کرنل (`LocalSystem`) |
| `src/MonitoringXS.ElevatedHelper` | جای‌نگهدار عمدی برای عملیات‌های آینده |

مرزهای معماری با `MonitoringXS.ArchitectureTests` (`ArchUnitNET`) تضمین می‌شوند. ببینید: [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md).

---

## مستندات

مستندات تفصیلی به زبان انگلیسی است:

- [مشخصات محصول](docs/PRODUCT_SPEC.md) · [معماری](docs/ARCHITECTURE.md) · [معنای معیارها](docs/METRICS.md)
- [نسبت‌دادن برنامه‌ها](docs/APPLICATION_ATTRIBUTION.md) · [کارایی](docs/PERFORMANCE.md) · [سیستم طراحی](docs/DESIGN_SYSTEM.md)
- [امنیت](docs/SECURITY.md) · [حریم خصوصی](docs/PRIVACY.md) · [نصب‌کننده‌ی ویندوز](docs/INSTALLER.md)
- [توسعه](docs/DEVELOPMENT.md) · [عیب‌یابی](docs/TROUBLESHOOTING.md) · [سبک مهندسی](docs/ENGINEERING_STYLE.md)
- [تغییرات نسخه‌ها](CHANGELOG.md) · [یادداشت‌های بایگانی‌شده](docs/archive/README.md)

## وضعیت و انتشار

بتای عمومی (`main`). هر تگ با الگوی `v*` از طریق [release.yml](.github/workflows/release.yml) تطابق نسخه با `installer/InstallerVersion.props` را بررسی می‌کند، MSI معماری x64 را می‌سازد و به‌صورت خودکار پیش‌انتشار GitHub می‌سازد.

## بازخورد و مشارکت

- **باگ‌ها:** [Bug Report](https://github.com/rezamxs/MonitoringXS/issues/new?template=bug_report.yml)
- **پیشنهاد قابلیت:** [Feature Request](https://github.com/rezamxs/MonitoringXS/issues/new?template=feature_request.yml)
- **مسائل امنیتی:** طبق [SECURITY.md](SECURITY.md) عمل کنید و در issue عمومی ننویسید.

پیش از ارسال pull request، [CONTRIBUTING.md](CONTRIBUTING.md) و [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md) را مطالعه کنید.

## منابع شخص ثالث و مجوز

فهرست بسته‌ها و فونت‌های شخص ثالث در [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md) آمده است.

منتشرشده تحت [مجوز MIT](LICENSE) — ساخته و نگهداری‌شده توسط [rezamxs](https://github.com/rezamxs).

</div>

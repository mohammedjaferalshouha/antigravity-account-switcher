[![Windows](https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4?logo=windows)](https://github.com/mohammedjaferalshouha/antigravity-account-switcher/releases/latest)
[![Release](https://img.shields.io/github/v/release/mohammedjaferalshouha/antigravity-account-switcher)](https://github.com/mohammedjaferalshouha/antigravity-account-switcher/releases/latest)
[![Download Latest](https://img.shields.io/badge/Download-Latest%20Portable-059669?logo=github)](https://github.com/mohammedjaferalshouha/antigravity-account-switcher/releases/latest/download/AntigravityAccountSwitcher-Portable.zip)
[![License](https://img.shields.io/badge/license-MIT-green.svg)](LICENSE)

<div dir="rtl">

# مبدّل حسابات أنتيجرافيتي

أداة مفتوحة المصدر لنظام ويندوز تتيح إضافة عدة حسابات مرة واحدة والتبديل بينها
لاحقًا دون تكرار تسجيل الخروج والدخول يدويًا.

![معاينة واجهة مبدّل حسابات أنتيجرافيتي](interface-preview.svg)

## المزايا

- واجهة عربية وإنجليزية مع اكتشاف لغة ويندوز تلقائيًا
- دعم جلستَي اعتماد أنتيجرافيتي الموحدة والقديمة
- حفظ الحساب النشط حاليًا دون تسجيل خروج ودخول، أو إضافة حسابات جديدة
- التبديل بين الحسابات المحفوظة بضغطة واحدة
- إعادة تسمية الحسابات المحفوظة وتخصيص أسماء اختصارات سطح المكتب بالعربية أو الإنجليزية
- مشاركة ملفات المشاريع والمحادثات المحلية بين الحسابات
- حماية بيانات الحسابات بواسطة نظام حماية ويندوز
- نسخة محمولة مع خيار التثبيت المحلي وإنشاء الاختصارات
- لا إعلانات ولا تتبع ولا عمليات تعمل في الخلفية

## التنزيل

نزّل أحدث حزمة محمولة مباشرة من
[التحميل المباشر لآخر إصدار](https://github.com/mohammedjaferalshouha/antigravity-account-switcher/releases/latest/download/AntigravityAccountSwitcher-Portable.zip)
أو استعرض جميع الملفات من
[صفحة الإصدارات](https://github.com/mohammedjaferalshouha/antigravity-account-switcher/releases/latest).

## التثبيت بواسطة بور شيل

</div>

```powershell
$url = "https://github.com/mohammedjaferalshouha/antigravity-account-switcher/releases/latest/download/AntigravityAccountSwitcher-Portable.zip"
$zip = Join-Path $env:TEMP "AntigravityAccountSwitcher.zip"
$folder = Join-Path $env:USERPROFILE "Downloads\AntigravityAccountSwitcher"
Invoke-WebRequest -Uri $url -OutFile $zip
Expand-Archive -LiteralPath $zip -DestinationPath $folder -Force
Start-Process (Join-Path $folder "AntigravityAccountSwitcher.exe")
```

<div dir="rtl">

## الاستخدام الأول

1. افتح المبدّل وثبّته محليًا عند الحاجة
2. اضغط «حفظ الحساب النشط حاليًا» لحفظ الحساب المسجّل دخوله الآن في أنتيجرافيتي دون تسجيل خروج
3. لإضافة حساب آخر، اضغط «إضافة حساب جديد» واختر اسمًا مختصرًا ثم أكمل تسجيل الدخول داخل أنتيجرافيتي
4. ارجع إلى رسالة المبدّل بعد ظهور البريد الصحيح واضغط موافق
5. اختر الحساب واضغط «تشغيل الحساب المحدد» أو استخدم اختصاره، ويمكنك استخدام «إعادة التسمية» لتعديل اسم الحساب أو تخصيص اسم اختصاره على سطح المكتب

يمكن تغيير اللغة في أي وقت من الزر أعلى النافذة، ويتذكر البرنامج الاختيار.

## الخصوصية والأمان

- لا يصدر البرنامج بيانات الاعتماد بنص مكشوف
- يحمي ويندوز بيانات الحسابات لكل مستخدم وكمبيوتر
- لا تنتقل الحسابات مع البرنامج أو الفلاشة
- لا يحذف البرنامج ملفات المشاريع أو المحادثات
- يجب على كل مستخدم إضافة حساباته مرة واحدة على كل كمبيوتر

## البناء من المصدر

</div>

```powershell
Set-ExecutionPolicy -Scope Process Bypass
.\build.ps1
```

<div dir="rtl">

## إخلاء المسؤولية

هذه أداة مجتمعية مستقلة وغير تابعة لجوجل أو مدعومة منها.

## الرخصة

منشورة بموجب [رخصة إم آي تي](LICENSE).

</div>

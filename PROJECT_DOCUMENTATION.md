# الدليل الهندسي والتاريخي الشامل لنظام «هويتي» (`Huwiyati`)

> [!NOTE]
> **طبيعة هذه الوثيقة:** هذا المستند ليس ملف تعريف سطحي لمنصة `GitHub`، بل هو **مرجع هندسي وتاريخي وتحليلي شامل** مستخرج مباشرةً من الشيفرة المصدرية الفعلية، وملفات ترحيل قواعد البيانات (`EF Core Migrations`)، وسجل التعديلات البرمجية (`Git History`)، وخطط التطوير المحفوظة في مجلد `Docs`. أُعدَّ ليكون المادة الأساسية التي تعتمد عليها في صياغة وتنقيح التوثيق الرسمي أو كتاب التخرج الخاص بمشروع `Huwiyati`.

---

## فهرس المحتويات

1. [القسم الأول: السجل التاريخي وتطور المشروع (`Historical Evolution & Project Timeline`)](#القسم-الأول-السجل-التاريخي-وتطور-المشروع)
   - [1.1 الرؤية المعمارية وتكوين الحل (`Huwiyati.sln`)](#11-الرؤية-المعمارية-وتكوين-الحل)
   - [1.2 الخط الزمني لطلبات الدمج (`PR #1` إلى `PR #21`)](#12-الخط-الزمني-لطلبات-الدمج)
   - [1.3 السجل التاريخي لترحيلات قاعدة البيانات (`21 Migrations`)](#13-السجل-التاريخي-لترحيلات-قاعدة-البيانات)
   - [1.4 المقارنة المرجعية: التخطيط الورقي مقابل التنفيذ الفعلي (`Docs vs Codebase`)](#14-المقارنة-المرجعية-التخطيط-الورقي-مقابل-التنفيذ-الفعلي)
2. [القسم الثاني: البنية المعمارية وخط أنابيب المعالجة (`Architecture & Request Pipeline`)](#القسم-الثاني-البنية-المعمارية-وخط-أنابيب-المعالجة)
   - [2.1 البنية النظيفة رباعية الطبقات (`Clean Architecture`)](#21-البنية-النظيفة-رباعية-الطبقات)
   - [2.2 نمط `Simplified CQRS` بدون وسيط (`Mediator-less Handlers`)](#22-نمط-cqrs-المبسط-بدون-وسيط)
   - [2.3 دورة حياة الطلب في خط المعالجة (`HTTP Request Pipeline`)](#23-دورة-حياة-الطلب-في-خط-المعالجة)
   - [2.4 المكونات العرضية المشتركة (`Cross-Cutting Concerns & Converters`)](#24-المكونات-العرضية-المشتركة)
3. [القسم الثالث: المرجع الكامل لقواعد البيانات والعلاقات (`Complete Database Schema`)](#القسم-الثالث-المرجع-الكامل-لقواعد-البيانات-والعلاقات)
   - [3.1 المواصفات العامة لمحرك البيانات وسياسات التكامل](#31-المواصفات-العامة-لمحرك-البيانات-وسياسات-التكامل)
   - [3.2 مخططات العلاقات الكيانية (`Mermaid ERD`)](#32-مخططات-العلاقات-الكيانية)
   - [3.3 التوصيف التفصيلي لجميع الجداول الـ `27`](#33-التوصيف-التفصيلي-لجميع-الجداول)
   - [3.4 مصفوفة الروابط المفتاحية (`Foreign Keys & Logical Links`)](#34-مصفوفة-الروابط-المفتاحية)
   - [3.5 نظام التدقيق الآلي على مستوى السياق (`Audit Interceptor`)](#35-نظام-التدقيق-الآلي-على-مستوى-السياق)
   - [3.6 البيانات الأولية والتأسيسية (`Database Seeding`)](#36-البيانات-الأولية-والتأسيسية)
   - [3.7 القاموس الكامل للتعدادات (`Domain Enums`)](#37-القاموس-الكامل-للتعدادات)
4. [القسم الرابع: منظومة حماية وأمن النظام (`System Security & Defense-in-Depth`)](#القسم-الرابع-منظومة-حماية-وأمن-النظام)
   - [4.1 معمارية الدفاع المتعدد الطبقات (`8 Security Layers`)](#41-معمارية-الدفاع-المتعدد-الطبقات)
   - [4.2 التوثيق وإدارة الجلسات وتدوير الرموز (`JWT & Refresh Token Rotation`)](#42-التوثيق-وإدارة-الجلسات-وتدوير-الرموز)
   - [4.3 حماية التسجيل والتحقق من الهوية المدنية ومعالجة أخطاء الإدخال](#43-حماية-التسجيل-والتحقق-من-الهوية-المدنية-ومعالجة-أخطاء-الإدخال)
   - [4.4 التحقق من الأجهزة الموثوقة (`Device Trust & Fingerprinting`)](#44-التحقق-من-الأجهزة-الموثوقة)
   - [4.5 إدارة رموز التحقق المؤقتة (`OTP Security Lifecycle`)](#45-إدارة-رموز-التحقق-المؤقتة)
  - [4.6 سياسات كلمات المرور، قفل الحساب، والتحقق المزدوج للعمليات الحساسة](#46-سياسات-كلمات-المرور-قفل-الحساب-والتحقق-المزدوج-للعمليات-الحساسة)
   - [4.7 حوكمة الأدوار وعزل النطاق الفرعي والمؤسسي (`RBAC & Branch Isolation`)](#47-حوكمة-الأدوار-وعزل-النطاق-الفرعي-والمؤسسي)
   - [4.8 الحواجز القانونية والمدنية والتشغيلية (`Civil & Legal Guards`)](#48-الحواجز-القانونية-والمدنية-والتشغيلية)
   - [4.9 حماية طبقة الـ `API`، الملفات المرفوعة، وإخفاء تفاصيل الأخطاء](#49-حماية-طبقة-الواجهة-الملفات-المرفوعة-وإخفاء-تفاصيل-الأخطاء)
   - [4.10 تقرير الشفافية الأمنية: الفجوات والملاحظات المرصودة في الكود الحالي](#410-تقرير-الشفافية-الأمنية-الفجوات-والملاحظات-المرصودة-في-الكود-الحالي)
5. [القسم الخامس: الفهرس الكامل للخدمات والواجهات البرمجية (`Complete Services Catalog`)](#القسم-الخامس-الفهرس-الكامل-للخدمات-والواجهات-البرمجية)
   - [5.1 الخدمات الإلكترونية المصنفة في `ServiceTypes` ودورة الإنجاز الآلي](#51-الخدمات-الإلكترونية-المصنفة-ودورة-الإنجاز-الآلي)
   - [5.2 الخريطة التشغيلية لجميع وحدات النظام (`9 Functional Domains`)](#52-الخريطة-التشغيلية-لجميع-وحدات-النظام)
   - [5.3 الدليل الشامل لجميع المتحكمات الـ `23` ونقاط النهاية (`API Endpoints`)](#53-الدليل-الشامل-لجميع-المتحكمات-ونقاط-النهاية)
   - [5.4 الخدمات الداخلية والتحتية وخوارزميات الترقيم السيادية](#54-الخدمات-الداخلية-والتحتية-وخوارزميات-الترقيم-السيادية)
   - [5.5 المهام الخلفية الدورية (`Background Hosted Services`)](#55-المهام-الخلفية-الدورية)
   - [5.6 منظومة أحداث النطاق والإشعارات الفورية (`33 Domain Events / 35 Handlers`)](#56-منظومة-أحداث-النطاق-والإشعارات-الفورية)
6. [القسم السادس: التفاصيل الهندسية الخفية، القرارات التصميمية، والديون التقنية](#القسم-السادس-التفاصيل-الهندسية-الخفية-القرارات-التصميمية-والديون-التقنية)

---

## القسم الأول: السجل التاريخي وتطور المشروع

يمثل نظام «هويتي» (`Huwiyati`) منصة حكومية رقمية موحدة لإدارة الهوية المدنية، والوثائق السيادية، والسجلات الأسرية، والخدمات الإلكترونية في الجمهورية اليمنية (بحسب بيانات التهيئة، وصيغة أرقام الهواتف اليمنية `+967`، وأسماء الجهات والمديريات مثل صنعاء وعدن ومستشفى الثورة والمستشفى الجمهوري). بدأ بناء المستودع رسمياً في مطلع سبتمبر `2026` واستمر تطوره التصاعدي عبر `21` طلب دمج (`Pull Request`) حتى `23` أكتوبر `2026`.

### 1.1 الرؤية المعمارية وتكوين الحل

يتكوَّن ملف الحل الأساسي `Huwiyati.sln` من أربعة مشاريع رئيسية مبنية على إطار العمل `.NET 9` (`net9.0`)، مع عزل صارم للاتجاه الاعتمادي نحو الداخل وفق مبادئ `Clean Architecture`:

| المشروع | الدور المعماري | الحزم والاعتمادات الجوهرية |
| :--- | :--- | :--- |
| `Huwiyati.Domain` | النواة المعرفية للمشروع؛ يحوي الكيانات (`Entities`)، التعدادات (`Enums`)، الثوابت (`AppRoles`)، الكيانات الأساسية (`BaseEntity`، `AuditableEntity`، `BaseEvent`)، وأحداث النطاق (`33 Domain Events`). | خالٍ تماماً من أي حزم خارجية (`Zero External Dependencies`). |
| `Huwiyati.Application` | طبقة منطق الأعمال وحالات الاستخدام؛ تحوي أوامر التعديل (`Commands`)، استعلامات القراءة (`Queries`)، كائنات نقل البيانات (`DTOs`)، قواعد التحقق (`FluentValidation`)، معالجات الإشعارات (`35 Event Handlers`)، والواجهات المجردة (`14 Interfaces`). | `FluentValidation.DependencyInjectionExtensions 11.11.0`، `Microsoft.EntityFrameworkCore 9.0.10`، `IMemoryCache`. |
| `Huwiyati.Infrastructure` | طبقة البنية التحتية والتكامل الخارجي؛ تحوي `ApplicationDbContext`، مصنفات التشكيل الـ `18` (`Fluent API Configurations`)، نظام التدقيق، `ASP.NET Core Identity`، خدمة `JWT`، البريد `SMTP`، التخزين المحلي، الترقيم الآلي، ومهمتي الخلفية (`BackgroundService`). | `Microsoft.AspNetCore.Identity.EntityFrameworkCore 9.0.8`، `Microsoft.EntityFrameworkCore.SqlServer 9.0.10`، `MailKit 4.18.0`. |
| `Huwiyati.API` | بوابة التقديم والتفاعل الخارجي؛ تحوي `23 Controller`، خط أنابيب `Middleware`، فلاتر التحقق العالمية (`ValidationFilter`)، ومحولات الـ `JSON` المخصصة (`DateOnlyJsonConverter`). | `Microsoft.AspNetCore.Authentication.JwtBearer 9.0.8`، `Microsoft.AspNetCore.OpenApi 9.0.17`، `Microsoft.EntityFrameworkCore.Design & Tools 9.0.8`، `Swashbuckle.AspNetCore 9.0.4`. |

---

### 1.2 الخط الزمني لطلبات الدمج

يوضح الجدول التالي المسار التاريخي الدقيق لبناء كل وحدة وظيفية في النظام استناداً إلى سجل `git log`:

```mermaid
flowchart TD
    M1["01 سبتمبر 2026: التأسيس الأولي Clean Architecture ومجلد Docs"] --> M2["07 - 10 سبتمبر: PR #1 و PR #2 (الكيانات التأسيسية وInitialCreate)"]
    M2 --> M3["13 - 15 سبتمبر: PR #3 و PR #4 (المصادقة OTP والأجهزة والفروع والموظفون)"]
    M3 --> M4["17 - 21 سبتمبر: PR #5 إلى PR #9 (البطاقة الشخصية والأسرة والميلاد والوفاة)"]
    M4 --> M5["24 - 28 سبتمبر: PR #10 و PR #11 (الجوازات والسفر وبوابة الطلبات وCORS)"]
    M5 --> M6["03 - 04 أكتوبر: PR #12 و PR #13 (الإشعارات والأحداث وQR Code والملفات)"]
    M6 --> M7["10 - 15 أكتوبر: PR #14 إلى PR #16 (توافق DateOnly والتوثيق وAuditLogs)"]
    M7 --> M8["19 - 23 أكتوبر: PR #17 إلى PR #21 (تغيير البريد والهاتف والمراكز والأدوار)"]
```

| طلب الدمج / الدفعة | التاريخ | المعرّف المختصر (`Commit`) | الإضافات والتحولات الجوهرية في النظام |
| :--- | :--- | :--- | :--- |
| الدفعة التأسيسية | `2026-09-01` | `fdb6c41` | إنشاء هيكل الحل رباعي الطبقات والمجلدات الفارغة وكتابة مستندات البنية الأولية في `Docs/Structure`. |
| `PR #1` | `2026-09-07` | `43454d5` | إنشاء `Person` و`ApplicationUser` وتعدادات الهوية الأساسية (`AccountStatus`، `Gender`، `MaritalStatus`، `PersonStatus`) وإعداد `Backend_Implementation_Plan.md`. |
| `PR #2` | `2026-09-10` | `b622648` | إتمام قاعدة البيانات التأسيسية (`InitialCreate`) وتجهيز التهيئة وإضافة متحكم `TestController` الأولي (أُزيل لاحقاً). |
| `PR #3` | `2026-09-13` | `75334f2` | بناء منظومة المصادقة الكاملة: التسجيل، التحقق بالـ `OTP`، الدخول المرتبط ببصمة الجهاز `UserDevices`، وإعادة تعيين كلمة المرور، مع تفعيل `JWT` في `Program.cs`. |
| `PR #4` | `2026-09-15` | `3606f2a` | بناء قطاع المؤسسات والفروع والموظفين والمديرين (`AdminsController`، `BranchesController`، `EmployeesController`)، ونظام توليد الأرقام الوظيفية، وتفعيل `Deactivate`/`Reactivate Account`، وإضافة فصيلة الدم `BloodGroup`. |
| `PR #5` | `2026-09-17` | `2d8a995` | إطلاق وحدتي البطاقة الشخصية (`NationalIdCardController`) والبطاقة العائلية وعقود الزواج (`FamilyController`)، وتحديث `DocumentNumberGenerator` للرقم العائلي، وإضافة متعقب التدقيق الآلي للتواريخ في `ApplicationDbContext`. |
| `PR #6` | `2026-09-18` | `f4ddac9` | بناء وحدة شهادات الميلاد (`BirthCertificateController`)، واستحداث `BranchValidationExtensions` لفصل التحقق من صلاحية الفروع. |
| `PR #7` و`PR #8` | `2026-09-20` | `3bc85ce` / `8a04517` | تنقيح معالجات الميلاد والعائلة، وتحديث `DbInitializer` و`DocumentNumberGenerator` ببيانات تجريبية مترابطة. |
| `PR #9` | `2026-09-21` | `96663b3` | إطلاق وحدة شهادات الوفاة (`DeathCertificateController`) وإقفال حالة المواطن وعائلته آلياً عند الوفاة. |
| `PR #10` | `2026-09-24` | `5fabf28` | بناء وحدة الجوازات وسجلات السفر الحدودية (`PassportController`، `TravelRecordController`) عبر ترحيلي جوازات السفر وسجلات السفر. |
| الدفعة المستقلة | `2026-09-25` | `b988a49` | تفعيل سياسة `CORS` للواجهة الأمامية، وتجهيز مسار احتياطي لرمز `OTP` في بيئة التطوير، وضبط `SecretKey`. |
| `PR #11` | `2026-09-28` | `c332de7` | إطلاق منظومة الطلبات الإلكترونية (`CitizenServiceRequestsController`، `EmployeeServiceRequestsController`)، ومدقق الـ `JSON` الديناميكي (`ServicePayloadValidator`)، ومنفذ الإنجاز الآلي (`ServiceRequestFulfillmentService`)، وإصلاح `EmailService`. |
| `PR #12` | `2026-10-03` | `74fcdf5` | بناء منظومة الإشعارات الفورية المرتبطة بأحداث النطاق (`NotificationsController` و`35` معالج حدث) والمهام الخلفية لمراقبة انتهاء الوثائق وتنظيف رموز `OTP`. |
| `PR #13` | `2026-10-04` | `a67cf02` | إطلاق خدمة توليد رموز `QR` المدمجة بالوثائق الخمس، وبوابة التحقق العامة (`VerificationController`)، وخدمة رفع الملفات (`FilesController` و`FileStorageService`). |
| `PR #14` و`PR #15` | `2026-10-10` | `897b96f` / `d7bdb4f` | ضبط إعدادات الاتصال لتجربة تطبيق الجوال، وإضافة محوّلي `DateOnlyJsonConverter` لقبول صيغ التاريخ المتنوعة. |
| `PR #16` | `2026-10-15` | `19fd28c` | إضافة تعليقات التوثيق البرمجي (`XML Documentation`) لكافة ملفات المشروع وتثبيت طبقة التدقيق الكاملة (`AuditLogs` + `RefreshTokens`). |
| `PR #17` | `2026-10-19` | `f0e0038` | إضافة خدمات تغيير البريد الإلكتروني ورقم الهاتف الموثقة بالـ `OTP`، ومعالجة حالات إعادة التسجيل للحسابات غير المفعّلة بعد. |
| `PR #18` | `2026-10-20` | `8ca8996` | إصلاح استعلامات جلب الفروع. |
| `PR #19` و`PR #20` و`PR #21` | `2026-10-23` | `c8d7562` / `6a08762` / `e585dd6` | فصل بوابة استعلام مراكز الخدمة النشطة (`ServiceCentersLookupController`) وإتاحتها لكافة الأدوار، وإضافة استعلامات الأجهزة المسجلة للمواطن، وإعادة توزيع الصلاحيات بين الأدوار. |
| الحالة غير المودعة (`Working Tree`) | بعد `2026-10-23` | قيد العمل محلياً | تعديلات محلية غير مرفوعة في `PersonController.cs` و`NationalIdCardController.cs` لإضافة وسوم `OpenAPI`/`Swagger` (`[Tags]`)، بالإضافة إلى وجود ملفات مرفوعة غير متعقبة في `Huwiyati.API/wwwroot/`. |

---

### 1.3 السجل التاريخي لترحيلات قاعدة البيانات

سجّلت `Entity Framework Core` تاريخياً **`21` ملف ترحيل (`Migrations`)** توثق بدقة كيف نمت الجداول الـ `27` خطوةً بخطوة:

| # | المعرف الزمني واسم الترحيل (`Migration`) | التحول البنيوي المسجل في قاعدة البيانات |
| :--- | :--- | :--- |
| `1` | `20260909195143_InitialCreate` | إنشاء جداول `ASP.NET Core Identity` (`ApplicationUsers`، `AspNetRoles`، المطالبات والرموز)، وجدول `Persons` الأساسي. |
| `2` | `20260912141512_AddVerificationCodeTable` | إنشاء جدول `VerificationCodes` لحفظ رموز `OTP` المؤقتة. |
| `3` | `20260913070537_AddUserDevicesTable` | إنشاء جدول `UserDevices` لحفظ بصمات الأجهزة الموثوقة. |
| `4` | `20260913081121_AddCreatedAtToUserDevice` | إضافة عمود `CreatedAt` لجدول `UserDevices` لتتبع تاريخ أول اتصال من الجهاز. |
| `5` | `20260913145847_AddOrganizationsAndBranchesTables` | إنشاء جدولي `Organizations` و`OrganizationBranches`. |
| `6` | `20260914071657_AddEmployeesTable` | إنشاء جدول `Employees` لربط المستخدمين كموظفين ومديرين بالفروع. |
| `7` | `20260915060937_AddBloodGroupToPerson` | إضافة عمود `BloodGroup` لجدول `Persons` كرمز نصي لفصائل الدم. |
| `8` | `20260915071642_FixEmployeeRelationships` | إعادة هيكلة قيود العلاقات والفهارس الفريدة (`UserId` و`EmployeeNumber`) في جدول `Employees` وضبط سلوك الحذف. |
| `9` | `20260915195111_AddNationalNumberCardTable` | إنشاء جدول البطاقات الشخصية `NationalIdCards`. |
| `10` | `20260916055310_EditNationalNumberCardTable` | تعديل خصائص ومحددات جدول `NationalIdCards` ليتوافق مع مسار التجديد والأرشفة. |
| `11` | `20260916133704_addFamlayFeaturesTables` | إنشاء جداول المنظومة الأسرية الثلاثة: `MarriageContracts`، `Families`، و`FamilyMembers` (يُلاحظ الإبقاء على التهجئة التاريخية `Famlay` في اسم الترحيل). |
| `12` | `20260917071827_updateFamlayTables` | تحديث خصائص القيود والعلاقات في جداول الأسرة (مثل تحويل فهرس `FamilyNumber` إلى فهرس غير فريد ليدعم إصدارات التجديد المتتالية للأسرة نفسها). |
| `13` | `20260917133612_AddBirthCirtificateTable` | إنشاء جدول `BirthCertificates` بعلاقة `1:1` مع `ChildPersonId` وعلاقات مع الأب والأم والمستشفى (مع التهجئة التاريخية `Cirtificate`). |
| `14` | `20260921073946_AddDeathCertificateEntity` | إنشاء جدول `DeathCertificates` المرتبط بالشخص ومستشفى التبليغ وفرع الإصدار. |
| `15` | `20260921085420_AddPassportTable` | إنشاء جدول `Passports` للربط بالمواطن وفرع الجوازات. |
| `16` | `20260924084049_AddTravelRecordsTable` | إنشاء جدول `TravelRecords` المرتبط بجدول `Passports`. |
| `17` | `20260927172419_AddServiceRequestsTable` | إنشاء جداول بوابة الخدمات الثلاثة: `ServiceTypes`، `ServiceRequests`، و`RequestStatusHistories`. |
| `18` | `20260928070146_UpdateRequestStatusEnum` | تحديث تعريف حالة الطلب وتعديل تخزين `Status` في الطلبات وتاريخ الحالات. |
| `19` | `20261003182949_AddQrCodePayloadToCertificates` | إضافة عمود `QrCodePayload` إلى الجداول الوثائقية والإنشائية المعتمدة على التحقق البصري (`NationalIdCards`، `BirthCertificates`، `DeathCertificates`، `Passports`، `Families`). |
| `20` | `20261007165816_AddRefreshTokenTable` | إنشاء جدول `RefreshTokens` لدعم آلية تدوير رموز التحديث (`Refresh Token Rotation`) إلى جانب جدول `Notifications` في السياق التطوري لتلك المرحلة. |
| `21` | `20261014141454_AddAuditLogsTable` | إضافة جدول التدقيق المركزي `AuditLogs` لتوثيق كافة عمليات الإضافة والتعديل والحذف على مستوى الكيانات. |

---

### 1.4 المقارنة المرجعية: التخطيط الورقي مقابل التنفيذ الفعلي

أثناء فحص ملفات التوثيق والتخطيط داخل مجلد `Docs` (`Docs/Plans/00-project-roadmap.md`، `01-completed-phases.md`، `02-future-phases.md`، `Backend_Implementation_Plan.md`، `Docs/Structure/Deferred_Features.md`) ومقارنتها بالوضع الفعلي للشيفرة في المستودع، تم رصد الحقائق التاريخية التالية:

| البند في خطط `Docs/` | الحالة المذكورة في التخطيط القديم | الحالة الفعلية في الشيفرة المصدرية |
| :--- | :--- | :--- |
| المرحلة `8`: منظومة طلبات الخدمات (`ServiceRequests`) | موسومة كـ «قادمة» (`⏳`) في `00-project-roadmap.md` و`02-future-phases.md`. | **مكتملة كلياً** منذ `PR #11`، بما يشمل الـ `JSON Payload Validator` والإصدار التلقائي للوثائق. |
| المرحلة `9`: الإشعارات (`Notifications`) وأحداث النطاق (`Domain Events`) | موسومة كـ «قادمة» و«مؤجلة» في `Deferred_Features.md`. | **مكتملة كلياً** منذ `PR #12` مع `33` حدث نطاق و`35` معالج إشعارات. |
| المرحلة `10`: سجل التدقيق (`AuditLogs`) والمهام الخلفية و`QR Code` وتخزين الملفات | مدرجة في `Deferred_Features.md` كميزات مؤجلة لعدم الحاجة في البداية. | **مكتملة كلياً** عبر `PR #12` و`PR #13` و`AddAuditLogsTable` ومعترض `SaveChangesAsync`. |
| قطاع المرور والمركبات ورخص القيادة (`Traffic & Driving Licenses`) | مقترح في `Backend_Implementation_Plan.md`. | **مؤجل / غير منفذ برمجياً بعد**؛ رغم وجود السجل الأساسي لجهة «المرور» داخل `OrganizationSeeder` لاستيعابه مستقبلاً. |
| السجلات الطبية والمستشفيات (`Medical Records`) | مقترح في `Backend_Implementation_Plan.md`. | يقتصر التنفيذ الحالي لجهة «المستشفيات» على ربط فروع المستشفيات بعمليات إصدار شهادات الميلاد والوفاة فقط. |
| الاختبارات الآلية (`Unit & Integration Tests`) | مقترحة في الخطط الأولية (`xUnit` / `Tests`). | **غير موجودة في المستودع الحالي**؛ لا يوجد مشروع اختبارات مضاف إلى `Huwiyati.sln`. |

---

## القسم الثاني: البنية المعمارية وخط أنابيب المعالجة

### 2.1 البنية النظيفة رباعية الطبقات

يفرض المشروع اتجاهاً تبعياً واحداً نحو الداخل بحيث تبقى طبقة النطاق (`Domain`) وطبقة التطبيق (`Application`) معزولتين عن تفاصيل قواعد البيانات (`SQL Server`) وخوادم البريد (`SMTP`) ومزود التوثيق (`ASP.NET Core Identity`).

```mermaid
flowchart TB
    subgraph API["طبقة العرض والواجهة (Huwiyati.API)"]
        CTRL["23 Controllers"]
        MW["ExceptionHandlingMiddleware"]
        FIL["ValidationFilter"]
        JSON["DateOnlyJsonConverter"]
    end

    subgraph APP["طبقة التطبيق (Huwiyati.Application)"]
        CMD["Command & Query Handlers"]
        VAL["FluentValidation Validators"]
        INT["Application Interfaces (14 Interfaces)"]
        NOTIF["35 Domain Event Handlers"]
    end

    subgraph INFRA["طبقة البنية التحتية (Huwiyati.Infrastructure)"]
        DB["ApplicationDbContext + AuditInterceptor"]
        ID["ASP.NET Identity + IdentityService + TokenService"]
        SRV["Email / QR / FileStorage / NumberGenerators / Fulfillment"]
        BG["Background Jobs (ExpiryMonitor & OTP Cleanup)"]
    end

    subgraph DOM["طبقة النطاق (Huwiyati.Domain)"]
        ENT["20 Domain Entities"]
        ENUM["14 Domain Enums"]
        EVT["33 Domain Events"]
        CONST["AppRoles Constants"]
    end

    API --> APP
    API --> INFRA
    INFRA --> APP
    APP --> DOM
    INFRA --> DOM
```

### 2.2 نمط `CQRS` المبسط بدون وسيط

على عكس كثير من مشاريع `.NET` التي تعتمد على مكتبة `MediatR` لتمرير الأوامر والاستعلامات عبر الانعكاس البرمجي (`Reflection`)، تبنى مشروع «هويتي» قراراً هندسياً واعياً يظهر في `Huwiyati.Application/DependencyInjection.cs`:
- يُقسَّم منطق كل وحدة وظيفية إلى مجلدين: `Commands` لعمليات التغيير والكتابة، و`Queries` لعمليات القراءة المجردة.
- تُحقَن فئات المعالجات (`Handlers`) مباشرةً كخدمات `Scoped` في حاوية الحقن (`IServiceCollection`) داخل `AddApplicationServices` وتُستدعى مباشرة في `Controllers`.
- يُعزَّز هذا النهج بفاصل صارم في الاستعلامات يعتمد على `AsNoTracking()` مع الإسقاط المباشر `Select(...)` بدلاً من تحميل العلاقات الثقيلة عبر `Include(...)`.
- يتم إطلاق الأحداث داخل المعالجات عبر حقن `IDomainEventHandler<TEvent>` المسجلة في `AddNotificationEventHandlers()`، مما يربط كل عملية تغيير بحفظ الإشعارات المناسبة دون تعقيد البث المتشابك.

### 2.3 دورة حياة الطلب في خط المعالجة

يُظهر المخطط التالي الترتيب الدقيق للوسائط (`Middlewares`) والمرشحات (`Filters`) المسجلة في `Program.cs` عند وصول أي طلب `HTTP`:

```mermaid
sequenceDiagram
    participant C as "العميل (Web / Mobile App)"
    participant EX as "ExceptionHandlingMiddleware"
    participant ST as "CORS / StaticFiles / HTTPS"
    participant AUTH as "Authentication & Authorization"
    participant VF as "ValidationFilter (FluentValidation)"
    participant CT as "Controller Action"
    participant HD as "Application Handler"
    participant DB as "ApplicationDbContext (Audit + EF)"
    participant EV as "DomainEventHandler (Notifications)"

    C->>EX: "HTTP Request + JWT + JSON Body"
    EX->>ST: "تمرير عبر CORS AllowFrontend"
    ST->>AUTH: "فك تشفير JWT Bearer والتحقق من Role و Claims"
    AUTH-->>C: "رفض 401 أو 403 عند عدم الأهلية"
    AUTH->>VF: "Deserialize عبر DateOnlyJsonConverter"
    VF->>VF: "تشغيل IValidator تلقائياً لكل معامل"
    VF-->>C: "رفض 400 بصيغة ApiResponse عند وجود أخطاء"
    VF->>CT: "تمرير الأمر الصالح"
    CT->>HD: "استدعاء المعالج المباشر مع User Claims"
    HD->>DB: "حفظ التغييرات وتوليد سجل AuditLogs تلقائياً"
    HD->>EV: "إطلاق حدث النطاق وإيداع الإشعار في Notifications"
    HD-->>C: "إرجاع ApiResponse<T> موحّد"
    EX-->>C: "في حال الاستثناء: تحويله إلى RFC 9457 ProblemDetails"
```

### 2.4 المكونات العرضية المشتركة

1. **الغلاف الاستجابي الموحد (`ApiResponse<T>`)**:
   يوحد جميع ردود الـ `API` داخل بنية قياسية تحتوي على: `IsSuccess`، `Message`، `StatusCode`، `Data`، و`Errors` (`List<string>`). يوفر دوال مصنعية جاهزة مثل `Success(data, message, statusCode)` و`Failure(message, errors, statusCode)`.
2. **نموذج التصفح الصفحي (`PaginatedList<T>`)**:
   يُستخدم في استعلامات القوائم الكبيرة مثل طلبات الخدمة ليعيد العناصر المحدودة للصفحة مع إجمالي السجلات ورقم الصفحة وحجمها.
3. **معالج الاستثناءات الشامل (`ExceptionHandlingMiddleware`)**:
   يلتقط أي استثناء غير معالج في كامل التطبيق ويحوله إلى صيغة `application/problem+json` القياسية (`RFC 9457`)، مع تضمين `traceId`، `timestamp`، و`isSuccess = false`، مع تعيين رمز الحالة الآلي:
   - `KeyNotFoundException` يُحوّل إلى `404 Not Found`.
   - `UnauthorizedAccessException` يُحوّل إلى `401 Unauthorized`.
   - `ArgumentException` أو `InvalidOperationException` يُحوّل إلى `400 Bad Request`.
   - أي استثناء آخر يُحوّل إلى `500 Internal Server Error` مع **إخفاء تفاصيل الخطأ و`StackTrace` تماماً** في بيئة الإنتاج (`!env.IsDevelopment()`).
4. **مرشح التحقق الآلي (`ValidationFilter`)**:
   مرشح عالمي (`IAsyncActionFilter`) مسجل في `AddControllers` يفحص جميع معاملات الدوال قبل دخولها إلى `Controller`، ويبحث ديناميكياً عن `IValidator<T>` المطابق لنوع كل معامل في حاوية `DI`، وإذا فشل التحقق يُرجع `400 Bad Request` داخل `ApiResponse<object>.Failure`.
5. **محوّل التواريخ (`DateOnlyJsonConverter` و`NullableDateOnlyJsonConverter`)**:
   مُسجَّل عالمياً إلى جانب `JsonStringEnumConverter`؛ يقرأ `DateOnly` من عدة صيغ نصية واردة من واجهات الويب والموبايل، ويُخرجها بصيغة موحدة متوافقة مع `ISO 8601` وهي `yyyy-MM-dd`.
6. **مفاتيح الكيانات المتسلسلة (`UUIDv7`)**:
   ترث جميع كيانات النطاق من `BaseEntity` الذي يولد المفتاح الأساسي افتراضياً عبر `Guid.CreateVersion7()` المتوفرة في `.NET 9`؛ ما يحافظ على الترتيب الزمني داخل فهارس `SQL Server Clustered Indexes` ويقلل تشظي الصفحات (`Page Splits`) مقارنة بـ `Guid.NewGuid()` العشوائي.

---

## القسم الثالث: المرجع الكامل لقواعد البيانات والعلاقات

### 3.1 المواصفات العامة لمحرك البيانات وسياسات التكامل

تعتمد المنظومة على قاعدة بيانات `SQL Server` مُدارة بواسطة `Entity Framework Core 9` عبر `ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>`. تتكون القاعدة الفعلية وفق آخر لقطة بنية (`ApplicationDbContextModelSnapshot.cs`) من **`27` جدولاً** موزعة على ستة محاور مترابطة:
1. محور الهوية والصلاحيات (`ASP.NET Core Identity`): `7` جداول.
2. محور الأمن والجلسات (`Authentication Security`): `3` جداول.
3. محور الهيكلة الإدارية (`Organizations`): `3` جداول.
4. محور السجل المدني والوثائق السيادية (`Civil Registry & Sovereign Documents`): `6` جداول.
5. محور الأسرة والزواج (`Family & Civil Status`): `3` جداول.
6. محور الخدمات والتنبيهات والتدقيق (`Requests, Notifications & Audit`): `5` جداول.

**المبادئ الهندسية الحاكمة للعلاقات والبيانات في قاعدة البيانات:**
- **منع الحذف المتسلسل للكيانات السيادية (`DeleteBehavior.Restrict`)**: جرى ضبط جميع العلاقات المرتبطة بالسجل المدني `Persons`، والمؤسسات `Organizations`، والفروع `OrganizationBranches`، والوثائق السيادية على نمط `Restrict`؛ لضمان استحالة حذف مواطن أو فرع أو جهة إذا ارتبطت به وثيقة أو معاملة تاريخية واحدة على الأقل.
- **الحذف المتسلسل لكيانات الجلسات والروابط الفرعية (`DeleteBehavior.Cascade`)**: حُصر هذا النمط في الروابط التابعة المملوكة حصرياً للأب مثل: أجهزة المستخدم `UserDevices`، إشعارات المستخدم `Notifications`، سجل حالات الطلب `RequestStatusHistories`، أفراد البطاقة العائلية التابعين للبطاقة `FamilyMembers -> Families`، وجداول الصلاحيات القياسية في `Identity`.
- **تخزين التعدادات (`Enums`) كنصوص مقابل أرقام**: حُوِّلَت غالبية التعدادات في ملفات `IEntityTypeConfiguration` إلى سلاسل نصية (`nvarchar`) عبر `HasConversion<string>()` لتسهيل القراءة المباشرة في قواعد البيانات (ما عدا `ServiceRequest.Status` و`RequestStatusHistory.Status` اللذين يُخزَّنان كـ `int`، و`BloodGroup` الذي يُخزَّن برموزه الكيميائية مثل `O+` و`AB-`).

---

### 3.2 مخططات العلاقات الكيانية (`ERD`)

نظراً لكثافة العلاقات عبر `27` جدولاً، يقسَّم المخطط التالي إلى لوحتين متكاملتين تغطيان كافة الجداول والربط المرجعي بينها:

#### اللوحة (أ): جداول الهوية، الأمن، المؤسسات، الإشعارات، والتدقيق

```mermaid
erDiagram
    Persons ||--o| ApplicationUsers : "PersonId (1:1 Restrict)"
    ApplicationUsers ||--o{ AspNetUserRoles : "UserId (Cascade)"
    AspNetRoles ||--o{ AspNetUserRoles : "RoleId (Cascade)"
    ApplicationUsers ||--o{ AspNetUserClaims : "UserId (Cascade)"
    ApplicationUsers ||--o{ AspNetUserLogins : "UserId (Cascade)"
    ApplicationUsers ||--o{ AspNetUserTokens : "UserId (Cascade)"
    AspNetRoles ||--o{ AspNetRoleClaims : "RoleId (Cascade)"

    ApplicationUsers ||--o{ UserDevices : "UserId (Cascade)"
    ApplicationUsers ||--o{ Notifications : "UserId (Cascade)"
    ApplicationUsers ||--o| Employees : "UserId (1:1 Cascade)"

    ApplicationUsers ..o{ RefreshTokens : "UserId (Logical Only)"
    ApplicationUsers ..o{ VerificationCodes : "UserId (Logical Only)"
    ApplicationUsers ..o{ AuditLogs : "UserId string (Logical Only)"

    Organizations ||--o{ OrganizationBranches : "OrganizationId (Restrict)"
    Organizations ||--o{ ServiceTypes : "OrganizationId (Restrict)"
    OrganizationBranches ||--o{ Employees : "BranchId (Restrict)"
```

#### اللوحة (ب): جداول السجل المدني، الوثائق السيادية، الأسرة، والطلبات

```mermaid
erDiagram
    Persons ||--o{ NationalIdCards : "PersonId (Restrict)"
    OrganizationBranches ||--o{ NationalIdCards : "IssuingBranchId (Restrict)"

    Persons ||--o| BirthCertificates : "ChildPersonId (1:1 Restrict)"
    Persons ||--o{ BirthCertificates : "FatherPersonId / MotherPersonId (Restrict)"
    OrganizationBranches ||--o{ BirthCertificates : "HospitalBranchId (Restrict)"

    Persons ||--o| DeathCertificates : "PersonId (1:1 Restrict)"
    OrganizationBranches ||--o{ DeathCertificates : "HospitalBranchId / IssuingBranchId (Restrict)"

    Persons ||--o{ Passports : "PersonId (Restrict)"
    OrganizationBranches ||--o{ Passports : "IssuingBranchId (Restrict)"
    Passports ||--o{ TravelRecords : "PassportId (Restrict)"
    OrganizationBranches ||--o{ TravelRecords : "IssuingBranchId (Restrict)"

    Persons ||--o{ MarriageContracts : "HusbandPersonId / WifePersonId (Restrict)"
    Persons ||--o{ Families : "HeadOfFamilyPersonId (Restrict)"
    OrganizationBranches ||--o{ Families : "IssuingBranchId (Restrict)"
    Families ||--o{ FamilyMembers : "FamilyId (Cascade)"
    Persons ||--o{ FamilyMembers : "PersonId (Restrict)"
    MarriageContracts |o--o{ FamilyMembers : "MarriageContractId nullable (Restrict)"

    Persons ||--o{ ServiceRequests : "PersonId (Restrict)"
    ServiceTypes ||--o{ ServiceRequests : "ServiceTypeId (Restrict)"
    OrganizationBranches ||--o{ ServiceRequests : "BranchId (Restrict)"
    ServiceRequests ||--o{ RequestStatusHistories : "ServiceRequestId (Cascade)"
```

---

### 3.3 التوصيف التفصيلي لجميع الجداول

#### أولاً: جداول الهوية والصلاحيات (`ASP.NET Core Identity`)

##### 1. جدول المستخدمين: `ApplicationUsers`
- **الكيان والمكوِّن**: `ApplicationUser : IdentityUser<Guid>` — التهيئة في `ApplicationUserConfiguration.cs`.
- **الوظيفة**: تخزين حسابات الدخول الرقمية للمواطنين والموظفين والمديرين وربط كل حساب بسجله المدني في جدول `Persons` عبر علاقة `1:1`.

| العمود | نوع البيانات (`SQL`) | الإلزامية (`Null`) | القيمة الافتراضية / المحددات (`Constraints`) |
| :--- | :--- | :--- | :--- |
| `Id` | `uniqueidentifier` | `NOT NULL` | المفتاح الأساسي (`PK`). |
| `PersonId` | `uniqueidentifier` | `NOT NULL` | مفتاح أجنبي (`FK`) إلى `Persons.Id` + فهرس فريد (`IX_ApplicationUsers_PersonId`). |
| `Status` | `nvarchar(30)` | `NOT NULL` | مُخزَّن كنص من `AccountStatus` (`PendingActivation`، `Active`، `Suspended`، `Deactivated`). |
| `CreatedAt` | `datetime2` | `NOT NULL` | تاريخ إنشاء الحساب بتوقيت `UTC`. |
| `ActivatedAt` | `datetime2` | `NULL` | تاريخ التفعيل الفعلي للحساب عند التوثيق الحضوري. |
| `UserName` | `nvarchar(256)` | `NULL` | يحمل الرقم الوطني للمواطن (`NationalNumber`). |
| `NormalizedUserName` | `nvarchar(256)` | `NULL` | فهرس فريد مرشَّح `UserNameIndex` بشرط `[NormalizedUserName] IS NOT NULL`. |
| `Email` | `nvarchar(256)` | `NULL` | البريد الإلكتروني المسجل (مطلوب للتنبيهات ورموز `OTP`). |
| `NormalizedEmail` | `nvarchar(256)` | `NULL` | فهرس `EmailIndex` مع فرض التفرد في إعدادات `RequireUniqueEmail = true`. |
| `EmailConfirmed` | `bit` | `NOT NULL` | حالة تأكيد البريد الإلكتروني في `Identity`. |
| `PasswordHash` | `nvarchar(max)` | `NULL` | التجزئة التشفيرية لكلمة المرور عبر `ASP.NET Identity PasswordHasher`. |
| `SecurityStamp` | `nvarchar(max)` | `NULL` | بصمة تتغير عند تبديل كلمة المرور أو البيانات الأمنية. |
| `ConcurrencyStamp` | `nvarchar(max)` | `NULL` | بصمة التزامن التفاؤلي (`Optimistic Concurrency`). |
| `PhoneNumber` | `nvarchar(max)` | `NULL` | رقم الهاتف المسجل. |
| `PhoneNumberConfirmed` | `bit` | `NOT NULL` | حالة تأكيد رقم الهاتف. |
| `TwoFactorEnabled` | `bit` | `NOT NULL` | علم المصادقة الثنائية في `Identity`. |
| `LockoutEnd` | `datetimeoffset` | `NULL` | تاريخ انتهاء القفل المؤقت للحساب. |
| `LockoutEnabled` | `bit` | `NOT NULL` | تفعيل القفل على مستوى الحساب. |
| `AccessFailedCount` | `int` | `NOT NULL` | عداد محاولات الدخول الفاشلة. |

##### 2–7. الجداول الستة القياسية في `ASP.NET Core Identity`
- **`AspNetRoles`**: يحوي الأدوار الأربعة المحددة في `AppRoles` (`Citizen`، `Employee`، `Admin`، `SuperAdmin`). الأعمدة: `Id` (`uniqueidentifier PK`)، `Name` (`nvarchar(256) NULL`)، `NormalizedName` (`nvarchar(256) NULL`، فهرس فريد مرشَّح `RoleNameIndex`)، `ConcurrencyStamp` (`nvarchar(max) NULL`).
- **`AspNetUserRoles`**: يربط المستخدمين بأدوارهم بصلاحيات متعددة (`M:N`). المفتاح الأساسي المركب `{UserId, RoleId}`؛ وكلاهما مفاتيح أجنبية نحو `ApplicationUsers` و`AspNetRoles` بنمط حذف `Cascade`، مع فهرس على `RoleId`.
- **`AspNetUserClaims`**: يحوي `Id` (`int PK`)، `UserId` (`uniqueidentifier NOT NULL FK -> ApplicationUsers Cascade`)، `ClaimType` (`nvarchar(max) NULL`)، `ClaimValue` (`nvarchar(max) NULL`).
- **`AspNetRoleClaims`**: يحوي `Id` (`int PK`)، `RoleId` (`uniqueidentifier NOT NULL FK -> AspNetRoles Cascade`)، `ClaimType`، `ClaimValue`.
- **`AspNetUserLogins`**: للمزودات الخارجية؛ المفتاح المركب `{LoginProvider, ProviderKey}` (`nvarchar(450)`) مع `ProviderDisplayName` و`UserId` (`FK -> ApplicationUsers Cascade`).
- **`AspNetUserTokens`**: لحفظ رموز `Identity` الداخلية؛ المفتاح المركب الثلاثي `{UserId, LoginProvider, Name}` مع عمود `Value` (`nvarchar(max) NULL`)، و`UserId` مرتبط بـ `ApplicationUsers` (`Cascade`).

---

#### ثانياً: جداول أمن الجلسات والأجهزة ورموز التحقق

##### 8. جدول الأجهزة الموثوقة: `UserDevices`
- **الكيان والمكوِّن**: `UserDevice : BaseEntity` — التهيئة في `UserDeviceConfiguration.cs`.
- **الوظيفة**: ربط حساب المستخدم بالبصمة العتادية لأجهزته ومنع تسجيل الدخول المباشر من أي جهاز جديد قبل توثيقه بـ `OTP`.

| العمود | نوع البيانات (`SQL`) | الإلزامية (`Null`) | المحددات والفهارس والربط |
| :--- | :--- | :--- | :--- |
| `Id` | `uniqueidentifier` | `NOT NULL` | المفتاح الأساسي (`PK` - `UUIDv7`). |
| `UserId` | `uniqueidentifier` | `NOT NULL` | `FK -> ApplicationUsers.Id` بنمط `Cascade` + فهرس `IX_UserDevices_UserId`. |
| `DeviceName` | `nvarchar(100)` | `NOT NULL` | اسم الجهاز المرسل من تطبيق العميل (الافتراضي برمجياً عند الغياب: `"Unknown Device"`). |
| `DeviceIdentifier` | `nvarchar(256)` | `NOT NULL` | البصمة الفريدة للجهاز المستخدمة للمقارنة عند كل تسجيل دخول. |
| `OperatingSystem` | `nvarchar(50)` | `NOT NULL` | نظام تشغيل الجهاز (الافتراضي برمجياً عند الغياب: `"Unknown OS"`). |
| `IsTrusted` | `bit` | `NOT NULL` | القيمة الافتراضية `false`؛ تصبح `true` بعد اجتياز `VerifyDevice`، وتعود `false` عند `RemoveDevice` أو `DeactivateAccount`. |
| `LastLogin` | `datetime2` | `NULL` | آخر وقت تسجيل دخول موثوق من هذا الجهاز. |
| `CreatedAt` | `datetime2` | `NOT NULL` | تاريخ أول رصد للجهاز في النظام. |

##### 9. جدول رموز التحقق المؤقتة: `VerificationCodes`
- **الكيان والمكوِّن**: `VerificationCode : BaseEntity` — التهيئة في `VerificationCodeConfiguration.cs`.
- **الوظيفة**: تخزين رموز `OTP` السداسية المستخدمة في التسجيل، والتحقق من الجهاز، وإعادة تعيين كلمة المرور، وتغيير البريد والهاتف، وتعطيل/إعادة تفعيل الحساب، ونقل صلاحية `SuperAdmin`.

| العمود | نوع البيانات (`SQL`) | الإلزامية (`Null`) | المحددات والربط |
| :--- | :--- | :--- | :--- |
| `Id` | `uniqueidentifier` | `NOT NULL` | المفتاح الأساسي (`PK` - `UUIDv7`). |
| `UserId` | `uniqueidentifier` | `NOT NULL` | معرف المستخدم المستهدف (ملاحظة: **لا يوجد قيد `FK` صريح** مُعرَّف له في قاعدة البيانات نحو `ApplicationUsers`). |
| `Code` | `nvarchar(10)` | `NOT NULL` | رمز التحقق المولّد من `6` أرقام (`100000`–`999999`). |
| `ExpirationTime` | `datetime2` | `NOT NULL` | وقت الانتهاء (`+5` دقائق لجميع العمليات، و`+10` دقائق لنقل `SuperAdmin`). |
| `IsUsed` | `bit` | `NOT NULL` | علم يحدد استهلاك الرمز أو إبطاله عند توليد رمز جديد. |
| `Attempts` | `int` | `NOT NULL` | عداد المحاولات الخاطئة (مفعل برمجياً في نقل `SuperAdmin` بحد أقصى `5` محاولات). |
| `CreatedAt` | `datetime2` | `NOT NULL` | وقت إنشاء الرمز (يُستخدم لفرز أحدث رمز غير مستخدم عبر `OrderByDescending`). |

##### 10. جدول رموز التحديث: `RefreshTokens`
- **الكيان والمكوِّن**: `RefreshToken : BaseEntity` — التهيئة التلقائية في `ApplicationDbContext`.
- **الوظيفة**: تنفيذ نمط تدوير الرموز (`Refresh Token Rotation`) وإصدار أزواج جديدة بعد انتهاء صلاحية `Access Token`.

| العمود | نوع البيانات (`SQL`) | الإلزامية (`Null`) | المحددات والربط |
| :--- | :--- | :--- | :--- |
| `Id` | `uniqueidentifier` | `NOT NULL` | المفتاح الأساسي (`PK` - `UUIDv7`). |
| `UserId` | `uniqueidentifier` | `NOT NULL` | معرف صاحب الجلسة (ملاحظة: **لا يوجد قيد `FK` صريح** نحو `ApplicationUsers`). |
| `Token` | `nvarchar(max)` | `NOT NULL` | رمز تحديث عشوائي بطول `64 byte` محوَّل لـ `Base64`. |
| `JwtId` | `nvarchar(max)` | `NOT NULL` | معرف `Guid` لربط الجلسة. |
| `IsUsed` | `bit` | `NOT NULL` | يتحول إلى `true` بمجرد استخدامه لمرة واحدة في التدوير. |
| `IsRevoked` | `bit` | `NOT NULL` | علم إبطال الرمز أمنياً لمنع استخدامه. |
| `CreatedAt` | `datetime2` | `NOT NULL` | وقت إنشاء رمز التحديث. |
| `ExpiryDate` | `datetime2` | `NOT NULL` | تاريخ انتهاء صلاحية التحديث (الافتراضي `3` ساعات في `TokenService`). |

---

#### ثالثاً: جداول الجهات الحكومية والفروع والموظفين

##### 11. جدول الجهات الحكومية: `Organizations`
- **الكيان والمكوِّن**: `Organization : BaseEntity` (ملاحظة: **لا يرث من `AuditableEntity`**) — التهيئة في `OrganizationConfiguration.cs`.
- **الوظيفة**: تعريف الهيئات والمؤسسات الرسمية المشغّلة للخدمات (الأحوال المدنية، الجوازات والهجرة، المرور، المستشفيات).

| العمود | نوع البيانات (`SQL`) | الإلزامية (`Null`) | المحددات والربط |
| :--- | :--- | :--- | :--- |
| `Id` | `uniqueidentifier` | `NOT NULL` | المفتاح الأساسي (`PK`). |
| `Name` | `nvarchar(100)` | `NOT NULL` | الاسم الرسمي للجهة الحكومية. |
| `IsActive` | `bit` | `NOT NULL` | حالة تفعيل الجهة في المنظومة. |

##### 12. جدول الفروع والمراكز: `OrganizationBranches`
- **الكيان والمكوِّن**: `OrganizationBranch : AuditableEntity` — التهيئة في `OrganizationBranchConfiguration.cs`.
- **الوظيفة**: تمثيل المكاتب ومراكز الخدمة والمستشفيات والمنافذ الحدودية التابعة لكل جهة حكومية.

| العمود | نوع البيانات (`SQL`) | الإلزامية (`Null`) | المحددات والربط |
| :--- | :--- | :--- | :--- |
| `Id` | `uniqueidentifier` | `NOT NULL` | المفتاح الأساسي (`PK`). |
| `OrganizationId` | `uniqueidentifier` | `NOT NULL` | `FK -> Organizations.Id` بنمط `Restrict` + فهرس `IX_OrganizationBranches_OrganizationId`. |
| `BranchName` | `nvarchar(150)` | `NOT NULL` | اسم الفرع أو المستشفى أو المنفذ. |
| `Governorate` | `nvarchar(100)` | `NOT NULL` | المحافظة التي يقع فيها الفرع. |
| `District` | `nvarchar(100)` | `NOT NULL` | المديرية أو المنطقة. |
| `AddressDetails` | `nvarchar(250)` | `NULL` | العنوان التفصيلي للفرع. |
| `PhoneNumber` | `nvarchar(20)` | `NULL` | هاتف التواصل للفرع. |
| `IsActive` | `bit` | `NOT NULL` | يُستخدم لتطبيق الحذف الناعم (`Soft Delete`) وعزل الفروع المعطلة. |
| حقول التدقيق (`AuditableEntity`) | `CreatedAt` (`datetime2 NOT NULL`)، `CreatedBy` (`nvarchar(max) NULL`)، `LastModifiedAt` (`datetime2 NULL`)، `LastModifiedBy` (`nvarchar(max) NULL`). | — | تُعبأ تلقائياً في `SaveChangesAsync`. |

##### 13. جدول الموظفين والمديرين: `Employees`
- **الكيان والمكوِّن**: `Employee : AuditableEntity` — التهيئة في `EmployeeConfiguration.cs`.
- **الوظيفة**: ربط حساب المستخدم الوظيفي (`Employee` أو `Admin`) بفرع واحد محدد وتخصيص رقم وظيفي قياسي له.

| العمود | نوع البيانات (`SQL`) | الإلزامية (`Null`) | المحددات والفهارس والربط |
| :--- | :--- | :--- | :--- |
| `Id` | `uniqueidentifier` | `NOT NULL` | المفتاح الأساسي (`PK`). |
| `UserId` | `uniqueidentifier` | `NOT NULL` | `FK -> ApplicationUsers.Id` بنمط `Cascade` + فهرس فريد (`IsUnique()`) يمنع تعيين الموظف في فرعين معاً. |
| `BranchId` | `uniqueidentifier` | `NOT NULL` | `FK -> OrganizationBranches.Id` بنمط `Restrict` + فهرس `IX_Employees_BranchId`. |
| `EmployeeNumber` | `nvarchar(50)` | `NOT NULL` | الرقم الوظيفي المولّد آلياً (`ORG-YEAR-BRANCH-SEQ`) + فهرس فريد (`IsUnique()`). |
| `IsActive` | `bit` | `NOT NULL` | القيمة الافتراضية `true`؛ يتحكم بإمكانية تسجيل الدخول الوظيفي. |
| حقول التدقيق (`AuditableEntity`) | `CreatedAt` (`datetime2 NOT NULL`)، `CreatedBy` (`nvarchar(max) NULL`)، `LastModifiedAt` (`datetime2 NULL`)، `LastModifiedBy` (`nvarchar(max) NULL`). | — | تُعبأ تلقائياً في `SaveChangesAsync`. |

---

#### رابعاً: جداول السجل المدني والوثائق السيادية

##### 14. جدول السجل المدني للمواطنين: `Persons`
- **الكيان والمكوِّن**: `Person : AuditableEntity` — التهيئة في `PersonConfiguration.cs`.
- **الوظيفة**: المصدر المرجعي المركزي (`Master Civil Registry`) لبيانات كل مواطن (يُنشأ من الولادة أو عند إصدار أول بطاقة شخصية)، وتستند إليه كافة الوثائق والعلاقات الأسرية وحسابات الدخول.

| العمود | نوع البيانات (`SQL`) | الإلزامية (`Null`) | المحددات والفهارس والربط |
| :--- | :--- | :--- | :--- |
| `Id` | `uniqueidentifier` | `NOT NULL` | المفتاح الأساسي (`PK`). |
| `NationalNumber` | `nvarchar(20)` | `NOT NULL` | الرقم الوطني الموحد (من `11` خانة برمجياً) + فهرس فريد `IsUnique()`. |
| `FirstName` | `nvarchar(50)` | `NOT NULL` | الاسم الأول. |
| `FatherName` | `nvarchar(50)` | `NOT NULL` | اسم الأب. |
| `GrandfatherName` | `nvarchar(50)` | `NOT NULL` | اسم الجد. |
| `FamilyName` | `nvarchar(50)` | `NOT NULL` | اللقب / اسم العائلة. |
| `DateOfBirth` | `date` | `NOT NULL` | تاريخ الميلاد (`DateOnly`). |
| `PlaceOfBirth` | `nvarchar(100)` | `NOT NULL` | مكان الميلاد. |
| `Gender` | `nvarchar(20)` | `NOT NULL` | النوع (`Male`، `Female`). |
| `Nationality` | `nvarchar(50)` | `NOT NULL` | الجنسية (تُسند افتراضياً `"Yemeni"` عند غيابها). |
| `MaritalStatus` | `nvarchar(20)` | `NOT NULL` | الحالة الاجتماعية (`Single`، `Married`، `Divorced`، `Widowed`). |
| `Governorate` | `nvarchar(50)` | `NOT NULL` | محافظة الإقامة. |
| `District` | `nvarchar(50)` | `NOT NULL` | مديرية الإقامة. |
| `AddressDetails` | `nvarchar(200)` | `NOT NULL` | العنوان التفصيلي. |
| `PhotoUrl` | `nvarchar(500)` | `NULL` | المسار النسبي للصورة الشخصية في `wwwroot`. |
| `BloodGroup` | `nvarchar(10)` | `NOT NULL` | فصيلة الدم محوَّلة برمزها الطبي (`O+`، `O-`، `A+`، `A-`، `B+`، `B-`، `AB+`، `AB-`). |
| `PersonStatus` | `nvarchar(20)` | `NOT NULL` | الحالة المدنية والحياتية (`Active`، `Suspended`، `Deceased`). |
| حقول التدقيق (`AuditableEntity`) | `CreatedAt` (`datetime2 NOT NULL`)، `CreatedBy` (`nvarchar(max) NULL`)، `LastModifiedAt` (`datetime2 NULL`)، `LastModifiedBy` (`nvarchar(max) NULL`). | — | تُعبأ تلقائياً في `SaveChangesAsync`. |

##### 15. جدول البطاقات الشخصية: `NationalIdCards`
- **الكيان والمكوِّن**: `NationalIdCard : AuditableEntity` — التهيئة في `NationalIdCardConfiguration.cs`.
- **الوظيفة**: سجل البطاقات الوطنية الصادرة والمجددة للمواطن بصلاحية قياسية `10` سنوات.

| العمود | نوع البيانات (`SQL`) | الإلزامية (`Null`) | المحددات والفهارس والربط |
| :--- | :--- | :--- | :--- |
| `Id` | `uniqueidentifier` | `NOT NULL` | المفتاح الأساسي (`PK`). |
| `PersonId` | `uniqueidentifier` | `NOT NULL` | `FK -> Persons.Id` بنمط `Restrict` + فهرس (يسمح بسجلات متعددة تاريخياً عند التجديد). |
| `IssuingBranchId` | `uniqueidentifier` | `NOT NULL` | `FK -> OrganizationBranches.Id` (فرع أحوال مدنية) بنمط `Restrict` + فهرس. |
| `IssueDate` | `date` | `NOT NULL` | تاريخ الإصدار. |
| `ExpiryDate` | `date` | `NOT NULL` | تاريخ الانتهاء (`IssueDate + 10 Years`). |
| `QrCodePayload` | `nvarchar(1000)` | `NULL` | رمز تحقق `QR` عشوائي بطول `256-bit` فريد لكل بطاقة. |
| `Status` | `nvarchar(20)` | `NOT NULL` | القيمة الافتراضية `"Active"` (`Active` أو `Expired`). |
| حقول التدقيق (`AuditableEntity`) | `CreatedAt`، `CreatedBy`، `LastModifiedAt`، `LastModifiedBy` | — | مُعرفة في `AuditableEntity`. |

##### 16. جدول شهادات الميلاد: `BirthCertificates`
- **الكيان والمكوِّن**: `BirthCertificate : AuditableEntity` — التهيئة في `BirthCertificateConfiguration.cs`.
- **الوظيفة**: توثيق وقائع الولادة وربط المولود بوالديه والمستشفى ومُنح كل طفل رقماً وطنياً وشهادة ميلاد من الولادة.

| العمود | نوع البيانات (`SQL`) | الإلزامية (`Null`) | المحددات والفهارس والربط |
| :--- | :--- | :--- | :--- |
| `Id` | `uniqueidentifier` | `NOT NULL` | المفتاح الأساسي (`PK`). |
| `ChildPersonId` | `uniqueidentifier` | `NOT NULL` | `FK -> Persons.Id` (`Restrict`) + فهرس فريد `IsUnique()` (شهادة ميلاد واحدة لكل شخص). |
| `FatherPersonId` | `uniqueidentifier` | `NOT NULL` | `FK -> Persons.Id` (`Restrict`) + فهرس. |
| `MotherPersonId` | `uniqueidentifier` | `NOT NULL` | `FK -> Persons.Id` (`Restrict`) + فهرس. |
| `HospitalBranchId` | `uniqueidentifier` | `NOT NULL` | `FK -> OrganizationBranches.Id` (`Restrict`) + فهرس. |
| `CertificateNumber` | `nvarchar(50)` | `NOT NULL` | رقم الشهادة المبدوء برمز `03` + فهرس فريد `IsUnique()`. |
| `IssueDate` | `date` | `NOT NULL` | تاريخ إصدار الشهادة. |
| `QrCodePayload` | `nvarchar(1000)` | `NULL` | رمز `QR` للتحقق الفوري من صحة الشهادة. |
| حقول التدقيق (`AuditableEntity`) | `CreatedAt`، `CreatedBy`، `LastModifiedAt`، `LastModifiedBy` | — | مُعرفة في `AuditableEntity`. |

##### 17. جدول شهادات الوفاة: `DeathCertificates`
- **الكيان والمكوِّن**: `DeathCertificate : AuditableEntity` — التهيئة في `DeathCertificateConfiguration.cs`.
- **الوظيفة**: تسجيل الوفاة رسمياً وربط مستشفى الإبلاغ وفرع الأحوال المدنية المُصدِر للشهادة.

| العمود | نوع البيانات (`SQL`) | الإلزامية (`Null`) | المحددات والفهارس والربط |
| :--- | :--- | :--- | :--- |
| `Id` | `uniqueidentifier` | `NOT NULL` | المفتاح الأساسي (`PK`). |
| `PersonId` | `uniqueidentifier` | `NOT NULL` | `FK -> Persons.Id` (`Restrict`) + فهرس فريد `IsUnique()` (شهادة وفاة واحدة فقط للمواطن). |
| `HospitalBranchId` | `uniqueidentifier` | `NOT NULL` | `FK -> OrganizationBranches.Id` (`Restrict`) + فهرس. |
| `IssuingBranchId` | `uniqueidentifier` | `NOT NULL` | `FK -> OrganizationBranches.Id` (`Restrict`) + فهرس. |
| `CertificateNumber` | `nvarchar(50)` | `NOT NULL` | رقم الشهادة المبدوء برمز `04` + فهرس فريد `IsUnique()`. |
| `DeathDate` | `date` | `NOT NULL` | تاريخ الوفاة الفعلي. |
| `PlaceOfDeath` | `nvarchar(200)` | `NULL` | مكان أو مرفق الوفاة. |
| `CauseOfDeath` | `nvarchar(500)` | `NULL` | السبب الطبي أو المعلن للوفاة. |
| `IssueDate` | `date` | `NOT NULL` | تاريخ تحرير الشهادة. |
| `QrCodePayload` | `nvarchar(1000)` | `NULL` | رمز `QR` للتحقق العام. |
| حقول التدقيق (`AuditableEntity`) | `CreatedAt`، `CreatedBy`، `LastModifiedAt`، `LastModifiedBy` | — | مُعرفة في `AuditableEntity`. |

##### 18. جدول جوازات السفر: `Passports`
- **الكيان والمكوِّن**: `Passport : AuditableEntity` — التهيئة في `PassportConfiguration.cs`.
- **الوظيفة**: إدارة جوازات السفر السيادية (العادية والدبلوماسية والخاصة) بصلاحية `6` سنوات.

| العمود | نوع البيانات (`SQL`) | الإلزامية (`Null`) | المحددات والفهارس والربط |
| :--- | :--- | :--- | :--- |
| `Id` | `uniqueidentifier` | `NOT NULL` | المفتاح الأساسي (`PK`). |
| `PersonId` | `uniqueidentifier` | `NOT NULL` | `FK -> Persons.Id` (`Restrict`) + فهرس. |
| `IssuingBranchId` | `uniqueidentifier` | `NOT NULL` | `FK -> OrganizationBranches.Id` (فرع جوازات وهجرة) (`Restrict`) + فهرس. |
| `PassportNumber` | `nvarchar(20)` | `NOT NULL` | رقم الجواز المبدوء برمز `05` + فهرس فريد `IsUnique()`. |
| `PassportType` | `nvarchar(20)` | `NOT NULL` | القيمة الافتراضية `"Regular"` (`Regular`، `Diplomatic`، `Special`). |
| `IssueDate` | `date` | `NOT NULL` | تاريخ الإصدار. |
| `ExpiryDate` | `date` | `NOT NULL` | تاريخ الانتهاء (`IssueDate + 6 Years`). |
| `QrCodePayload` | `nvarchar(1000)` | `NULL` | رمز `QR` للتحقق الأمني من الجواز. |
| `Status` | `nvarchar(20)` | `NOT NULL` | القيمة الافتراضية `"Active"` (`Active`، `Expired`، `Canceled`). |
| حقول التدقيق (`AuditableEntity`) | `CreatedAt`، `CreatedBy`، `LastModifiedAt`، `LastModifiedBy` | — | مُعرفة في `AuditableEntity`. |

##### 19. جدول سجلات السفر الحدودية: `TravelRecords`
- **الكيان والمكوِّن**: `TravelRecord : AuditableEntity` — التهيئة في `TravelRecordConfiguration.cs`.
- **الوظيفة**: توثيق حركات المغادرة والدخول المسجلة على الجواز الساري في المنافذ والمطارات.

| العمود | نوع البيانات (`SQL`) | الإلزامية (`Null`) | المحددات والفهارس والربط |
| :--- | :--- | :--- | :--- |
| `Id` | `uniqueidentifier` | `NOT NULL` | المفتاح الأساسي (`PK`). |
| `PassportId` | `uniqueidentifier` | `NOT NULL` | `FK -> Passports.Id` (`Restrict`) + فهرس. |
| `IssuingBranchId` | `uniqueidentifier` | `NOT NULL` | `FK -> OrganizationBranches.Id` (فرع المنفذ/الجوازات) (`Restrict`) + فهرس. |
| `Country` | `nvarchar(50)` | `NOT NULL` | بلد الوجهة أو القدوم. |
| `EntryDate` | `date` | `NOT NULL` | تاريخ الدخول أو السفر. |
| `ExitDate` | `date` | `NULL` | تاريخ المغادرة أو العودة (اختياري). |
| حقول التدقيق (`AuditableEntity`) | `CreatedAt`، `CreatedBy`، `LastModifiedAt`، `LastModifiedBy` | — | مُعرفة في `AuditableEntity`. |

---

#### خامساً: جداول الأسرة وعقود الزواج

##### 20. جدول عقود الزواج: `MarriageContracts`
- **الكيان والمكوِّن**: `MarriageContract : AuditableEntity` — التهيئة في `MarriageContractConfiguration.cs`.
- **الوظيفة**: توثيق عقود الزواج الشرعية للزوجة الأولى أو الزوجات اللاحقات وربط صورة وثيقة العقد.

| العمود | نوع البيانات (`SQL`) | الإلزامية (`Null`) | المحددات والفهارس والربط |
| :--- | :--- | :--- | :--- |
| `Id` | `uniqueidentifier` | `NOT NULL` | المفتاح الأساسي (`PK`). |
| `ContractNumber` | `nvarchar(30)` | `NOT NULL` | رقم عقد الزواج + فهرس فريد `IsUnique()`. |
| `HusbandPersonId` | `uniqueidentifier` | `NOT NULL` | `FK -> Persons.Id` (`Restrict`) + فهرس. |
| `WifePersonId` | `uniqueidentifier` | `NOT NULL` | `FK -> Persons.Id` (`Restrict`) + فهرس. |
| `MarriageDate` | `date` | `NOT NULL` | تاريخ عقد الزواج. |
| `DocumentPhotoUrl` | `nvarchar(500)` | `NULL` | مسار صورة مستند عقد الزواج الممسوح ضوئياً. |
| `Status` | `nvarchar(20)` | `NOT NULL` | القيمة الافتراضية `"Active"` (`Active`، `Divorced`). |
| `ApprovedByUserId` | `uniqueidentifier` | `NOT NULL` | معرف الموظف المُعتمد (ملاحظة: **لا يوجد قيد `FK` في قاعدة البيانات**؛ وتُمرَّر له حالياً قيمة `Guid.Empty` عند الإنشاء في `CreateFamilyCardHandler` و`AddWifeHandler`). |
| `CreatedBy` / `LastModifiedBy` | `nvarchar(100)` | `NULL` | قيّد طولها في `MarriageContractConfiguration` بـ `100` حرف مع `CreatedAt` و`LastModifiedAt`. |

##### 21. جدول البطاقات العائلية: `Families`
- **الكيان والمكوِّن**: `Family : AuditableEntity` — التهيئة في `FamilyConfiguration.cs`.
- **الوظيفة**: سجل البطاقة العائلية لرب الأسرة بصلاحية `10` سنوات، وتتيح تعدد السجلات للرقم العائلي الواحد للاحتفاظ بالنسخ التاريخية عند التجديد.

| العمود | نوع البيانات (`SQL`) | الإلزامية (`Null`) | المحددات والفهارس والربط |
| :--- | :--- | :--- | :--- |
| `Id` | `uniqueidentifier` | `NOT NULL` | المفتاح الأساسي (`PK`). |
| `FamilyNumber` | `nvarchar(20)` | `NOT NULL` | الرقم العائلي المبدوء برمز `02` + **فهرس غير فريد** لدعم سجل التجديدات التاريخي. |
| `HeadOfFamilyPersonId` | `uniqueidentifier` | `NOT NULL` | `FK -> Persons.Id` (`Restrict`) + فهرس. |
| `IssuingBranchId` | `uniqueidentifier` | `NOT NULL` | `FK -> OrganizationBranches.Id` (`Restrict`) + فهرس. |
| `IssueDate` | `date` | `NOT NULL` | تاريخ إصدار النسخة. |
| `ExpiryDate` | `date` | `NOT NULL` | تاريخ الانتهاء (`IssueDate + 10 Years`). |
| `QrCodePayload` | `nvarchar(1000)` | `NULL` | رمز `QR` للتحقق الأمني من البطاقة العائلية. |
| `Status` | `nvarchar(20)` | `NOT NULL` | القيمة الافتراضية `"Active"` (`Active`، `Expired`). |
| `CreatedBy` / `LastModifiedBy` | `nvarchar(100)` | `NULL` | مقيد بـ `100` حرف إلى جانب `CreatedAt` و`LastModifiedAt`. |

##### 22. جدول أفراد الأسرة: `FamilyMembers`
- **الكيان والمكوِّن**: `FamilyMember : AuditableEntity` — التهيئة في `FamilyMemberConfiguration.cs`.
- **الوظيفة**: ربط رب الأسرة وزوجاته وأبنائه ببطاقة العائلة وتاريخ انضمام كل فرد وانفصاله أو وفاته.

| العمود | نوع البيانات (`SQL`) | الإلزامية (`Null`) | المحددات والفهارس والربط |
| :--- | :--- | :--- | :--- |
| `Id` | `uniqueidentifier` | `NOT NULL` | المفتاح الأساسي (`PK`). |
| `FamilyId` | `uniqueidentifier` | `NOT NULL` | `FK -> Families.Id` بنمط `Cascade` + فهرس. |
| `PersonId` | `uniqueidentifier` | `NOT NULL` | `FK -> Persons.Id` بنمط `Restrict` + فهرس. |
| `MarriageContractId` | `uniqueidentifier` | `NULL` | `FK -> MarriageContracts.Id` بنمط `Restrict` + فهرس (يُملأ للزوجات فقط ويُترك `NULL` لرب الأسرة والأبناء). |
| `RelationshipType` | `nvarchar(20)` | `NOT NULL` | صلة القرابة (`Head`، `Wife`، `Son`، `Daughter`). |
| `Status` | `nvarchar(20)` | `NOT NULL` | القيمة الافتراضية `"Active"` (`Active`، `Divorced`، `Deceased`، `Separated`). |
| `JoinedAt` | `datetime2` | `NOT NULL` | تاريخ الانضمام لملف الأسرة. |
| `LeftAt` | `datetime2` | `NULL` | تاريخ الخروج من البطاقة (عند الطلاق أو الوفاة أو الاستقلال). |
| `CreatedBy` / `LastModifiedBy` | `nvarchar(100)` | `NULL` | مقيد بـ `100` حرف مع `CreatedAt` و`LastModifiedAt`. |

---

#### سادساً: جداول الخدمات والطلبات والإشعارات والتدقيق

##### 23. جدول دليل أنواع الخدمات: `ServiceTypes`
- **الكيان والمكوِّن**: `ServiceType : AuditableEntity` — التهيئة في `ServiceTypeConfiguration.cs`.
- **الوظيفة**: الكتالوج الرسمي للخدمات الإلكترونية المتاحة عبر بوابة الطلبات، وربط كل خدمة بالجهة الحكومية المختصة بها.

| العمود | نوع البيانات (`SQL`) | الإلزامية (`Null`) | المحددات والفهارس والربط |
| :--- | :--- | :--- | :--- |
| `Id` | `uniqueidentifier` | `NOT NULL` | المفتاح الأساسي (`PK`). |
| `Name` | `nvarchar(150)` | `NOT NULL` | الاسم العربي للخدمة المعروض للمستخدم. |
| `Code` | `nvarchar(50)` | `NOT NULL` | الكود البرمجي القياسي (مثل `NATIONAL_ID_RENEWAL`) + فهرس فريد `IsUnique()`. |
| `OrganizationId` | `uniqueidentifier` | `NOT NULL` | `FK -> Organizations.Id` (`Restrict`) + فهرس. |
| `IsActive` | `bit` | `NOT NULL` | يحدد إتاحة الخدمة للتقديم. |
| حقول التدقيق (`AuditableEntity`) | `CreatedAt`، `CreatedBy`، `LastModifiedAt`، `LastModifiedBy` | — | مُعرفة في `AuditableEntity`. |

##### 24. جدول طلبات الخدمة: `ServiceRequests`
- **الكيان والمكوِّن**: `ServiceRequest : AuditableEntity` — التهيئة في `ServiceRequestConfiguration.cs`.
- **الوظيفة**: تسجيل ومتابعة دورة حياة طلبات الخدمات التي يقدمها المواطنون أو ينشئها الموظفون نيابةً عنهم.

| العمود | نوع البيانات (`SQL`) | الإلزامية (`Null`) | المحددات والفهارس والربط |
| :--- | :--- | :--- | :--- |
| `Id` | `uniqueidentifier` | `NOT NULL` | المفتاح الأساسي (`PK`). |
| `RequestNumber` | `nvarchar(50)` | `NOT NULL` | الرقم التتبعي اليومي `REQ-yyyyMMdd-0001` + فهرس فريد `IsUnique()`. |
| `PersonId` | `uniqueidentifier` | `NOT NULL` | `FK -> Persons.Id` (`Restrict`) + فهرس (المواطن مقدم الطلب أو المعني به). |
| `ServiceTypeId` | `uniqueidentifier` | `NOT NULL` | `FK -> ServiceTypes.Id` (`Restrict`) + فهرس. |
| `BranchId` | `uniqueidentifier` | `NOT NULL` | `FK -> OrganizationBranches.Id` (`Restrict`) + فهرس (الفرع المعني بمعالجة الطلب). |
| `Status` | `int` | `NOT NULL` | حالة الطلب من `RequestStatus`؛ يُخزَّن **كرقم صحيح `int`** (`1` إلى `6`) وليس كنص. |
| `RejectionReason` | `nvarchar(max)` | `NULL` | سبب الرفض الإلزامي عند التحول إلى `Rejected`. |
| `RequestDataJson` | `nvarchar(max)` | `NULL` | الحمولة المتغيرة (`JSON Payload`) المفحوصة عبر `ServicePayloadValidator`. |
| `SubmissionDate` | `datetime2` | `NOT NULL` | تاريخ تقديم الطلب. |
| `CompletedDate` | `datetime2` | `NULL` | تاريخ الإنجاز الفعلي عند التحول إلى `Issued`. |
| حقول التدقيق (`AuditableEntity`) | `CreatedAt`، `CreatedBy`، `LastModifiedAt`، `LastModifiedBy` | — | مُعرفة في `AuditableEntity`. |

##### 25. جدول سجل حالات الطلب: `RequestStatusHistories`
- **الكيان والمكوِّن**: `RequestStatusHistory : AuditableEntity` — التهيئة في `RequestStatusHistoryConfiguration.cs`.
- **الوظيفة**: أرشفة جميع التحولات الزمنية التي يمر بها كل طلب مع ملاحظات الموظف وتاريخ كل انتقال.

| العمود | نوع البيانات (`SQL`) | الإلزامية (`Null`) | المحددات والفهارس والربط |
| :--- | :--- | :--- | :--- |
| `Id` | `uniqueidentifier` | `NOT NULL` | المفتاح الأساسي (`PK`). |
| `ServiceRequestId` | `uniqueidentifier` | `NOT NULL` | `FK -> ServiceRequests.Id` بنمط `Cascade` + فهرس. |
| `Status` | `int` | `NOT NULL` | الحالة الجديدة مُخزنة كـ `int` (`RequestStatus`). |
| `Note` | `nvarchar(max)` | `NULL` | ملاحظة إدارية أو تفصيل المرحلة. |
| حقول التدقيق (`AuditableEntity`) | `CreatedAt`، `CreatedBy`، `LastModifiedAt`، `LastModifiedBy` | — | مُعرفة في `AuditableEntity`. |

##### 26. جدول الإشعارات: `Notifications`
- **الكيان والمكوِّن**: `Notification : AuditableEntity` — التهيئة في `NotificationConfiguration.cs`.
- **الوظيفة**: حفظ تنبيهات المستخدم الداخلية المولّدة عن أحداث النظام ومراقبة انتهاء صلاحية الوثائق.

| العمود | نوع البيانات (`SQL`) | الإلزامية (`Null`) | المحددات والفهارس والربط |
| :--- | :--- | :--- | :--- |
| `Id` | `uniqueidentifier` | `NOT NULL` | المفتاح الأساسي (`PK`). |
| `UserId` | `uniqueidentifier` | `NOT NULL` | `FK -> ApplicationUsers.Id` بنمط `Cascade`. |
| `Title` | `nvarchar(200)` | `NOT NULL` | عنوان الإشعار. |
| `Message` | `nvarchar(1000)` | `NOT NULL` | نص الإشعار العربي الموجّه للمستفيد. |
| `IsRead` | `bit` | `NOT NULL` | القيمة الافتراضية `false` + **فهرس مركب `{UserId, IsRead}`** لتسريع عدّ وإحضار الإشعارات غير المقروءة. |
| `ReadAt` | `datetime2` | `NULL` | وقت قراءة المستخدم للإشعار. |
| حقول التدقيق (`AuditableEntity`) | `CreatedAt`، `CreatedBy`، `LastModifiedAt`، `LastModifiedBy` | — | مُعرفة في `AuditableEntity`. |

##### 27. جدول سجل التدقيق المركزي: `AuditLogs`
- **الكيان والمكوِّن**: `AuditLog : BaseEntity` — التهيئة في `AuditLogConfiguration.cs`.
- **الوظيفة**: سجل جنائي غير قابل للتنصل يوثق تغييرات البيانات (`Added`، `Modified`، `Deleted`) تلقائياً عند كل عملية حفظ عبر اعتراض `SaveChangesAsync`.

| العمود | نوع البيانات (`SQL`) | الإلزامية (`Null`) | المحددات والفهارس |
| :--- | :--- | :--- | :--- |
| `Id` | `uniqueidentifier` | `NOT NULL` | المفتاح الأساسي (`PK`). |
| `UserId` | `nvarchar(100)` | `NULL` | معرف المنفذ القادم من `ICurrentUserService` (نصي دون قيد `FK` لقبول العمليات الخلفية والنظامية). |
| `Action` | `nvarchar(50)` | `NOT NULL` | نوع العملية (`Added`، `Modified`، `Deleted`). |
| `EntityName` | `nvarchar(150)` | `NOT NULL` | اسم الجدول / الكيان المتأثر + فهرس `IX_AuditLogs_EntityName`. |
| `EntityId` | `nvarchar(100)` | `NOT NULL` | المعرف الأساسي للسجل المتأثر + فهرس `IX_AuditLogs_EntityId`. |
| `Timestamp` | `datetime2` | `NOT NULL` | توقيت التنفيذ بتوقيت `UTC` + فهرس `IX_AuditLogs_Timestamp`. |
| `OldValues` | `nvarchar(max)` | `NULL` | تمثيل `JSON` للقيم القديمة قبل التعديل أو الحذف. |
| `NewValues` | `nvarchar(max)` | `NULL` | تمثيل `JSON` للقيم الجديدة بعد الإضافة أو التعديل. |
| `AffectedColumns` | `nvarchar(max)` | `NULL` | مصفوفة `JSON` بأسماء الأعمدة المتغيرة فقط. |

---

### 3.4 مصفوفة الروابط المفتاحية

#### 1. العلاقات المقيدة بقيود `Foreign Key` في `SQL Server`

| الجدول التابع (`Child`) | عمود الربط | الجدول الأب (`Parent`) | التعددية (`Cardinality`) | سلوك الحذف (`OnDelete`) |
| :--- | :--- | :--- | :--- | :--- |
| `ApplicationUsers` | `PersonId` | `Persons` | `1:1` (`Unique`) | `Restrict` |
| `Employees` | `UserId` | `ApplicationUsers` | `1:1` (`Unique`) | `Cascade` |
| `Employees` | `BranchId` | `OrganizationBranches` | `N:1` | `Restrict` |
| `OrganizationBranches` | `OrganizationId` | `Organizations` | `N:1` | `Restrict` |
| `ServiceTypes` | `OrganizationId` | `Organizations` | `N:1` | `Restrict` |
| `UserDevices` | `UserId` | `ApplicationUsers` | `N:1` | `Cascade` |
| `Notifications` | `UserId` | `ApplicationUsers` | `N:1` | `Cascade` |
| `NationalIdCards` | `PersonId` | `Persons` | `N:1` | `Restrict` |
| `NationalIdCards` | `IssuingBranchId` | `OrganizationBranches` | `N:1` | `Restrict` |
| `BirthCertificates` | `ChildPersonId` | `Persons` | `1:1` (`Unique`) | `Restrict` |
| `BirthCertificates` | `FatherPersonId` | `Persons` | `N:1` | `Restrict` |
| `BirthCertificates` | `MotherPersonId` | `Persons` | `N:1` | `Restrict` |
| `BirthCertificates` | `HospitalBranchId` | `OrganizationBranches` | `N:1` | `Restrict` |
| `DeathCertificates` | `PersonId` | `Persons` | `1:1` (`Unique`) | `Restrict` |
| `DeathCertificates` | `HospitalBranchId` | `OrganizationBranches` | `N:1` | `Restrict` |
| `DeathCertificates` | `IssuingBranchId` | `OrganizationBranches` | `N:1` | `Restrict` |
| `Passports` | `PersonId` | `Persons` | `N:1` | `Restrict` |
| `Passports` | `IssuingBranchId` | `OrganizationBranches` | `N:1` | `Restrict` |
| `TravelRecords` | `PassportId` | `Passports` | `N:1` | `Restrict` |
| `TravelRecords` | `IssuingBranchId` | `OrganizationBranches` | `N:1` | `Restrict` |
| `MarriageContracts` | `HusbandPersonId` | `Persons` | `N:1` | `Restrict` |
| `MarriageContracts` | `WifePersonId` | `Persons` | `N:1` | `Restrict` |
| `Families` | `HeadOfFamilyPersonId` | `Persons` | `N:1` | `Restrict` |
| `Families` | `IssuingBranchId` | `OrganizationBranches` | `N:1` | `Restrict` |
| `FamilyMembers` | `FamilyId` | `Families` | `N:1` | `Cascade` |
| `FamilyMembers` | `PersonId` | `Persons` | `N:1` | `Restrict` |
| `FamilyMembers` | `MarriageContractId` | `MarriageContracts` | `N:0..1` | `Restrict` |
| `ServiceRequests` | `PersonId` | `Persons` | `N:1` | `Restrict` |
| `ServiceRequests` | `ServiceTypeId` | `ServiceTypes` | `N:1` | `Restrict` |
| `ServiceRequests` | `BranchId` | `OrganizationBranches` | `N:1` | `Restrict` |
| `RequestStatusHistories` | `ServiceRequestId` | `ServiceRequests` | `N:1` | `Cascade` |

#### 2. الروابط المنطقية بدون قيد `FK` في قاعدة البيانات (`Unconstrained Logical Links`)
يوضح فحص `ApplicationDbContextModelSnapshot.cs` وجود أربع علاقات منطقية تُدار برمجياً داخل المعالجات دون فرض قيود `Foreign Key` على مستوى محرك `SQL Server`:
1. `RefreshTokens.UserId`: يربط برمجياً بـ `ApplicationUsers.Id`.
2. `VerificationCodes.UserId`: يربط برمجياً بـ `ApplicationUsers.Id`.
3. `MarriageContracts.ApprovedByUserId`: مخصص نظرياً لربط الموظف المعتمد للعقد، لكنه بلا قيد `FK` وتُسند له حالياً قيمة `Guid.Empty` برمجياً.
4. `AuditLogs.UserId`: يُخزن كـ `nvarchar(100)` نصي لاستيعاب معرف المنفذ أو القيمة `NULL` للعمليات النظامية الخلفية، مع بقاء سجل التدقيق محمياً من التأثر بتغيّر المستخدمين.

---

### 3.5 نظام التدقيق الآلي على مستوى السياق (`Audit Interceptor`)

يُعيد `ApplicationDbContext` تعريف دالة `SaveChangesAsync` ليؤدي وظيفتين رقابيتين حتميتين قبل إرسال أي معاملة إلى `SQL Server`:
1. **تعبئة بصمات التدقيق (`AuditableEntity`)**: لكل كيان مضاف (`Added`) يضبط تلقائياً `CreatedAt = utcNow` و`CreatedBy = currentUserId`، ولكل كيان معدّل (`Modified`) يضبط `LastModifiedAt = utcNow` و`LastModifiedBy = currentUserId` استناداً إلى `ICurrentUserService`.
2. **التقاط لقطة التغييرات (`AuditEntry` -> `AuditLogs`)**: يمسح الـ `ChangeTracker` عن جميع الكيانات الوارثة من `BaseEntity` (باستثناء `AuditLog` نفسه منعاً للالتفاف الدائري)، ويستخرج القيم القديمة والجديدة والأعمدة المتغيرة فقط بصيغة `JSON`.
> [!IMPORTANT]
> **ملحوظة تقنية دقيقة:** كيان `ApplicationUser` يرث من `IdentityUser<Guid>` ولا يرث من `BaseEntity`؛ لذا فإن التعديلات التي تجري حصرياً عبر `UserManager` على جدول `ApplicationUsers` لا تنشئ صفوفاً في `AuditLogs` عبر هذا المعترض، وإنما يوثق المعترض جميع عمليات جداول النطاق (`Persons`، `Employees`، `Documents`، `Requests`، `Devices`، إلخ).

---

### 3.6 البيانات الأولية والتأسيسية (`Database Seeding`)

يُشغَّل `DbInitializer.SeedAsync()` تلقائياً عند إقلاع التطبيق في `Program.cs` بالاستعانة بكلٍ من `OrganizationSeeder` و`ServiceTypeSeeder` لتهيئة بيئة جاهزة ومترابطة بالأعداد المؤكدة التالية:

| الكيان | الكمية المزروعة | التفاصيل المؤكدة للبيانات التأسيسية |
| :--- | :--- | :--- |
| الأدوار (`AspNetRoles`) | `4` | `Citizen`، `Employee`، `Admin`، `SuperAdmin`. |
| الجهات (`Organizations`) | `4` | «الأحوال المدنية»، «الجوازات والهجرة»، «المرور»، «المستشفيات». |
| الفروع (`OrganizationBranches`) | `5` | المقر الرئيسي للأحوال المدنية بصنعاء (`Sanaa Civil Registry HQ`)، أحوال مدنية عدن (`Aden Civil Registry`)، مستشفى الثورة (`Al-Thawra Hospital`)، المستشفى الجمهوري (`Al-Jumhuri Hospital`)، ومصلحة الهجرة والجوازات بصنعاء (`Sanaa Immigration & Passports`). |
| المواطنين (`Persons`) | `8` | عائلة كاملة ومواطنون مترابطون لاختبار جميع السيناريوهات (بما فيها حالة متوفى). |
| المستخدمين (`ApplicationUsers`) | `4` | `4` حسابات نشطة تمثل الأدوار، مع `4` أجهزة موثوقة مرتبطة في `UserDevices`. |
| الموظفين (`Employees`) | `2` | تعيينات موظفين/مديرين مرتبطة بالفروع التأسيسية. |
| الأسرة وعقود الزواج | `1` عقد + `1` بطاقة + `4` أفراد | `1 MarriageContract`، `1 Family`، `4 FamilyMembers`. |
| البطاقات الشخصية (`NationalIdCards`) | `3` | بطاقات نشطة وسابقة مرتبطة بفروع الأحوال المدنية. |
| شهادات الميلاد والوفاة | `2` ميلاد + `1` وفاة | `2 BirthCertificates`، `1 DeathCertificate`. |
| الجوازات وسجلات السفر | `3` جوازات + `3` سفريات | `3 Passports`، `3 TravelRecords`. |
| أنواع الخدمات (`ServiceTypes`) | `5` | `NATIONAL_ID_RENEWAL`، `PASSPORT_RENEWAL`، `FAMILY_CARD_RENEWAL`، `BIRTH_CERTIFICATE_REGISTRATION`، `DEATH_CERTIFICATE_REGISTRATION`. |
| طلبات الخدمة (`ServiceRequests`) | `4` | نماذج طلبات في مراحل معالجة مختلفة لاختبار الاستعلامات. |

---

### 3.7 القاموس الكامل للتعدادات (`Domain Enums`)

يضم المشروع `14` تعداداً برمجياً في `Huwiyati.Domain/Enums/` تحكم حالات النظام وتُخزَّن في قاعدة البيانات كما يلي:

| التعداد (`Enum`) | القيم والتمثيل العددي في الكود | طريقة التخزين في `SQL` |
| :--- | :--- | :--- |
| `AccountStatus` | `PendingActivation = 1`، `Active = 2`، `Suspended = 3`، `Deactivated = 4` | `nvarchar(30)` (نصي) |
| `PersonStatus` | `Active = 1`، `Suspended = 2`، `Deceased = 3` | `nvarchar(20)` (نصي) |
| `Gender` | `Male = 1`، `Female = 2` | `nvarchar(20)` (نصي) |
| `MaritalStatus` | `Single = 1`، `Married = 2`، `Divorced = 3`، `Widowed = 4` | `nvarchar(20)` (نصي) |
| `BloodGroup` | `OPositive = 1`..`ABNegative = 8` (الرموز الثمانية `O/A/B/AB +/-`) | `nvarchar(10)` (رموز: `"O+"`..`"AB-"`) |
| `NationalIdCardStatus` | `Active = 1`، `Expired = 2` | `nvarchar(20)` (نصي، افتراضي `"Active"`) |
| `PassportStatus` | `Active = 1`، `Expired = 2`، `Canceled = 3` | `nvarchar(20)` (نصي، افتراضي `"Active"`) |
| `PassportType` | `Regular = 1`، `Diplomatic = 2`، `Special = 3` | `nvarchar(20)` (نصي، افتراضي `"Regular"`) |
| `FamilyStatus` | `Active = 1`، `Expired = 2` | `nvarchar(20)` (نصي، افتراضي `"Active"`) |
| `FamilyMemberStatus` | `Active = 1`، `Divorced = 2`، `Deceased = 3`، `Separated = 4` | `nvarchar(20)` (نصي، افتراضي `"Active"`) |
| `MarriageStatus` | `Active = 1`، `Divorced = 2` | `nvarchar(20)` (نصي، افتراضي `"Active"`) |
| `RelationshipType` | `Head = 1`، `Wife = 2`، `Son = 3`، `Daughter = 4` | `nvarchar(20)` (نصي) |
| `RequestStatus` | `Pending = 1`، `UnderReview = 2`، `Approved = 3`، `Rejected = 4`، `Issued = 5`، `Cancelled = 6` | **`int`** (رقمي غير محوَّل لنص) |
| `FileCategory` | `ProfilePhoto = 1`، `DocumentScan = 2` | يحدد مسار المجلد فقط (`photos/` أو `documents/`) |

---

## القسم الرابع: منظومة حماية وأمن النظام

تُبنى الحماية في نظام «هويتي» وفق فلسفة **الدفاع المتعدد الطبقات (`Defense-in-Depth`)**؛ إذ لا يكتفي النظام بحماية نقطة الدخول عبر اسم مستخدم وكلمة مرور، بل يمرر كل عملية عبر حزمة متتابعة من الحواجز التشفيرية، والبصمة العتادية، والتحقق السكاني في السجل المدني، وعزل الصلاحيات الفرعي، والحواجز القانونية، وصولاً إلى التدقيق الجنائي الآلي.

### 4.1 معمارية الدفاع المتعدد الطبقات

```mermaid
flowchart TB
    L1["1. طبقة الشبكة والتحقق المسبق: HTTPS + CORS Whitelist + ValidationFilter"]
    L2["2. طبقة المصادقة والتوقيع: JWT HMAC-SHA256 + Refresh Token Rotation"]
    L3["3. طبقة البصمة العتادية: UserDevices Fingerprinting + Mandatory Device OTP"]
    L4["4. طبقة الحوكمة والصلاحيات: RBAC 4 Roles + Org/Branch Claims Isolation"]
    L5["5. طبقة التحقق المدني والحياتي: Civil Registry Match + Deceased & Age Guards"]
    L6["6. طبقة حماية الوثائق: 256-bit QR Verification Tokens + Service Windows"]
    L7["7. طبقة حماية المعطيات والملفات: ServicePayloadValidator + File Restrictions + RFC 9457"]
    L8["8. طبقة الرقابة والتتبع: SaveChanges AuditLogs + VerificationCodeCleanupJob"]

    L1 --> L2 --> L3 --> L4 --> L5 --> L6 --> L7 --> L8
```

---

### 4.2 التوثيق وإدارة الجلسات وتدوير الرموز (`JWT & Refresh Token Rotation`)

يتولى `TokenService` إدارة إنشاء الرموز، بينما يتولى `RefreshTokenHandler` تجديد الجلسات:
1. **التوقيع والخوارزمية (`Signing & Lifetime`)**:
   - تُوقَّع رموز `JWT` بخوارزمية `HMAC-SHA256` باستخدام `JwtSettings:SecretKey` و`Issuer = "HuwiyatiAPI"` و`Audience = "HuwiyatiAppUsers"`.
   - عمر رمز الوصول (`AccessToken`) مضبوط ليكون قصيراً لتقليص نافذة الخطر عند تسربه: **`10` دقائق** في `appsettings.json` (مع قيمة احتياطية برمجية `15` دقيقة في `TokenService`).
   - عمر رمز التحديث (`RefreshToken`) مضبوط برمجياً كقيمة احتياطية تبلغ **`3` ساعات** (`RefreshTokenExpiryHours`).
2. **مطالبات الهوية المضمنة (`Embedded JWT Claims`)**:
   يحمل الرمز حزمة بيانات سياقية تمنع التلاعب في هوية المستدعي:
   - `sub`: المعرف الفريد للمستخدم (`UserId`).
   - `name`: الرقم الوطني (`NationalNumber`).
   - `fullName`: الاسم الرباعي المستخرج من السجل المدني.
   - `accountStatus`: حالة الحساب وقت الإصدار.
   - `jti`: معرف فريد للرمز (`Guid`).
   - `ClaimTypes.Role`: الدور المختار والمُتحقق منه فعلياً في الجلسة (`matchedRole`).
   - `OrganizationId` و`BranchId` (اختياريان): يُحقنان للموظف والمدير فقط بعد التأكد من سريان ارتباطهما بالفرع والجهة الحكومية.
3. **آلية تدوير رموز التحديث (`Refresh Token Rotation`)**:
   - يُولَّد `RefreshToken` بطول `64 byte` باستخدام مولد أرقام عشوائي مشفر (`CSPRNG`)، ويُحفظ في جدول `RefreshTokens`.
   - عند طلب التجديد عبر `/api/v1/auth/refresh-token`: يتحقق `RefreshTokenHandler` من أن الرمز موجود، و`IsUsed == false`، و`IsRevoked == false`، ولم ينتهِ `ExpiryDate`.
   - يوسَم الرمز القديم فوراً كـ `IsUsed = true` (استخدام لمرة واحدة فقط)، ويُصدر زوج جديد كلياً من `AccessToken` و`RefreshToken` بعد إعادة قراءة بيانات المواطن وأدواره الحديثة من قاعدة البيانات.

---

### 4.3 حماية التسجيل والتحقق من الهوية المدنية ومعالجة أخطاء الإدخال

يطبّق `RegisterHandler` قواعد صارمة لمنع انتحال الهويات عند فتح الحسابات عبر الإنترنت:
1. **المطابقة السكانية المزدوجة (`Civil Registry Matching`)**:
   - لا يمكن إنشاء حساب لأي رقم وطني غير مسجل مسبقاً في جدول `Persons` (`404 Not Found`).
   - يجب أن يتطابق تاريخ الميلاد المرسل (`DateOfBirth`) مع المسجل رسمياً في السجل المدني (`400 Bad Request`).
   - **حظر تسجيل المتوفين**: يُرفض الطلب فوراً إذا كانت حالة الشخص `PersonStatus.Deceased`.
2. **معالجة أخطاء التسجيل المسبق غير المفعّل (`Unverified Account Rebinding`)**:
   - إذا حاول مواطن إعادة التسجيل وكان حسابه موجوداً وحالته `AccountStatus.Active` يُرفض ويُوجَّه لتسجيل الدخول.
   - أما إذا كان الحساب موجوداً ولكنه غير مفعّل بعد (`PendingActivation`؛ مثلاً بسبب خطأ مطبعي في البريد الإلكتروني أثناء التسجيل الأول)، يسمح النظام في `UpdateUnverifiedAccountAsync` بتحديث البريد ورقم الهاتف وكلمة المرور لنفس المستخدم (بعد التأكد من عدم تضارب البريد مع حساب آخر)، ويُبطل تلقائياً جميع رموز `OTP` السابقة عبر تعيين `IsUsed = true` ثم يرسل رمزاً جديداً.
3. **التحقق الحضوري ثنائي المراحل (`Physical Verification Lifecycle`)**:
   - إتمام `VerifyOTP` بنجاح يُثبت فقط ملكية البريد الإلكتروني، ويبقي الحساب في حالة `PendingActivation` ولا يمنح دخولا كاملاً للحساب إلا بعد مراجعة الموظف وتفعيله حضورياً عبر `ActivateCitizenAccountHandler` (انظر الملاحظة الأمنية في البند `4.10` حول فحص هذه الحالة في `LoginHandler`).
4. **صيغة أرقام الهواتف والرقم الوطني (`RegisterUserCommandValidator`)**:
   - الرقم الوطني يجب أن يتكون من أرقام فقط (`^\d+$`).
   - رقم الهاتف يجب أن يطابق الصيغة اليمنية المعتمدة (`^(\+?967|00967)?\s*7[\d\s-]{8,10}$`).
   - تاريخ الميلاد يجب أن يكون في الماضي (`LessThan` تاريخ اليوم بتوقيت `UTC`).

---

### 4.4 التحقق من الأجهزة الموثوقة (`Device Trust & Fingerprinting`)

يفرض `LoginHandler` فحص البصمة العتادية إلزامياً في كل محاولة دخول بغض النظر عن الدور:
1. يبحث في `UserDevices` عن تطابق `UserId` مع `DeviceIdentifier` المرسل في طلب الدخول.
2. **حالة الجهاز الموثوق (`IsTrusted == true`)**: يُحدَّث `LastLogin` وتُصدر رموز `JWT` و`RefreshToken` مباشرةً.
3. **حالة الجهاز الجديد أو غير الموثوق (`device == null` أو `IsTrusted == false`)**:
   - يُسجل الجهاز الجديد في قاعدة البيانات مع `IsTrusted = false` (ولا تُمنح أي `AccessToken`).
   - يُولَّد رمز `OTP` من `6` أرقام صالح لـ `5` دقائق ويُرسل إلى البريد الإلكتروني المسجل للمستخدم.
   - يُطلق حدث النطاق `NewDeviceLoginAttemptEvent` لتوثيق إشعار تحذيري داخل حساب المستخدم يخبره بمحاولة دخول من جهاز باسم `device.DeviceName`.
   - يُرد استجابة بنجاح الطلب ولكن مع `AccessToken = ""` وعلم `RequiresDeviceVerification = true`.
4. **التوثيق وإلغاء الثقة (`Trust Verification & Revocation`)**:
   - لا يتحول الجهاز إلى موثوق إلا عبر `VerifyDeviceHandler` بعد مطابقة الـ `OTP` غير المستخدم وغير المنتهي، وعندها يُطلق حدث `NewDeviceLoginSuccessEvent`.
   - يستطيع المواطن استعراض أجهزته المسجلة وإلغاء الثقة عن أي جهاز مسروق أو قديم عبر `RemoveDeviceHandler` (`/api/v1/profile/remove-device`)؛ إذ يتحقق المعالج من ملكية الجهاز للمستخدم من الـ `Claims` ويعيد `IsTrusted = false`.
   - عند تعطيل الحساب عبر `DeactivateAccountHandler`، يتم إبطال الثقة تلقائياً عن **كافة الأجهزة المسجلة** للمستخدم في حلقة شاملة (`IsTrusted = false`).

---

### 4.5 إدارة رموز التحقق المؤقتة (`OTP Security Lifecycle`)

تُدار جميع رموز `OTP` عبر جدول `VerificationCodes` وفق الضوابط التالية:
- **صلاحية زمنية قصيرة**: `5` دقائق فقط للعمليات الاعتيادية (التسجيل، التحقق من الجهاز، استعادة كلمة المرور، تغيير البريد، تغيير الهاتف، وتعطيل/تفعيل الحساب)، و`10` دقائق لعملية نقل صلاحية `SuperAdmin`.
- **حماية الاستخدام الواحد (`Single-Use Enforcement`)**: يوسَم الرمز المستخدم فوراً بـ `IsUsed = true` عند نجاح التحقق (`VerifyOTP`، `VerifyDevice`، `ResetPassword`، `ConfirmChangeEmail`، `ConfirmChangePhone`، `DeactivateAccount`، `ReactivateAccount`، `ConfirmTransferSuperAdmin`).
- **الفحص المسبق دون استهلاك في استعادة كلمة المرور**: يوفر النظام مسار `VerifyResetHandler` الذي يتحقق من صحة الرمز وصلاحيته دون حرق `IsUsed` في خطوة التحقق الوسيطة، ثم يحرقه فعلياً داخل `ResetPasswordHandler`.
- **منع التخمين ومحاولات القوة الغاشمة في نقل الصلاحية العليا**: يتحقق `ConfirmTransferSuperAdminHandler` من حقل `Attempts`؛ إذ يرفع العداد مع كل خطأ، وإذا بلغ **`5` محاولات خاطئة** يوسم الرمز كـ `IsUsed = true` ويُبطله نهائياً.
- **منع كشف وجود الحسابات (`Anti-User Enumeration`)**: في `ForgotPasswordHandler`، يعيد النظام رسالة نجاح عامة موحدة (`200 OK`) سواء أكان الرقم الوطني موجوداً أم لا، مع إرسال البريد فعلياً فقط عند وجود الحساب.
- **التنظيف الدوري التلقائي**: تعمل مهمة الخلفية `VerificationCodeCleanupJob` كل `24` ساعة لحذف كافة السجلات المنتهية أو المستخدمة من جدول `VerificationCodes`.

---

### 4.6 سياسات كلمات المرور، قفل الحساب، والتحقق المزدوج للعمليات الحساسة

1. **تعقيد كلمات المرور (`Password Complexity Policy`)**:
   يُفرض التعقيد على مستويين متطابقين (مستوى `ASP.NET Core Identity` في `Infrastructure/DependencyInjection.cs` ومستوى `FluentValidation` في `RegisterUserCommandValidator` و`ResetPasswordValidator`):
   - الحد الأدنى للطول: `8` أحرف.
   - يتطلب وجود رقم واحد على الأقل (`RequireDigit = true` / `[0-9]`).
   - يتطلب حرفاً صغيراً واحداً على الأقل (`RequireLowercase = true` / `[a-z]`).
   - يتطلب حرفاً كبيراً واحداً على الأقل (`RequireUppercase = true` / `[A-Z]`).
   - لا يشترط رموزاً خاصة (`RequireNonAlphanumeric = false`).
   - يفرض تفرد البريد الإلكتروني (`RequireUniqueEmail = true`).
2. **التحقق متعدد العوامل للعمليات الحساسة (`Step-Up Verification`)**:
   - **تغيير البريد الإلكتروني (`ChangeEmailHandler` / `ConfirmChangeEmailHandler`)**: يتطلب `Authorize` + التحقق من كلمة المرور الحالية + التأكد من خلو البريد الجديد + إرسال `OTP` إلى البريد **الجديد** لتأكيد ملكيته + إطلاق `UserContactUpdatedEvent`.
   - **تغيير رقم الهاتف (`ChangePhoneHandler` / `ConfirmChangePhoneHandler`)**: يتطلب `Authorize` + التحقق من كلمة المرور الحالية + إرسال `OTP` إلى البريد الإلكتروني المسجل (وليس للهاتف) + إطلاق `UserContactUpdatedEvent`.
   - **تعطيل وإعادة تفعيل الحساب (`DeactivateAccountHandler` / `ReactivateAccountHandler`)**: يتطلب الرقم الوطني وكلمة المرور **معاً** لطلب الـ `OTP` عبر `RequestAccountOtpHandler`، ثم تقديم الـ `OTP` لتنفيذ التعطيل (مع سحب الثقة من جميع الأجهزة) أو إعادة التفعيل.
   - **نقل صلاحية `SuperAdmin`**: عملية من مرحلتين؛ الأولى (`RequestTransferSuperAdminHandler`) تتحقق من دور `SuperAdmin` ومطابقة الرقم الوطني للمتصل مع الـ `Claims` والتحقق من كلمة المرور الحالية ثم إرسال `OTP` صالح لـ `10` دقائق؛ والثانية (`ConfirmTransferSuperAdminHandler`) تتحقق من الـ `OTP` (بحد أقصى `5` محاولات)، وتمنع انتقال الدور لمتوفى أو لموظف/مدير نشط في فرع، وتنفذ **تبديلاً خالياً من الفراغ (`Zero Lockout`)** بمنح الدور للخليفة أولاً قبل سحبه من `SuperAdmin` الحالي.

---

### 4.7 حوكمة الأدوار وعزل النطاق الفرعي والمؤسسي

تُوزَّع الصلاحيات عبر أربعة أدوار صارمة في `AppRoles`:

| الدور (`Role`) | النطاق والصلاحيات التشغيلية | شروط إضافية عند تسجيل الدخول (`LoginHandler`) |
| :--- | :--- | :--- |
| `Citizen` | استعراض الملف الشخصي والوثائق والبطاقة العائلية، إدارة الأجهزة المسجلة، تقديم/إلغاء طلبات الخدمة، استعراض الإشعارات وتحديث قراءتها، تغيير البريد والهاتف. | ألا يكون الحساب `Suspended` أو `Deactivated`. |
| `Employee` | معالجة طلبات الخدمة في فرعه فقط، إصدار/تجديد/تعديل الوثائق المدنية (بطاقة شخصية، ميلاد، وفاة، عائلة، جواز سفر، سجل سفر)، فحص حالة حساب المواطن وتفعيله حضورياً. | امتلاك سجل نشط في `Employees` (`IsActive == true`)، وأن يكون فرعه نشطاً (`Branch.IsActive == true`)، ومطابقة `OrganizationId` إذا مُرر في طلب الدخول. |
| `Admin` | يملك كل صلاحيات `Employee` في معالجة الوثائق والطلبات، وينفرد بإدارة الموظفين داخل **فرعه فقط** (`EmployeesController`: إضافة موظف، نقله لفرع المدير فقط، تفعيله، أو تعطيله). | نفس اشتراطات الموظف + قيد **مدير واحد نشط فقط لكل فرع** عبر `IBranchAdminValidator`؛ لا يمكن تعيين مواطن واحد في فرعين بسبب الفهرس الفريد على `Employees.UserId`. |
| `SuperAdmin` | إدارة البنية العليا للنظام فقط: إنشاء/تعديل/حذف ناعم/استعادة الفروع (`BranchesController`)، تعيين/نقل/عزل/استعادة مديري الفروع (`AdminsController`)، استعراض السجل المدني العام (`PersonController`) وكافة الحسابات (`UserManagementController/all-users`)، ونقل صلاحية `SuperAdmin`. | يُمنع تعيين حامل دور `SuperAdmin` كموظف أو مدير فرع، والعكس بالعكس عند نقل الصلاحية؛ كما لا يخضع لجلب طلبات المواطنين الفردية. |

**آليات العزل فرعياً ومؤسسياً (`Scoping Mechanics`)**:
- **عزل موظفي الفروع في الطلبات**: يمنع كل من `GetBranchServiceRequestsHandler` و`ChangeServiceRequestStatusHandler` و`CancelServiceRequestHandler` و`GetServiceRequestByIdHandler` الموظفَ من رؤية أو تعديل أو إلغاء أي طلب ليس موجهاً لفرعه (`employee.BranchId != request.BranchId` -> `403 Forbidden`).
- **عزل مديري الفروع في شؤون الموظفين**: يتحقق `AssignEmployeeHandler` و`UpdateEmployeeHandler` و`ActivateEmployeeHandler` و`DeactivateEmployeeHandler` من فرع المدير الحالي مباشرةً عبر `JWT UserId` ولا يقبلون تمرير `BranchId` تعسفي من العميل؛ فلا يستطيع المدير تفعيل أو تعطيل موظف خارج فرعه.
- **التحقق من انتماء الفرع للجهة الحكومية (`DocumentNumberGenerator` و`BranchValidationExtensions`)**:
  - إصدار/تجديد البطاقة الشخصية وشهادة الميلاد وشهادة الوفاة والبطاقة العائلية تشترط عبر `ValidateCivilRegistryBranchAsync` أن يكون الفرع نشطاً وتابعاً لجهة «الأحوال المدنية» (`Civil Registry`).
  - إصدار/تجديد الجواز وتسجيل حركة السفر يشترطان عبر `ValidateImmigrationBranchAsync` أن يكون الفرع نشطاً وتابعاً لجهة «الجوازات والهجرة» (`Immigration`/`Passport`).
  - تقديم طلبات الخدمة يشترط عبر `ValidateActiveBranchAsync` نشاط الفرع والمؤسسة معاً.
- **الحذف الناعم للفروع (`Soft Delete`)**: لا يحذف `DeleteBranchHandler` الفرع فيزيائياً أبداً، بل يحوله إلى `IsActive = false` لحفظ السلامة المرجعية لجميع الوثائق والمعاملات الصادرة منه عبر الزمن، مع إمكانية استعادته لاحقاً عبر `RestoreBranchHandler`.

---

### 4.8 الحواجز القانونية والمدنية والتشغيلية (`Civil & Legal Guards`)

يتضمن النظام طبقة قواعد قانونية مبرمجة في صلب معالجات التطبيق تمنع التزوير الإداري أو خرق القوانين المدنية:

1. **الحظر الشامل للمعاملات على المتوفين (`Deceased Citizen Protection`)**:
   بمجرد إصدار شهادة وفاة، يحول `IssueDeathCertificateHandler` حالة الشخص في `Persons` إلى `PersonStatus.Deceased`، ويحدث سجلاته النشطة في `FamilyMembers` إلى `Deceased` مع ضبط `LeftAt`، ويطلق إشعاراً لكافة أفراد أسرته الأحياء. وبعدها تُمنع برمجياً جميع العمليات التالية للمتوفى (`400 Bad Request`):
   - التسجيل الإلكتروني أو تفعيل الحساب.
   - التعيين أو التحديث أو التفعيل كموظف أو مدير فرع أو `SuperAdmin`.
   - إصدار أو تجديد أو تعديل بيانات البطاقة الشخصية.
   - إنشاء بطاقة عائلية أو إضافة زوجة متوفاة أو تجديد بطاقة رب أسرة متوفى.
   - إصدار أو تجديد جواز سفر أو تسجيل حركة سفر له.
   - تقديم طلب خدمة إلكترونية له، أو إصدار شهادة وفاة ثانية له.
2. **منع ازدواجية الوثائق السيادية النشطة (`Single-Active-Document Guards`)**:
   - لا يجوز إصدار بطاقة شخصية جديدة لمواطن يمتلك بطاقة بحالة `Active` حالياً.
   - لا يجوز إصدار جواز سفر جديد لمواطن يمتلك جوازاً بحالة `Active`.
   - لا يجوز إنشاء بطاقة عائلية جديدة لزوج يمتلك بطاقة عائلية نشطة بصفته رب أسرة (يُوجَّه لخدمة إضافة زوجة `AddWife`).
   - لا يجوز إضافة زوجة ما زالت مسجلة كزوجة `Active` في بطاقة عائلة أخرى (يجب تحويل حالتها إلى `Divorced` أولاً).
   - يمنع تكرار رقم عقد الزواج (`MarriageContracts.ContractNumber`) أو إضافة الزوج لنفسه.
   - يُمنع تعديل حالة رب الأسرة (`RelationshipType.Head`) مباشرة عبر `UpdateFamilyMemberStatusHandler`.
3. **نوافذ التجديد الزمنية القانونية (`Statutory Renewal Windows`)**:
   - **البطاقة الشخصية (`RenewNationalIdCardHandler`) والبطاقة العائلية (`RenewFamilyCardHandler`)**: يُمنع التجديد المبكر إذا تبقّى في الصلاحية أكثر من **`90` يوماً (`3` أشهر)**، وعند التجديد المسموح تُغلق النسخة القديمة بحالة `Expired` وتُنشأ نسخة جديدة بصلاحية `10` سنوات.
   - **جواز السفر (`RenewPassportHandler`)**: يُمنع التجديد المبكر إذا تبقّى في الصلاحية أكثر من **`180` يوماً (`6` أشهر)**، وعند التجديد المسموح يُغلق الجواز القديم بحالة `Expired` ويصدر جواز برقم جديد وصلاحية `6` سنوات.
4. **مزامنة الطلاق التلقائية (`Divorce Cascade Synchronization`)**:
   عند تحويل حالة عضو الأسرة (من نوع `Wife`) إلى `Divorced` في `UpdateFamilyMemberStatusHandler`، يقوم المعالج تلقائياً في معاملة واحدة بتحديث حالة عقد الزواج المرتبط (`MarriageContract.Status = MarriageStatus.Divorced`) وتحديث الحالة الاجتماعية للزوجة في السجل المدني (`Person.MaritalStatus = MaritalStatus.Divorced`) وضبط `LeftAt`.
5. **مكافحة تزوير الوثائق عبر `QR Code` (`256-bit Anti-Forgery Tokens`)**:
   تُزود البطاقات الشخصية والجوازات وشهادات الميلاد والوفاة والبطاقات العائلية برمز تحقق `QrCodePayload` مولّد من **`32 byte` (`256 bit`) عشوائي مشفر** عبر `RandomNumberGenerator` ومشفر بصيغة `URL-Safe Base64` (مما يستحيل تخمينه بالتتابع الرقمي). تستقبل نقطة النهاية العامة `GET /api/v1/verification/{payload}` (`[AllowAnonymous]`) هذا الرمز وتفحص حالة الوثيقة وتاريخ انتهائها لحظياً وتعرض اسم الحامل وصورته وحالته الفعلية للجهات الرقابية والشرطية.

---

### 4.9 حماية طبقة الـ `API`، الملفات المرفوعة، وإخفاء تفاصيل الأخطاء

1. **الفحص التلقائي للنماذج (`ValidationFilter` & `ServicePayloadValidator`)**:
   - يلتقط `ValidationFilter` كل جسم طلب ويشغل مدقق `FluentValidation` المرتبط به قبل الوصول إلى كود المتحكم.
   - في بوابة الطلبات الإلكترونية العامة، يفكك `ServicePayloadValidator` الحقل الديناميكي `RequestDataJson` ويختبره ضد المدقق المخصص لنوع الخدمة (`NATIONAL_ID_RENEWAL`، `PASSPORT_RENEWAL`، `FAMILY_CARD_RENEWAL`، `BIRTH_CERTIFICATE_REGISTRATION`، `DEATH_CERTIFICATE_REGISTRATION`) مما يمنع إدخال حمولات عشوائية غير منضبطة إلى قاعدة البيانات.
2. **إخفاء تفاصيل الأخطاء الداخلية (`Error Masking`)**:
   يضمن `ExceptionHandlingMiddleware` في بيئات غير التطوير (`!IsDevelopment()`) عدم تسريب أي رسالة استثناء داخلية (`ex.Message`) أو مسار مكدس (`StackTrace`) أو تفاصيل استعلامات `SQL` للعميل، مع توثيق `traceId` لربط الحادثة بسجلات الخادم.
3. **قيود تخزين الملفات (`FileStorageService` & `FilesController`)**:
   - يقتصر الرفع على المصادقين من الأدوار `Citizen`، `Employee`، `Admin`.
   - يُسمح فقط بامتدادات الصور الأربع: `.jpg`، `.jpeg`، `.png`، `.webp`.
   - الحد الأقصى الموحد لحجم الملف هو **`3 MB`** (`3 * 1024 * 1024 bytes`).
   - يُعاد تسمية كل ملف مرفوع تلقائياً باسم عشوائي (`Guid.NewGuid()`) داخل `wwwroot/uploads/photos/` أو `wwwroot/uploads/documents/` لمنع الكتابة فوق الملفات أو هجمات تخمين الأسماء أو اختراق المسارات (`Path Traversal`).
   - عند تحديث الصورة الشخصية للمواطن في `RenewNationalIdCardHandler` أو `RenewPassportHandler` أو `UpdatePersonDataHandler`، يُحذف الملف القديم من القرص لتفادي تراكم المخلفات.
4. **سياسة مشاركة الموارد (`CORS`) وبروتوكول النقل**:
   تحدد `Program.cs` قائمة بيضاء للمصادر المسموح لها ضمن سياسة `AllowFrontend` (`http://localhost:3000`، `http://127.0.0.1:3000`، `http://192.168.43.142:3000`) مع تفعيل `AllowAnyHeader()` و`AllowAnyMethod()`، بالإضافة إلى `UseHttpsRedirection()`.

---

### 4.10 تقرير الشفافية الأمنية: الفجوات والملاحظات المرصودة في الكود الحالي

عند كتابة توثيق هندسي رصين أو عند مناقشة المشروع، يُعد توثيق نقاط الضعف المكتشفة فعلياً في الشيفرة دليل نضج هندسي رفيع؛ وقد رُصدت الملاحظات التالية مباشرة من قراءة الكود:

| # | الملاحظة الأمنية / التقنية المرصودة | الموقع في الكود | الأثر الفعلي والتوصية التحسينية |
| :--- | :--- | :--- | :--- |
| `1` | **إعدادات القفل التلقائي (`Lockout`) مهيأة لكنها غير مفعّلة في الدخول** | `Infrastructure/DependencyInjection.cs` مقابل `IdentityService.CheckUserExistAsync` | تضبط `IdentityOptions` قفلاً لمدة `15` دقيقة بعد `5` محاولات فاشلة (`AllowedForNewUsers = true`)، لكن `CheckUserExistAsync` تستدعي `_userManager.CheckPasswordAsync` دون فحص `IsLockedOutAsync` ودون استدعاء `AccessFailedAsync` أو `SignInManager.CheckPasswordSignInAsync(..., lockoutOnFailure: true)`؛ لذا لا يزيد عداد الفشل ولا يُقفل الحساب فعلياً عند تخمين كلمة المرور. |
| `2` | **الغياب الجزئي لفحص حالة `PendingActivation` في الدخول** | `LoginHandler.cs` | يفحص `LoginHandler` حالتي `Suspended` و`Deactivated` فقط في الخطوتين `2` و`3`، ولا يتضمن شرطاً صريحاً يرفض الحسابات التي ما زالت في حالة `PendingActivation` قبل إتمام التفعيل الحضوري. |
| `3` | **استهلاك محاولات الـ `OTP` في ميزة واحدة فقط** | `ConfirmTransferSuperAdminHandler` مقابل باقي معالجات الـ `OTP` | يحسب `ConfirmTransferSuperAdminHandler` محاولات الخطأ في `VerificationCode.Attempts` ويبطل الرمز بعد `5` أخطاء؛ بينما لا تزيد معالجات `VerifyOTPHandler` و`VerifyDeviceHandler` و`VerifyResetHandler` و`ResetPasswordHandler` و`ConfirmChangeEmail/Phone` و`Deactivate/ReactivateAccount` هذا العداد. |
| `4` | **نقص `RefreshToken` ومطالبات `Org/Branch` في مسارين بديلين للدخول** | `VerifyDeviceHandler.cs` و`ReactivateAccountHandler.cs` | على عكس `LoginHandler` الذي يصدر `RefreshToken` ويحفظه في قاعدة البيانات ويدرج `OrganizationId` و`BranchId` للموظفين، فإن كلا المعالجين يولدان `AccessToken` بدون تخزين `RefreshToken` في قاعدة البيانات وبدون تمرير `OrganizationId`/`BranchId`. |
| `5` | **استخدام `new Random()` بدلاً من مولد تشفيري في رموز الـ `OTP`** | `RegisterHandler`، `LoginHandler`، `ForgotPasswordHandler`، إلخ | يستخدم `OTP` فئة `Random` القياسية (أو `Random.Shared` في طلب نقل `SuperAdmin`) بدلاً من `RandomNumberGenerator.GetInt32(100000, 1000000)`؛ والأفضل أمنياً التوحيد على المولد التشفيري. |
| `6` | **فحص الامتداد فقط عند رفع الملفات** | `FileStorageService.cs` | يتحقق الرفع من الامتداد والطول فقط (`3 MB`) دون فحص التوقيع الثنائي للملف (`Magic Bytes / File Signature`)، كما أن مجلد `wwwroot/uploads` متاح عبر `UseStaticFiles()` لأي رابط مباشر. |
| `7` | **تعيين `Guid.Empty` في `MarriageContracts.ApprovedByUserId`** | `CreateFamilyCardHandler.cs` و`AddWifeHandler.cs` | لا يُمرَّر معرف الموظف المنفذ من `ICurrentUserService` عند إنشاء عقد الزواج، بل تُكتب القيمة الصفرية `Guid.Empty`. |
| `8` | **تسامح قيود التفرد في بريد `ApplicationUsers` نظرياً مقابل الاختبار الفعلي** | `ChangeEmailHandler` مقابل `ConfirmChangeEmailHandler` | `Email` مضبوط كفريد في `IdentityOptions` ومفحوص برمجياً في المعالجين معاً لمنع التعارض في حالة السباق، إلا أن `VerificationCode` لا يربط بين عملية `ChangeEmail` والبريد الجديد المُرسل إليه الرمز (فأي رمز حديث مفتوح للمستخدم نظرياً يقبل تأكيد الإيميل الجديد الممرر في طلب التأكيد). |


---

## القسم الخامس: الفهرس الكامل للخدمات والواجهات البرمجية

يُحصي هذا القسم جميع الخدمات التي يقدمها نظام «هويتي» على كافة المستويات: الخدمات الإلكترونية المصنفة في بوابة الطلبات، الوحدات التشغيلية التسع، الواجهات البرمجية التفصيلية (`23 Controller` / `101 Endpoints`)، الخدمات الداخلية وخوارزميات الترقيم، المهام الخلفية الدورية، وأحداث النطاق المرتبطة بالإشعارات.

---

### 5.1 الخدمات الإلكترونية المصنفة في `ServiceTypes` ودورة الإنجاز الآلي

بدلاً من بناء مسار منفصل لكل طلب خدمة في قاعدة البيانات، يعتمد النظام معمارية **الطلب الموحّد بالحمولة الديناميكية (`Dynamic JSON Payload Architecture`)**؛ حيث يُسجَّل نوع الخدمة في جدول `ServiceTypes` وتُمرَّر تفاصيلها في عمود `RequestDataJson` داخل جدول `ServiceRequests`.

#### جدول الخدمات الإلكترونية الخمس المُهيَّأة في النظام (`Seeded ServiceTypes`)

| رمز الخدمة (`Code`) | الوصف الوظيفي | المدقق المخصص في `ServicePayloadValidator` | المعالج التنفيذي عند الإنجاز الآلي (`Fulfillment`) | الحقول المتوقعة داخل `RequestDataJson` |
| :--- | :--- | :--- | :--- | :--- |
| `NATIONAL_ID_RENEWAL` | تجديد البطاقة الشخصية | `RenewNationalIdCardCommandValidator` | `RenewNationalIdCardCommand` عبر `RenewNationalIdCardHandler` | `IssuingBranchId` (إلزامي)، `NationalNumber` (يُملأ تلقائياً من رقم مقدم الطلب إذا أُهمل)، واختيارياً: `MaritalStatus`، `Governorate`، `District`، `AddressDetails`، `PhotoUrl`. |
| `PASSPORT_RENEWAL` | تجديد جواز السفر | `RenewPassportCommandValidator` | `RenewPassportCommand` عبر `RenewPassportHandler` | `IssuingBranchId` (إلزامي)، `NationalNumber` (يُملأ تلقائياً من مقدم الطلب إذا أُهمل)، واختيارياً: `PhotoUrl`، `PassportType`. |
| `FAMILY_CARD_RENEWAL` | تجديد البطاقة العائلية | `RenewFamilyCardCommandValidator` | `RenewFamilyCardCommand` عبر `RenewFamilyCardHandler` | `FamilyNumber` (إلزامي)، و`IssuingBranchId` (إلزامي). |
| `BIRTH_CERTIFICATE_REGISTRATION` | إصدار وتسجيل شهادة ميلاد مولود جديد | `IssueBirthCertificateCommandValidator` | `IssueBirthCertificateCommand` عبر `IssueBirthCertificateHandler` | `FatherNationalNumber`، `MotherNationalNumber`، `FirstName`، `DateOfBirth`، `PlaceOfBirth`، `Gender`، `BloodGroup`، `Governorate`، `District`، `AddressDetails`، `HospitalBranchId`، `FamilyId`، `IssuingBranchId`، واختيارياً `IssueDate`. |
| `DEATH_CERTIFICATE_REGISTRATION` | إصدار وتسجيل شهادة وفاة | `IssueDeathCertificateCommandValidator` | `IssueDeathCertificateCommand` عبر `IssueDeathCertificateHandler` | `NationalNumber` (يُملأ تلقائياً من مقدم الطلب إذا أُهمل)، `HospitalBranchId`، `IssuingBranchId`، `DeathDate`، واختيارياً: `PlaceOfDeath`، `CauseOfDeath`. |

#### دورة حياة حالة الطلب وتنفيذ الإنجاز التلقائي (`RequestStatus Lifecycle`)

```mermaid
stateDiagram-v2
    [*] --> Pending : "1 - تقديم الطلب (مواطن أو موظف نيابة عنه)"
    Pending --> UnderReview : "2 - بدء المراجعة والتدقيق من موظف الفرع"
    Pending --> Cancelled : "6 - إلغاء الطلب قبل البت النهائي"
    UnderReview --> Approved : "3 - الموافقة وتمرير الطلب للتنفيذ"
    UnderReview --> Rejected : "4 - رفض الطلب مع تدوين الملاحظات"
    UnderReview --> Cancelled : "6 - إلغاء الطلب أثناء المراجعة"
    Approved --> Issued : "5 - استدعاء ServiceRequestFulfillmentService لإصدار الوثيقة"
    Issued --> [*]
    Rejected --> [*]
    Cancelled --> [*]
```

- **تتبع السجل (`RequestStatusHistories`)**: كل انتقال بين الحالات الـ `6` في تعداد `RequestStatus` (`Pending = 1`، `UnderReview = 2`، `Approved = 3`، `Rejected = 4`، `Issued = 5`، `Cancelled = 6`) يسجِّل صفاً تاريخياً يضم `ChangedByUserId`، الطابع الزمني `ChangedAt`، والملاحظات `Notes`.
- **توليد الوثيقة تلقائياً (`Automatic Fulfillment`)**: عند اعتماد الطلب وإصداره عبر `ChangeServiceRequestStatusHandler`، يمرر النظام الحمولة المخزنة إلى `IServiceRequestFulfillmentService` الذي يفك تسلسل الـ `JSON` ويستدعي معالج الإصدار/التجديد الفعلي؛ ليتكوّن رقم الوثيقة السيادي، ويُنشأ رمز `QR`، وتُؤرشف الوثيقة السابقة، ويُحدَّث الطلب بـ `FulfilledDocumentId`، ويُرسَل إشعار فوري للمواطن دون تدخل يدوي إضافي.

---

### 5.2 الخريطة التشغيلية لجميع وحدات النظام (`9 Functional Domains`)

ينقسم العطاء الوظيفي لنظام «هويتي» إلى `9` وحدات تشغيلية متكاملة تغطي دورة حياة المواطن من الولادة حتى الوفاة، وإدارة الجهات المصدرة للوثائق:

| # | الوحدة التشغيلية | المتحكمات التابعة لها | أبرز الخدمات والقدرات البرمجية |
| :--- | :--- | :--- | :--- |
| `1` | **المصادقة وكلمات المرور** | `AuthController`، `PasswordController` | التسجيل بمطابقة السجل المدني، تفعيل البريد بالـ `OTP`، الدخول المرتبط ببصمة الجهاز، توثيق الأجهزة الجديدة، تجديد الـ `JWT` وتدوير الـ `RefreshToken`، واستعادة كلمة المرور عبر `3` خطوات. |
| `2` | **إدارة الملف الشخصي والحسابات** | `ProfileController`، `UserManagementController` | تغيير البريد والهاتف بالتحقق المزدوج، طلب `OTP` لإجراءات الحساب، تعطيل وتفعيل الحساب، استعراض الأجهزة وإلغاء الثقة، فحص حالة المواطن وتفعيل حسابه حضورياً، وعرض جميع المستخدمين لـ `SuperAdmin`. |
| `3` | **بوابة المواطن الذاتية** | `CitizenProfileController`، `CitizenDocumentsController`، `CitizenFamilyController` | عرض الملف المدني ومؤشرات امتلاك الوثائق النشطة (`HasActiveNationalIdCard`، `HasActivePassport`، `HasActiveFamilyCard`)، عرض البطاقة الشخصية والجواز وشهادات ميلاد الأبناء وشهادات وفاة الأقارب وسجل السفر والبطاقات العائلية. |
| `4` | **السجل المدني والبطاقة الشخصية** | `PersonController`، `NationalIdCardController` | استعراض جميع المواطنين (`SuperAdmin`)، إصدار البطاقة الشخصية الأولى، تجديد البطاقة (ضمن نافذة `90` يوماً)، تحديث بيانات المواطن المدنية والصور، استعراض البطاقات النشطة والتاريخ الكامل بالرقم الوطني. |
| `5` | **شهادات الميلاد والوفاة** | `BirthCertificateController`، `DeathCertificateController` | إصدار شهادة الميلاد وإنشاء سجل المولود في `Persons` وربطه بالأسرة وتوليد رقمه الوطني فورياً، تعديل بيانات الطفل، إصدار شهادة الوفاة مع التجميد التلقائي لحساب/وثائق المتوفى وإبلاغ أسرته، وتعديل بيانات الوفاة. |
| `6` | **الجوازات وسجلات السفر** | `PassportController`، `TravelRecordController` | إصدار جواز سفر جديد (عادي/دبلوماسي/خاص بصلاحية `6` سنوات)، تجديد الجواز (ضمن نافذة `180` يوماً)، عرض التاريخ الجوازي، وتوثيق حركات المغادرة والدخول (`Departure` / `Arrival`) مع الاستعلام بالرقم الوطني أو رقم الجواز. |
| `7` | **منظومة الأسرة وعقود الزواج** | `FamilyController` | إنشاء البطاقة العائلية وعقد الزواج الأول وتعيين رب الأسرة، تجديد البطاقة العائلية، إضافة زوجة جديدة مع عقد زواج جديد، تعديل حالة عضو الأسرة (ومنها مزامنة الطلاق التلقائية)، والاطلاع على التاريخ الأسري. |
| `8` | **بوابة الطلبات ومراكز الخدمة** | `CitizenServiceRequestsController`، `EmployeeServiceRequestsController`، `ServiceCentersLookupController` | تصفح دليل الجهات والفروع النشطة، استعراض أنواع الخدمات الـ `5`، تقديم الطلب من المواطن أو الموظف نيابة عنه، إلغاء الطلب، متابعة وتغيير الحالات عبر `RequestStatus` مع الإنجاز الآلي. |
| `9` | **التحقق، الإشعارات، والملفات** | `VerificationController`، `NotificationsController`، `FilesController`، `AdminsController`، `BranchesController`، `EmployeesController` | بوابة التحقق العامة الفورية عبر `QR Code` لجميع الوثائق الخمس، عرض وتحديث قراءة الإشعارات، رفع الصور والمستندات، والحوكمة الإدارية الكاملة للفروع والمديرين والموظفين ونقل صلاحية `SuperAdmin`. |

---

### 5.3 الدليل الشامل لجميع المتحكمات الـ `23` ونقاط النهاية (`API Endpoints`)

يغطي النظام **`101` نقطة نهاية برمجية (`Endpoints`)** موزعة بدقة على **`23` متحكماً (`Controllers`)** تحت البادئة القياسية `/api/v1/`:

#### أولاً: متحكمات الهوية، الجلسات، والملف الشخصي

##### 1. `AuthController` — المسار الأساسي: `/api/v1/auth` (`[AllowAnonymous]`)
| الطريقة | المسار الكامل | اسم الإجراء (`Action`) | الصلاحية | الوصف التنفيذي |
| :--- | :--- | :--- | :--- | :--- |
| `POST` | `/api/v1/auth/register` | `Register` | عام | تسجيل حساب مواطن بعد مطابقة الرقم الوطني وتاريخ الميلاد في `Persons` وإرسال `OTP` للبريد. |
| `POST` | `/api/v1/auth/verify-otp` | `VerifyOTP` | عام | التحقق من رمز `OTP` وإثبات ملكية البريد الإلكتروني (يبقى الحساب بانتظار التفعيل الحضوري `PendingActivation`). |
| `POST` | `/api/v1/auth/login` | `Login` | عام | التحقق من الهوية والدور وبصمة الجهاز؛ إصدار `JWT` + `RefreshToken` للجهاز الموثوق أو إطلاق `OTP` للجهاز الجديد. |
| `POST` | `/api/v1/auth/verify-device` | `VerifyDevice` | عام | توثيق الجهاز الجديد عبر `OTP`، تعليمه كموثوق `IsTrusted = true`، ومنح رمز الوصول. |
| `POST` | `/api/v1/auth/refresh-token` | `RefreshToken` | عام | استبدال `RefreshToken` صالح غير مستخدم وغير ملغى بزوج جديد من الرموز (تدوير لمرة واحدة). |

##### 2. `PasswordController` — المسار الأساسي: `/api/v1/password` (`[AllowAnonymous]`)
| الطريقة | المسار الكامل | اسم الإجراء (`Action`) | الصلاحية | الوصف التنفيذي |
| :--- | :--- | :--- | :--- | :--- |
| `POST` | `/api/v1/password/forgot-password` | `ForgotPassword` | عام | إرسال `OTP` لاستعادة كلمة المرور عبر البريد دون كشف وجود الحساب من عدمه (`Anti-Enumeration`). |
| `POST` | `/api/v1/password/verify-reset-code` | `VerifyResetCode` | عام | فحص صحة رمز الاستعادة مسبقاً قبل الانتقال لشاشة كلمة المرور الجديدة (دون استهلاكه). |
| `POST` | `/api/v1/password/reset-password` | `ResetPassword` | عام | تعيين كلمة المرور الجديدة واستهلاك الرمز وإرسال إشعار أمني بنجاح التغيير. |

##### 3. `ProfileController` — المسار الأساسي: `/api/v1/profile` (صلاحيات مختلطة على مستوى الإجراء)
| الطريقة | المسار الكامل | اسم الإجراء (`Action`) | الصلاحية | الوصف التنفيذي |
| :--- | :--- | :--- | :--- | :--- |
| `POST` | `/api/v1/profile/change-email/request` | `RequestChangeEmail` | `[Authorize]` | التحقق من كلمة المرور وخلو البريد الجديد وإرسال `OTP` إلى البريد الجديد. |
| `POST` | `/api/v1/profile/change-email/confirm` | `ConfirmChangeEmail` | `[Authorize]` | التحقق من الـ `OTP` وتحديث البريد الإلكتروني وإطلاق حدث التحديث. |
| `POST` | `/api/v1/profile/change-phone/request` | `RequestChangePhone` | `[Authorize]` | التحقق من كلمة المرور وإرسال `OTP` إلى البريد الإلكتروني المسجل. |
| `POST` | `/api/v1/profile/change-phone/confirm` | `ConfirmChangePhone` | `[Authorize]` | التحقق من الـ `OTP` وتحديث رقم الهاتف وإطلاق حدث التحديث. |
| `POST` | `/api/v1/profile/request-otp` | `RequestAccountOtp` | تحقق بالبيانات داخل المعالج | طلب رمز `OTP` لإجراءات الحساب الحساسة بعد مطابقة الرقم الوطني وكلمة المرور معاً. |
| `POST` | `/api/v1/profile/deactivate-account` | `DeactivateAccount` | تحقق بالبيانات والـ `OTP` | تعطيل الحساب إلى `Deactivated` وإلغاء الثقة عن جميع الأجهزة المسجلة فوراً. |
| `POST` | `/api/v1/profile/reactivate-account` | `ReactivateAccount` | تحقق بالبيانات والـ `OTP` | إعادة تفعيل الحساب المعطّل إلى `Active` وإصدار رمز دخول جديد. |
| `GET` | `/api/v1/profile/devices` | `GetDevices` | `Citizen` | جلب قائمة الأجهزة المسجلة والموثوقة الخاصة بالمستخدم الحالي. |
| `GET` | `/api/v1/profile/devices/{id:guid}` | `GetDeviceById` | `Citizen` | استعراض تفاصيل جهاز معين بعد التحقق من ملكيته للمستخدم. |
| `POST` | `/api/v1/profile/remove-device` | `RemoveDevice` | `Citizen` | سحب الثقة عن جهاز محدد (`IsTrusted = false`) لمنع دخوله مستقبلاً دون `OTP`. |

##### 4. `UserManagementController` — المسار الأساسي: `/api/v1/users-management`
| الطريقة | المسار الكامل | اسم الإجراء (`Action`) | الصلاحية | الوصف التنفيذي |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/v1/users-management/citizen-status/{nationalNumber}` | `GetCitizenAccountStatus` | `Employee,Admin` | استعلام الموظف عن حالة تفعيل حساب المواطن بالرقم الوطني قبل التنفيذ الحضوري. |
| `POST` | `/api/v1/users-management/activate-citizen` | `ActivateCitizenAccount` | `Employee,Admin` | تفعيل حساب المواطن حضورياً من `PendingActivation` إلى `Active` مع التحقق من عدم وفاته. |
| `GET` | `/api/v1/users-management/all-users` | `GetAllUsers` | `SuperAdmin` | استعراض القائمة الكاملة لكافة حسابات المستخدمين في النظام. |

---

#### ثانياً: بوابة المواطن والاستعلام الذاتي

##### 5. `CitizenProfileController` — المسار الأساسي: `/api/v1/citizen/profile` (`[Authorize(Roles = "Citizen")]`)
| الطريقة | المسار الكامل | اسم الإجراء (`Action`) | الصلاحية | الوصف التنفيذي |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/v1/citizen/profile` | `GetProfile` | `Citizen` | جلب البيانات الديموغرافية للمواطن مع مؤشرات حالة الوثائق (`HasActiveNationalIdCard`، `HasActivePassport`، `HasActiveFamilyCard`). |

##### 6. `CitizenDocumentsController` — المسار الأساسي: `/api/v1/citizen/documents` (`[Authorize(Roles = "Citizen")]`)
| الطريقة | المسار الكامل | اسم الإجراء (`Action`) | الصلاحية | الوصف التنفيذي |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/v1/citizen/documents/national-id-card` | `GetMyNationalIdCard` | `Citizen` | جلب بيانات البطاقة الشخصية الحالية للمواطن متضمنة حمولة رمز الـ `QR`. |
| `GET` | `/api/v1/citizen/documents/passport` | `GetMyPassport` | `Citizen` | جلب بيانات جواز السفر النشط أو الأخير للمواطن. |
| `GET` | `/api/v1/citizen/documents/children-birth-certificates` | `GetMyChildrenBirthCertificates` | `Citizen` | جلب قائمة شهادات ميلاد جميع الأبناء المرتبطين بالمواطن (كأب أو أم). |
| `GET` | `/api/v1/citizen/documents/birth-certificates/{id:guid}` | `GetBirthCertificateById` | `Citizen` | استعراض تفاصيل شهادة ميلاد معينة للطفل أو لأبناء المواطن فقط (تُمنع قراءة شهادات الغير). |
| `GET` | `/api/v1/citizen/documents/death-certificates` | `GetFamilyDeathCertificates` | `Citizen` | جلب شهادات الوفاة المسجلة لأفراد عائلة المواطن. |
| `GET` | `/api/v1/citizen/documents/travel-records` | `GetMyTravelRecords` | `Citizen` | عرض السجل التاريخي الشخصي لرحلات الدخول والمغادرة عبر المنافذ. |

##### 7. `CitizenFamilyController` — المسار الأساسي: `/api/v1/citizen/family` (`[Authorize(Roles = "Citizen")]`)
| الطريقة | المسار الكامل | اسم الإجراء (`Action`) | الصلاحية | الوصف التنفيذي |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/v1/citizen/family/my-family-cards` | `GetMyFamilyCards` | `Citizen` | جلب البطاقات العائلية التي يظهر فيها المواطن كرب أسرة أو زوجة أو ابن/ابنة مع كامل الأفراد. |

##### 8. `PersonController` — المسار الأساسي: `/api/v1/person` (`[Authorize(Roles = "SuperAdmin")]`)
| الطريقة | المسار الكامل | اسم الإجراء (`Action`) | الصلاحية | الوصف التنفيذي |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/v1/person` | `GetAllCitizens` | `SuperAdmin` | استعراض السجل المدني العام لكافة المواطنين بترقيم صفحات (`PaginatedList`) وفلاتر البحث. |

---

#### ثالثاً: متحكمات إصدار الوثائق المدنية والسيادية (قطاع الأحوال المدنية والجوازات)

##### 9. `NationalIdCardController` — المسار الأساسي: `/api/v1/national-id-cards` (`[Authorize(Roles = "Employee,Admin")]`)
| الطريقة | المسار الكامل | اسم الإجراء (`Action`) | الصلاحية | الوصف التنفيذي |
| :--- | :--- | :--- | :--- | :--- |
| `POST` | `/api/v1/national-id-cards` | `IssueNationalIdCard` | `Employee,Admin` | إصدار البطاقة الشخصية الأولى، توليد الرقم الوطني الفريد (رمز `01`) وصلاحية `10` سنوات، وتوليد رمز `QR`. |
| `POST` | `/api/v1/national-id-cards/renew` | `RenewNationalIdCard` | `Employee,Admin` | تجديد البطاقة (خلال آخر `90` يوماً قبل الانتهاء)، أرشفة القديمة (`Expired`)، وتحديث الصورة/البيانات. |
| `PUT` | `/api/v1/national-id-cards/person-data` | `UpdatePersonData` | `Employee,Admin` | تحديث البيانات الشخصية والعنوان وفصيلة الدم وصورة المواطن مع حذف الصورة القديمة وإرسال إشعار. |
| `GET` | `/api/v1/national-id-cards` | `GetActiveNationalIdCards` | `Employee,Admin` | قائمة مجزأة للبطاقات الشخصية النشطة مع خيارات التصفية والبحث. |
| `GET` | `/api/v1/national-id-cards/{id}` | `GetNationalIdCardById` | `Employee,Admin` | جلب تفاصيل بطاقة شخصية محددة بالمعرف الفريد `Id`. |
| `GET` | `/api/v1/national-id-cards/history/{nationalNumber}` | `GetCardHistoryByNationalNumber` | `Employee,Admin` | عرض السجل التاريخي لكافة إصدارات وتجديدات البطاقة الشخصية للمواطن. |

##### 10. `BirthCertificateController` — المسار الأساسي: `/api/v1/birth-certificates` (`[Authorize(Roles = "Employee,Admin")]`)
| الطريقة | المسار الكامل | اسم الإجراء (`Action`) | الصلاحية | الوصف التنفيذي |
| :--- | :--- | :--- | :--- | :--- |
| `POST` | `/api/v1/birth-certificates` | `IssueBirthCertificate` | `Employee,Admin` | تسجيل واقعة ميلاد: إنشاء سجل الطفل في `Persons` برقم وطني جديد (رمز `01`)، وثيقة برقم (رمز `03`)، وربطه بفرع المستشفى والأب والأم والبطاقة العائلية. |
| `PUT` | `/api/v1/birth-certificates/child-data` | `UpdateChildData` | `Employee,Admin` | تعديل بيانات المولود المسجلة وإشعار الوالدين بالتحديث. |
| `GET` | `/api/v1/birth-certificates` | `GetAllBirthCertificates` | `Employee,Admin` | استعراض كافة شهادات الميلاد المسجلة مع التصفية والبحث. |
| `GET` | `/api/v1/birth-certificates/{id}` | `GetBirthCertificateById` | `Employee,Admin` | جلب شهادة ميلاد محددة بالمعرف. |
| `GET` | `/api/v1/birth-certificates/father/{fatherNationalNumber}` | `GetBirthCertificatesByFatherNationalNumber` | `Employee,Admin` | جلب شهادات ميلاد جميع الأبناء المسجلين برقم الأب الوطني. |

##### 11. `DeathCertificateController` — المسار الأساسي: `/api/v1/death-certificates` (`[Authorize(Roles = "Employee,Admin")]`)
| الطريقة | المسار الكامل | اسم الإجراء (`Action`) | الصلاحية | الوصف التنفيذي |
| :--- | :--- | :--- | :--- | :--- |
| `POST` | `/api/v1/death-certificates` | `IssueDeathCertificate` | `Employee,Admin` | إصدار شهادة وفاة (رمز `04`)، تحويل `Person.Status` إلى `Deceased`، تحديث عضوية العائلة إلى `Deceased`، وإشعار الأهل الأحياء. |
| `PUT` | `/api/v1/death-certificates` | `UpdateDeathCertificate` | `Employee,Admin` | تعديل تفاصيل الوفاة (التاريخ، المكان، السبب، المستشفى). |
| `GET` | `/api/v1/death-certificates` | `GetAllDeathCertificates` | `Employee,Admin` | عرض القائمة المرقمة لشهادات الوفاة. |
| `GET` | `/api/v1/death-certificates/{id}` | `GetDeathCertificateById` | `Employee,Admin` | جلب بيانات شهادة وفاة محددة. |

##### 12. `PassportController` — المسار الأساسي: `/api/v1/passports` (`[Authorize(Roles = "Employee,Admin")]`)
| الطريقة | المسار الكامل | اسم الإجراء (`Action`) | الصلاحية | الوصف التنفيذي |
| :--- | :--- | :--- | :--- | :--- |
| `POST` | `/api/v1/passports` | `IssuePassport` | `Employee,Admin` | إصدار جواز سفر جديد (رمز `05`) من فرع جوازات وهجرة نشط ولمدة `6` سنوات. |
| `POST` | `/api/v1/passports/renew` | `RenewPassport` | `Employee,Admin` | تجديد الجواز (ضمن آخر `180` يوماً قبل الانتهاء)، إغلاق الجواز القديم، وإصدار رقم جديد و`QR` جديد. |
| `GET` | `/api/v1/passports` | `GetActivePassports` | `Employee,Admin` | جلب قائمة الجوازات النشطة حالياً. |
| `GET` | `/api/v1/passports/{id:guid}` | `GetPassportById` | `Employee,Admin` | استعراض تفاصيل جواز سفر محدد. |
| `GET` | `/api/v1/passports/history/{nationalNumber}` | `GetPassportHistoryByNationalNumber` | `Employee,Admin` | عرض السجل التاريخي لكافة الجوازات الصادرة للمواطن. |

##### 13. `TravelRecordController` — المسار الأساسي: `/api/v1/travel-records` (`[Authorize(Roles = "Employee,Admin")]`)
| الطريقة | المسار الكامل | اسم الإجراء (`Action`) | الصلاحية | الوصف التنفيذي |
| :--- | :--- | :--- | :--- | :--- |
| `POST` | `/api/v1/travel-records` | `AddTravelRecord` | `Employee,Admin` | تسجيل حركة خروج أو دخول منفذية على جواز سفر نشط عبر فرع هجرة وجوازات معتمد. |
| `GET` | `/api/v1/travel-records/{id:guid}` | `GetTravelRecordById` | `Employee,Admin` | جلب سجل حركة سفر محدد بالمعرف. |
| `GET` | `/api/v1/travel-records/passport/{passportNumber}` | `GetTravelRecordsByPassportNumber` | `Employee,Admin` | استعراض حركات السفر المرتبطة برقم جواز سفر محدد. |
| `GET` | `/api/v1/travel-records/person/{nationalNumber}` | `GetPersonTravelHistoryByNationalNumber` | `Employee,Admin` | عرض السجل الشامل لأسفار المواطن عبر كل جوازاته. |

##### 14. `FamilyController` — المسار الأساسي: `/api/v1/families` (`[Authorize(Roles = "Employee,Admin")]`)
| الطريقة | المسار الكامل | اسم الإجراء (`Action`) | الصلاحية | الوصف التنفيذي |
| :--- | :--- | :--- | :--- | :--- |
| `POST` | `/api/v1/families` | `CreateFamilyCard` | `Employee,Admin` | إنشاء بطاقة عائلية جديدة برقم عائلي (رمز `02`)، توثيق عقد الزواج الأول، وتسجيل الزوج والزوجة. |
| `POST` | `/api/v1/families/renew` | `RenewFamilyCard` | `Employee,Admin` | تجديد البطاقة العائلية (خلال آخر `90` يوماً) مع نسخ كافة الأعضاء النشطين للنسخة الجديدة. |
| `POST` | `/api/v1/families/add-wife` | `AddWife` | `Employee,Admin` | إضافة زوجة جديدة لبطاقة عائلة نشطة برقم عقد زواج جديد، مع إشعار كل من الزوج والزوجة. |
| `PUT` | `/api/v1/families/members/status` | `UpdateMemberStatus` | `Employee,Admin` | تغيير حالة فرد العائلة (ومنها مزامنة الطلاق الآلية لعقد الزواج والحالة الاجتماعية لـ `Person`). |
| `GET` | `/api/v1/families` | `GetActiveFamilies` | `Employee,Admin` | جلب قائمة البطاقات العائلية النشطة. |
| `GET` | `/api/v1/families/{id}` | `GetFamilyById` | `Employee,Admin` | استعراض بطاقة عائلية محددة مع تفاصيل أفرادها. |
| `GET` | `/api/v1/families/history/{familyNumber}` | `GetFamilyHistoryByFamilyNumber` | `Employee,Admin` | عرض تاريخ الإصدارات والتجديدات المتتالية للرقم العائلي. |

---

#### رابعاً: التحقق العام، بوابة الطلبات، مراكز الخدمة، الإشعارات، والملفات

##### 15. `VerificationController` — المسار الأساسي: `/api/v1/verification` (`[AllowAnonymous]`)
| الطريقة | المسار الكامل | اسم الإجراء (`Action`) | الصلاحية | الوصف التنفيذي |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/v1/verification/{payload}` | `VerifyDocument` | عام (`AllowAnonymous`) | فحص لحظي لرموز الـ `QR` المدمجة في البطاقة الشخصية والجواز والبطاقة العائلية وشهادتي الميلاد والوفاة وإرجاع حالة الصلاحية ومعلومات الحامل المصرّح بها. |

##### 16. `CitizenServiceRequestsController` — المسار الأساسي: `/api/v1/citizen/service-requests` (`[Authorize(Roles = "Citizen")]`)
| الطريقة | المسار الكامل | اسم الإجراء (`Action`) | الصلاحية | الوصف التنفيذي |
| :--- | :--- | :--- | :--- | :--- |
| `POST` | `/api/v1/citizen/service-requests` | `CreateRequest` | `Citizen` | تقديم طلب خدمة إلكترونية جديد عبر التحقق من `ServiceType` وصحة `RequestDataJson` ونشاط الفرع. |
| `POST` | `/api/v1/citizen/service-requests/cancel` | `CancelRequest` | `Citizen` | إلغاء المواطن لطلبه الخاص ما دام في مرحلة تسمح بالإلغاء. |
| `GET` | `/api/v1/citizen/service-requests` | `GetMyRequests` | `Citizen` | عرض كافة الطلبات المقدمة من المواطن أو المرتبطة بسجله. |
| `GET` | `/api/v1/citizen/service-requests/{id:guid}` | `GetRequestById` | `Citizen` | عرض تفاصيل طلب محدد وسجل تدرج حالاته التاريخي (`RequestStatusHistories`). |
| `GET` | `/api/v1/citizen/service-requests/service-types` | `GetServiceTypes` | `Citizen` | جلب دليل الخدمات الـ `5` المتاحة للتقديم عبر البوابة. |

##### 17. `EmployeeServiceRequestsController` — المسار الأساسي: `/api/v1/employee/service-requests` (`[Authorize(Roles = "Employee,Admin")]`)
| الطريقة | المسار الكامل | اسم الإجراء (`Action`) | الصلاحية | الوصف التنفيذي |
| :--- | :--- | :--- | :--- | :--- |
| `POST` | `/api/v1/employee/service-requests` | `CreateRequestOnBehalf` | `Employee,Admin` | إنشاء طلب خدمة نيابة عن مواطن حضوري في فرع الموظف. |
| `POST` | `/api/v1/employee/service-requests/change-status` | `ChangeRequestStatus` | `Employee,Admin` | تحريك حالة الطلب ضمن فرع الموظف فقط، وتفعيل الإنجاز الآلي عند التحويل إلى `Issued`. |
| `POST` | `/api/v1/employee/service-requests/cancel` | `CancelRequestOnBehalf` | `Employee,Admin` | إلغاء طلب داخل فرع الموظف مع توثيق السبب وإشعار المواطن. |
| `GET` | `/api/v1/employee/service-requests` | `GetBranchRequests` | `Employee,Admin` | جلب قائمة طلبات الخدمة الموجهة إلى فرع الموظف فقط (`Branch Scoping`). |
| `GET` | `/api/v1/employee/service-requests/{id:guid}` | `GetRequestById` | `Employee,Admin` | استعراض تفاصيل طلب ضمن فرع الموظف وسجل حالاته. |
| `GET` | `/api/v1/employee/service-requests/service-types` | `GetServiceTypes` | `Employee,Admin` | جلب قائمة أنواع الخدمات المتاحة. |

##### 18. `ServiceCentersLookupController` — المسار الأساسي: `/api/v1/service-centers-lookup` (`[Authorize(Roles = "Citizen,Employee,Admin,SuperAdmin")]`)
| الطريقة | المسار الكامل | اسم الإجراء (`Action`) | الصلاحية | الوصف التنفيذي |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/v1/service-centers-lookup/organizations` | `GetActiveOrganizations` | كافة الأدوار الأربعة | استعراض قائمة الجهات الحكومية النشطة لاختيار وجهة المعاملة. |
| `GET` | `/api/v1/service-centers-lookup` | `GetActiveBranches` | كافة الأدوار الأربعة | جلب قائمة الفروع النشطة مع إمكانية التصفية حسب الجهة أو المحافظة. |
| `GET` | `/api/v1/service-centers-lookup/{id:guid}` | `GetActiveBranchById` | كافة الأدوار الأربعة | جلب بيانات وموقع وهاتف فرع نشط محدد. |

##### 19. `NotificationsController` — المسار الأساسي: `/api/v1/notifications` (`[Authorize(Roles = "Citizen")]`)
| الطريقة | المسار الكامل | اسم الإجراء (`Action`) | الصلاحية | الوصف التنفيذي |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/v1/notifications` | `GetMyNotifications` | `Citizen` | جلب إشعارات المستخدم الحالي مع تصفية حالة القراءة وترقيم الصفحات. |
| `PATCH` | `/api/v1/notifications` | `MarkAsRead` | `Citizen` | تحديد إشعار محدد أو كافة الإشعارات غير المقروءة كمقروءة (`IsRead = true`). |

##### 20. `FilesController` — المسار الأساسي: `/api/v1/files` (`[Authorize(Roles = "Citizen,Employee,Admin")]`)
| الطريقة | المسار الكامل | اسم الإجراء (`Action`) | الصلاحية | الوصف التنفيذي |
| :--- | :--- | :--- | :--- | :--- |
| `POST` | `/api/v1/files/upload-photo` | `UploadPhoto` | `Citizen,Employee,Admin` | رفع صورة شخصية بصيغة `.jpg`/`.jpeg`/`.png`/`.webp` وبحد `3 MB` إلى `wwwroot/uploads/photos/` وإرجاع رابطها. |
| `POST` | `/api/v1/files/upload-document` | `UploadDocument` | `Citizen,Employee,Admin` | رفع صورة ممسوحة لمستند داعم إلى `wwwroot/uploads/documents/` بنفس القيود وإرجاع الرابط. |

---

#### خامساً: متحكمات الحوكمة الإدارية (المدير الأعلى، الفروع، والموظفون)

##### 21. `AdminsController` — المسار الأساسي: `/api/v1/admins` (`[Authorize(Roles = "SuperAdmin")]`)
| الطريقة | المسار الكامل | اسم الإجراء (`Action`) | الصلاحية | الوصف التنفيذي |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/v1/admins` | `GetAdmins` | `SuperAdmin` | استعراض كافة مديري الفروع المسجلين في النظام. |
| `GET` | `/api/v1/admins/{id}` | `GetAdminById` | `SuperAdmin` | جلب ملف مدير فرع محدد. |
| `POST` | `/api/v1/admins` | `AssignAdmin` | `SuperAdmin` | تعيين مدير فرع مع التحقق من قاعدة مدير واحد نشط لكل فرع، ومنح دور `Admin` وتوليد رقمه الوظيفي. |
| `PUT` | `/api/v1/admins/{id}` | `UpdateAdmin` | `SuperAdmin` | تعديل بيانات مدير الفرع أو نقله لفرع آخر (مع إعادة فحص قيد المدير الوحيد). |
| `DELETE` | `/api/v1/admins/{id}` | `RemoveAdmin` | `SuperAdmin` | تعطيل مدير الفرع (`IsActive = false`) وسحب صلاحيته. |
| `POST` | `/api/v1/admins/{id}/restore` | `RestoreAdmin` | `SuperAdmin` | استعادة مدير فرع معطل إذا كان فرعه شاغراً من مدير نشط. |
| `POST` | `/api/v1/admins/transfer-superadmin/request` | `RequestTransferSuperAdmin` | `SuperAdmin` | بدء نقل صلاحية `SuperAdmin` بعد التحقق من كلمة المرور وإرسال `OTP` صالح لـ `10` دقائق. |
| `POST` | `/api/v1/admins/transfer-superadmin/confirm` | `ConfirmTransferSuperAdmin` | `SuperAdmin` | تأكيد النقل (بحد أقصى `5` محاولات `OTP`) وتمرير الدور للخليفة أولاً لمنع الفراغ القيادي. |

##### 22. `BranchesController` — المسار الأساسي: `/api/v1/branches` (`[Authorize(Roles = "SuperAdmin")]`)
| الطريقة | المسار الكامل | اسم الإجراء (`Action`) | الصلاحية | الوصف التنفيذي |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/v1/branches/organizations` | `GetOrganizations` | `SuperAdmin` | استعراض كافة الجهات الحكومية لإدارة الفروع التابعة لها. |
| `GET` | `/api/v1/branches` | `GetBranches` | `SuperAdmin` | جلب قائمة الفروع الكاملة (النشطة والمعطلة) لإدارتها. |
| `GET` | `/api/v1/branches/{id}` | `GetBranchById` | `SuperAdmin` | استعراض تفاصيل فرع محدد بالمعرف. |
| `POST` | `/api/v1/branches` | `CreateBranch` | `SuperAdmin` | إنشاء فرع جديد لجهة حكومية وتحديد محافظته وموقعه وأوقات عمله. |
| `PUT` | `/api/v1/branches/{id}` | `UpdateBranch` | `SuperAdmin` | تعديل بيانات فرع قائم. |
| `DELETE` | `/api/v1/branches/{id}` | `DeleteBranch` | `SuperAdmin` | حذف ناعم للفرع (`IsActive = false`) حفاظاً على سلامة الوثائق الصادرة منه تاريخياً. |
| `POST` | `/api/v1/branches/{id}/restore` | `RestoreBranch` | `SuperAdmin` | إعادة تفعيل فرع معطّل (`IsActive = true`). |

##### 23. `EmployeesController` — المسار الأساسي: `/api/v1/employees` (`[Authorize(Roles = "Admin")]`)
| الطريقة | المسار الكامل | اسم الإجراء (`Action`) | الصلاحية | الوصف التنفيذي |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/v1/employees` | `GetEmployees` | `Admin` | جلب قائمة الموظفين العاملين داخل فرع المدير الحالي فقط. |
| `GET` | `/api/v1/employees/{id:guid}` | `GetEmployeeById` | `Admin` | عرض تفاصيل موظف داخل فرع المدير. |
| `POST` | `/api/v1/employees` | `AssignEmployee` | `Admin` | تعيين مواطن حي موظفاً في فرع المدير الحالي وتوليد رقمه الوظيفي وإضافته لدور `Employee`. |
| `PUT` | `/api/v1/employees/{id:guid}` | `UpdateEmployee` | `Admin` | تحديث المسمى الوظيفي وحالة موظف ضمن فرع المدير. |
| `DELETE` | `/api/v1/employees/{id:guid}` | `DeactivateEmployee` | `Admin` | تعطيل موظف في فرع المدير وسحب إمكانية دخوله بدور `Employee`. |
| `POST` | `/api/v1/employees/{id:guid}/activate` | `ActivateEmployee` | `Admin` | إعادة تفعيل موظف معطل داخل فرع المدير. |

---

### 5.4 الخدمات الداخلية والتحتية وخوارزميات الترقيم السيادية

تعتمد المعالجات الـ `Application Handlers` على حزمة من الخدمات الداخلية والخوارزميات المتخصصة المزروعة في `Huwiyati.Application` و`Huwiyati.Infrastructure`:

#### 1. خوارزمية الترقيم السيادي للوثائق (`DocumentNumberGenerator`)
تُنتج أرقاماً قياسية مكونة من **`11` خانة رقمية** تتبع الصيغة الصارمة التالية:

```text
Document / Civil Number (11 Digits) = [ServiceCode: 2 digits] + [BranchCode: 3 digits] + [Sequence: 6 digits]

ServiceCode:
  "01" -> NationalNumber          (فرع تابع للأحوال المدنية)
  "02" -> FamilyNumber            (فرع تابع للأحوال المدنية - عبر Distinct FamilyNumber Count)
  "03" -> BirthCertificateNumber  (فرع تابع للأحوال المدنية)
  "04" -> DeathCertificateNumber  (فرع تابع للأحوال المدنية)
  "05" -> PassportNumber          (فرع تابع للجوازات/الهجرة: "الجوازات" / "الهجرة" / "Passport" / "Immigration")

BranchCode = (branchOrdinal % 999) بصيغة D3
Sequence   = (existingCount + 1 + countOffset) بصيغة D6 (مع حلقة تكرار تتفادى التصادم Collision Retry Loop)
```

#### 2. خوارزمية الترقيم الوظيفي (`EmployeeNumberGenerator`)
تُنتج رقماً وظيفياً هرمياً واضحاً يربط الموظف بجهته وسنة تعيينه وفرعه:

```text
EmployeeNumber = "{OrgCode}-{Year}-{BranchIndex:D3}-{EmployeeIndex:D4}"

OrgCode (رموز الجهات مثل): "01" .. "04" / "09"
Year    = سنة التعيين المكونة من 4 أرقام
```

#### 3. خوارزمية ترقيم الطلبات (`RequestNumberGenerator`)
تُنتج رقماً تسلسلياً يومياً يسهل فرزه ومراجعته في الطوابير والمراسلات:

```text
RequestNumber = "REQ-{yyyyMMdd}-{todayCount + 1:D4}"
```

#### 4. حزمة الخدمات التحتية المساعدة
| الخدمة / المدقق | الواجهة المجردة | المسؤولية البرمجية الدقيقة |
| :--- | :--- | :--- |
| `QRCodeService` | `IQRCodeService` | توليد `QrCodePayload` بطول `32 byte` (`256 bit`) بصيغة `URL-Safe Base64` عبر `GenerateVerificationToken()`، وبناء رابط التحقق `{BaseUrl}/verify/{token}` (بقيمة افتراضية `https://hawiyati.example`) عبر `BuildVerificationUrl()`. |
| `EmailService` | `IEmailService` | إرسال الرسائل عبر `MailKit` (`smtp.gmail.com:587`، `noreply.huwiyati@gmail.com`) عبر `SendEmailAsync`، وقالب `HTML` عربي بتوجيه `RTL` مخصص لرموز التحقق عبر `SendOtpEmailAsync`. |
| `FileStorageService` | `IFileStorageService` | حفظ الصور والمستندات في `wwwroot/uploads/photos/` أو `wwwroot/uploads/documents/` بأسماء `Guid` عشوائية بعد التحقق من الصيغة وحجم `3 MB`، مع حذف الملفات القديمة عند التحديث. |
| `TokenService` | `ITokenService` | بناء وتوقيع رمز الوصول `JWT` (`HMAC-SHA256`)، وحقن `Claims` الدور والمؤسسة والفرع وحالة الحساب. |
| `IdentityService` | `IIdentityService` | إدارة `UserManager` و`RoleManager`: إنشاء المستخدمين، إسناد وسحب الأدوار، فحص كلمة المرور، إعادة ربط الحسابات غير المفعلة عبر `UpdateUnverifiedAccountAsync`، وتحديث الإيميل والهاتف. |
| `CurrentUserService` | `ICurrentUserService` | استخلاص معرف المستخدم الحالي من `IHttpContextAccessor` عبر `ClaimTypes.NameIdentifier` لتغذية حقول التدقيق `CreatedBy`/`UpdatedBy` وتقييد ملكية المعاملات. |
| `ServicePayloadValidator` | `IServicePayloadValidator` | تفكيك `RequestDataJson` من `ServicePayloadValidationModel` والتحقق منه عبر المدققات الخمس الصارمة قبل قبول طلب الخدمة. |
| `ServiceRequestFulfillmentService` | `IServiceRequestFulfillmentService` | تحويل طلب الخدمة المعتمد آلياً إلى تنفيذ فعلي لإصدار/تجديد الوثيقة وربط `FulfilledDocumentId` بجدول الطلبات. |
| `BranchAdminValidator` | `IBranchAdminValidator` | استعلام `HasActiveBranchAdminAsync(branchId, excludeUserId)` لضمان ألا يتجاوز أي فرع مديراً نشطاً واحداً. |
| `BranchValidationExtensions` | دوال توسيعية | التحقق المعياري الموحد للفرع عبر `ValidateCivilRegistryBranchAsync`، `ValidateImmigrationBranchAsync`، و`ValidateActiveBranchAsync`. |

---

### 5.5 المهام الخلفية الدورية (`Background Hosted Services`)

تعمل مهمتان خلفيتان مسجلتان كـ `BackgroundService` منذ إقلاع الخادم في `Huwiyati.Infrastructure` باستخدام مؤقت دوري قدره **`24` ساعة (`PeriodicTimer(TimeSpan.FromHours(24))`)**:

| المهمة الخلفية | الدورة الزمنية | المنطق التنفيذي الدقيق داخل الحلقة الدورية |
| :--- | :--- | :--- |
| `DocumentExpirationMonitorJob` | كل `24` ساعة | `1.` **الانتهاء الآلي (`Auto-Expiration`)**: تفحص جميع جوازات السفر والبطاقات الشخصية والبطاقات العائلية النشطة التي تجاوز تاريخ انتهائها `ExpiryDate` تاريخ اليوم، وتحول حالتها إلى `Expired` (`PassportStatus.Expired` / `NationalIdCardStatus.Expired` / `FamilyStatus.Expired`).<br>`2.` **التنبيهات التدرجية الاستباقية (`Milestones`)**: تحسب الأيام المتبقية لانتهاء كل وثيقة نشطة وتطلق حدث `DocumentsExpiringEvent` عند تطابق الأيام المتبقية مع المحطات التالية:<br>- **جواز السفر (`PassportMilestones`)**: `180`، `90`، `30`، `7`، `1` يوم.<br>- **البطاقة الشخصية (`NationalIdMilestones`)**: `90`، `60`، `30`، `7`، `1` يوم.<br>- **البطاقة العائلية (`FamilyCardMilestones`)**: `90`، `60`، `30`، `7`، `1` يوم. |
| `VerificationCodeCleanupJob` | كل `24` ساعة | **تنظيف رموز `OTP` المستهلكة والمنتهية**: تنفذ حذفاً من جدول `VerificationCodes` لكل سجل يحقق الشرط `(ExpirationTime < now || IsUsed)`، مما يمنع تضخم الجدول بمرور الوقت. |

---

### 5.6 منظومة أحداث النطاق والإشعارات الفورية (`33 Domain Events / 35 Handlers`)

يتبنى النظام بنية تفاعلية تفصل بين تنفيذ العملية الإدارية وتبليغ المواطنين عبر **`33` حدث نطاق (`Domain Events`)** تترجمها **`35` فئة معالجة (`Notification Event Handlers`)** مسجلة عبر `NotificationEventHandlersDependencyInjection` لتحفظ الإشعارات في جدول `Notifications`:

| المجموعة (`Namespace Group`) | العدد | أحداث النطاق (`Domain Events`) ومعالجاتها (`Event Handlers`) | ملاحظات التنفيذ والوصول |
| :--- | :--- | :--- | :--- |
| `1.` أحداث المصادقة والحسابات (`Authentication`) | `7` أحداث | `NewDeviceLoginAttemptEvent`، `NewDeviceLoginSuccessEvent`، `PasswordResetRequestedEvent`، `PasswordResetSuccessEvent`، `AccountDeactivatedEvent`، `AccountReactivatedEvent`، `UserContactUpdatedEvent`. | تنبيه فوري للمستخدم عند كل دخول غير مألوف أو تغيير في وسائل التواصل أو تعطيل/استعادة الحساب. |
| `2.` أحداث الوثائق الشخصية والمدنية (`Documents`) | `7` أحداث | `NationalIdCardIssuedEvent`، `NationalIdCardRenewedEvent`، `PersonDataUpdatedEvent`، `BirthCertificateIssuedEvent`، `ChildDataUpdatedEvent`، `DeathCertificateIssuedEvent`، `DeathCertificateUpdatedEvent`. | يختص `DeathCertificateIssuedEventHandler` بجمع كافة أفراد الأسرة الأحياء في `FamilyMembers` وإبلاغهم تلقائياً بصدور شهادة الوفاة، كما يبلغ حدث الميلاد الوالدين. |
| `3.` أحداث الأسرة والزواج (`Family`) | `4` أحداث | `FamilyCardCreatedEvent`، `FamilyCardRenewedEvent`، `WifeAddedToFamilyEvent`، `FamilyMemberStatusChangedEvent`. | يرسل `WifeAddedToFamilyEventHandler` إشعاراً مزدوجاً لكل من **الزوج** و**الزوجة المضافة** فور التوثيق. |
| `4.` أحداث الجوازات والسفر (`Passport`) | `3` أحداث | `PassportIssuedEvent`، `PassportRenewedEvent`، `TravelRecordAddedEvent`. | يُنبّه المواطن فور صدور الجواز أو تجديده أو تسجيل أي ختم مغادرة/وصول على منفذ حدودي.<br>*(ملاحظة تاريخية: وُجد ملفان مكرران في جذر الأحداث `Huwiyati.Domain/Events/PassportIssuedEvent.cs` و`PassportRenewedEvent.cs` إلى جانب نسختيهما داخل مجلد `Passport`).* |
| `5.` أحداث الطلبات الإلكترونية (`Requests`) | `3` أحداث | `ServiceRequestCreatedEvent`، `ServiceRequestStatusChangedEvent`، `ServiceRequestCancelledEvent`. | يرافق المواطن خطوة بخطوة منذ تقديم الطلب وحتى الإنجاز والاعتماد أو الرفض أو الإلغاء. |
| `6.` أحداث الإدارة والفروع (`Organizations`) | `8` أحداث | `AdminAssignedEvent`، `AdminUpdatedEvent`، `AdminRemovedEvent`، `AdminRestoredEvent`، `EmployeeAssignedEvent`، `EmployeeUpdatedEvent`، `EmployeeDeactivatedEvent`، `EmployeeActivatedEvent`. | إشعارات وظيفية مباشرة للمواطن عند تعيينه أو تحديث مهامه أو إيقافه أو استعادته كموظف أو مدير فرع. |
| `7.` أحداث التذكير بانتهاء الوثائق (`Expiry`) | `1` حدث / `3` معالجات | الحدث الموحّد `DocumentsExpiringEvent` وتستمع إليه ثلاثة معالجات متخصصة:<br>• `NationalIdCardExpiringEventHandler`<br>• `PassportExpiringEventHandler`<br>• `FamilyCardExpiringEventHandler` | يبثها `DocumentExpirationMonitorJob` يومياً لتذكير المواطن في المحطات الزمنية المحددة لكل وثيقة قبل انتهاء صلاحيتها. |

---

## القسم السادس: التفاصيل الهندسية الخفية، القرارات التصميمية، والديون التقنية

يجمع هذا القسم خلاصات تحليلية معمقة لن تجدها في وصف الواجهات التقليدي؛ وهو بمثابة **«الصندوق الأسود الهندسي»** الذي يشرح لماذا بُنيت بعض الأجزاء بهذه الطريقة، وما الجوانب التي تستحق الإبراز أو المعالجة عند كتابة وثيقة المشروع النهائية.

### 6.1 قرارات تصميمية وخفايا تشغيلية بارزة

1. **الفصل التام بين السجل المدني (`Persons`) وحساب البوابة (`ApplicationUsers`)**:
   صُممت قاعدة البيانات بحيث يسبق المواطنُ حسابَه الرقميَّ دائماً؛ فيُنشأ سجل `Person` عند الولادة أو التأسيس المدني، وقد تمر سنوات قبل أن يسجل المواطن حساب `ApplicationUser` عبر `/api/v1/auth/register`. هذا الفصل يتيح ربط المواليد، وحالات الوفاة، والزوجات غير المسجلات في التطبيق بالوثائق العائلية دون اشتراط امتلاكهن حسابات دخول مسبقة.
2. **نقاط نهاية مستثناة عمداً من `[Authorize]` في `ProfileController`**:
   لا يحمل كل من `/api/v1/profile/request-otp` و`/api/v1/profile/deactivate-account` و`/api/v1/profile/reactivate-account` سمة `[Authorize]`. والسبب الهندسي المنطقي هو أن **المستخدم المعطّل حسابُه (`Deactivated`) لا يستطيع تسجيل الدخول للحصول على `JWT` أصلاً**، لذا اشترطت المعالجات (`RequestAccountOtpHandler`، `DeactivateAccountHandler`، `ReactivateAccountHandler`) إثبات الهوية داخلياً بمطابقة `NationalNumber + Password + OTP`.
3. **نظام الأرشفة الوثائقية غير الماحي (`Non-Destructive Document Versioning`)**:
   لا يكتب النظام فوق بيانات البطاقة الشخصية أو الجواز أو البطاقة العائلية القديمة عند التجديد؛ بل يحوّل السجل السابق إلى حالة `Expired` ويُنشئ صفاً جديداً كلياً بمعرّف `Guid v7` جديد و`QrCodePayload` جديد مع بقاء `NationalNumber` أو `FamilyNumber` ثابتاً (ولهذا السبب جرى تعديل فهرس `FamilyNumber` إلى فهرس غير فريد في الترحيل رقم `12` `updateFamlayTables`). هذا يضمن تتبع تاريخ الوثائق (`history/{nationalNumber}`) بدقة قضائية، بينما تُحذف الصورة الشخصية القديمة من القرص فقط عند رفع صورة جديدة لتوفير المساحة.
4. **الاستمرارية القيادية عند نقل صلاحية `SuperAdmin` (`Zero Lockout Transfer`)**:
   نفّذ `ConfirmTransferSuperAdminHandler` عملية النقل بمنح دور `SuperAdmin` للمرشح الجديد **قبل** سحبه من القائم الحالي، لمنع بقاء النظام بلا أي `SuperAdmin` في حال تعذر الإجراء في المنتصف، مدعوماً بحاجز `5` محاولات خاطئة للرمز ومنع نقل الدور لمتوفى أو لموظف/مدير نشط في فرع.
5. **إعادة ربط الحسابات غير المفعّلة (`Unverified Account Rebinding`)**:
   بدلاً من إجبار المواطن على مراجعة الإدارة إذا أخطأ في كتابة بريده الإلكتروني أثناء التسجيل الأول، يسمح `RegisterHandler` عبر `UpdateUnverifiedAccountAsync` بإعادة التسجيل بنفس الرقم الوطني طالما ما زال الحساب في `PendingActivation`، مع إلغاء كافة رموز الـ `OTP` القديمة وإرسال رمز جديد للبريد المصحح.
6. **قيود الاختصاص المؤسسي للفروع (`Branch Specialization Enforcement`)**:
   لم يكتفِ النظام بالتحقق من نشاط الفرع فقط، بل ربط نوع الوثيقة بهوية الجهة الحكومية الأم للفرع عبر `BranchValidationExtensions`؛ فلا تقبل منظومة الجوازات وحركة السفر إلا فروع جهة «الجوازات والهجرة»، ولا تقبل البطاقة الشخصية وشهادات الميلاد والوفاة والعائلة إلا فروع «الأحوال المدنية»، بينما ترتبط المستشفيات كفرع مُبلِّغ (`HospitalBranchId`) في شهادتي الميلاد والوفاة.

---

### 6.2 الديون التقنية، عدم التجانس، ومخرجات العمل الجارية

رصد الفحص المباشر للمستودع النقاط التقنية التالية التي يُوصى بتوثيقها بشفافية ضمن فصل «التحديات والقيود والعمل المستقبلي»:

1. **تخزين `RequestStatus` كقيمة رقمية (`int`) مقابل النصوص لبقية التعدادات**:
   تحول جميع التعدادات الـ `12` الأخرى المخزنة في الجداول إلى نصوص مقروءة (`nvarchar`)، بينما يُحفظ `Status` في جدولي `ServiceRequests` و`RequestStatusHistories` كقيمة `int` (`1` إلى `6`) منذ الترحيل رقم `18` `UpdateRequestStatusEnum`.
2. **فجوات التغطية الجزئية في نظام التدقيق (`Audit Interceptor Boundary`)**:
   - يغطي `SaveChangesAsync` جميع الكيانات الوارثة من `BaseEntity`، لكن جدول `ApplicationUsers` لا يرث من `BaseEntity`؛ لذا فإن تحديثات `Identity` الصرفة لا تُسجَّل في `AuditLogs`.
   - كما أن جدول `Organizations` لا يرث من `AuditableEntity` بعكس جدول الفروع `OrganizationBranches`.
   - يُملأ `MarriageContracts.ApprovedByUserId` حالياً بقيمة `Guid.Empty` بدلاً من تمرير `ICurrentUserService.UserId`.
3. **التكرار والتسميات التاريخية داخل المستودع**:
   - وجود نسختين من حدثَي `PassportIssuedEvent.cs` و`PassportRenewedEvent.cs` في الجذر `Huwiyati.Domain/Events/` وفي المجلد الفرعي `Passport/`.
   - بقاء أخطاء إملائية تاريخية داخل أسماء الترحيلات القديمة (`addFamlayFeaturesTables`، `updateFamlayTables`، `AddBirthCirtificateTable`) وفي نص رسالة خطأ برمجية (`"contranct"`).
4. **غياب الاختبارات الآلية (`Missing Automated Test Suite`)**:
   على الرغم من إشارة الخطط الأولية في `Docs/` إلى اختبارات برمجية، لا يتضمن الحل `Huwiyati.sln` حالياً مشروع اختبارات (`Unit` أو `Integration Tests`).
5. **المقارنة مع الوحدات المؤجلة في خطط `Docs/`**:
   ما تزال منظومة المرور ورخص القيادة (`Traffic & Driving Licenses`) والسجل الطبي الكامل للمستشفيات غير منفذة كجداول ومتحكمات، مع وجود السجل المؤسسي الأساسي لجهة المرور والمستشفيات في `OrganizationSeeder` تمهيداً لإضافتها مستقبلاً.
6. **تغييرات محلية غير مودعة (`Uncommitted Working Tree`)**:
   يوجد في سجل العمل المحلي تعديلان غير مودعَين (`git status`) على `PersonController.cs` و`NationalIdCardController.cs` لإضافة وسوم توثيق `OpenAPI`/`Swagger` (`[Tags]`)، بالإضافة إلى ملفات مرفوعة للاختبار تحت المجلد غير المتعقب `Huwiyati.API/wwwroot/`.

---

### 6.3 دليل استثمار هذا المرجع في صياغة كتاب التخرج والتوثيق الرسمي

يمكنك تحويل أقسام هذا الدليل مباشرةً إلى فصول كتاب المشروع وفق التوزيع التالي:

| فصل كتاب المشروع الرسمي | القسم المصدر في هذه الوثيقة | كيفية الاستفادة المباشرة |
| :--- | :--- | :--- |
| **الفصل الأول: المقدمة، المشكلة، والأهداف** | المقدمة + القسم `1.1` و`1.4` | صياغة نطاق النظام الحكومي الموحد وتغطية فجوة التحول الرقمي مقارنةً بالخطط الأصلية. |
| **الفصل الثاني: منهجية التطوير وإدارة المشروع** | القسم `1.2` و`1.3` | إدراج الجدول الزمني التطوري لـ `21 PR` وسجل الترحيلات الـ `21` كدليل عملي على التطوير التكراري (`Iterative Delivery`). |
| **الفصل الثالث: التحليل والنماذج الوظيفية** | القسم `5.1` و`5.2` | استخراج خريطة الوحدات الـ `9`، جدول الخدمات الـ `5`، ومخطط الحالات `RequestStatus` لصياغة حالات الاستخدام (`Use Cases`). |
| **الفصل الرابع: المعمارية وتصميم النظام** | القسم `2.1` إلى `2.4` + `5.4` إلى `5.6` | الاعتماد على مخطط الطبقات الأربع، مخطط خط المعالجة `Sequence Diagram`، آلية `Mediator-less CQRS`، المهام الخلفية، والأحداث الـ `33`. |
| **الفصل الخامس: تصميم قاعدة البيانات (`DB Design`)** | القسم `3.1` إلى `3.7` (كاملاً) | نسخ مخططي `Mermaid ERD` وقاموس البيانات الكامل لجميع الجداول الـ `27` والفهارس والعلاقات والـ `14 Enum` والتهيئة والتدقيق. |
| **الفصل السادس: أمن وحماية النظام (`Security`)** | القسم `4.1` إلى `4.9` | توثيق طبقات الدفاع الثماني، حماية `JWT`، بصمة الجهاز، الـ `OTP`، العزل الفرعي، والحواجز القانونية للمتوفى والطلاق. |
| **الفصل السابع: واجهات النظام والاختبار والقيود** | القسم `5.3` + `4.10` + `6.1` و`6.2` | إدراج فهرس المتحكمات الـ `23` (`101 Endpoints`) في ملحق الـ `API`، وتقديم فصل «القيود والعمل المستقبلي» استناداً لتقرير الشفافية الأمنية والديون التقنية. |

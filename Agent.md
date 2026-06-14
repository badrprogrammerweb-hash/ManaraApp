# Agent.md — خطة مشروع منارة الحية

> **هذا الملف هو المصدر الوحيد للحقيقة لحالة المشروع.**
> اقرأه كاملاً في كل محادثة جديدة بعد قراءة `PROJECT_GUIDELINES.md`.
> ابدأ من أول مهمة غير مكتملة في المرحلة الحالية.
> حدّث حالة كل مهمة فور إكمالها — لا تنتظر نهاية الجلسة.

---

## جدول ملخص المراحل

| # | المرحلة | الحالة | تاريخ البدء | تاريخ الانتهاء |
|---|---|---|---|---|
| 0 | التأسيس والبنية التحتية | 🔄 قيد التنفيذ | 2026-06-14 | — |
| 1 | الطلاب والفصول | ⬜ لم تبدأ | — | — |
| 2 | الحضور والغياب | ⬜ لم تبدأ | — | — |
| 3 | المعلمون والجدول الدراسي | ⬜ لم تبدأ | — | — |
| 4 | الدرجات والتقييم | ⬜ لم تبدأ | — | — |
| 5 | الشؤون المالية | ⬜ لم تبدأ | — | — |
| 6 | لوحة التحكم والتقارير | ⬜ لم تبدأ | — | — |
| 7 | الاختبار والإطلاق | ⬜ لم تبدأ | — | — |

> **المرحلة الحالية النشطة: المرحلة 0**

---

## المرحلة 0 — التأسيس والبنية التحتية

**الهدف**: بناء الأساس التقني الكامل الذي تعتمد عليه كل المراحل التالية:
مخطط قاعدة البيانات الشامل، هيكل الـ Solution، نظام تسجيل الدخول، تطبيق
نظام التصميم البصري، والاتصال بقاعدة البيانات.

---

### 0.1 — تصميم مخطط قاعدة البيانات وتوثيقه

**الحالة**: ✅ مكتملة — 2026-06-14

المخطط يغطي كل الكيانات اللازمة للوحدات الثماني، حتى لو استُخدمت بعضها في مراحل لاحقة.

#### الجداول المطلوبة:

**أ) المستخدمون والأدوار**

```
Users
  Id            INT IDENTITY PK
  Username      NVARCHAR(50)   NOT NULL UNIQUE
  PasswordHash  NVARCHAR(255)  NOT NULL          -- BCrypt hash
  FullName      NVARCHAR(100)  NOT NULL
  RoleId        INT            NOT NULL FK→Roles
  IsActive      BIT            NOT NULL DEFAULT 1
  CreatedAt     DATETIME2      NOT NULL DEFAULT GETDATE()
  UpdatedAt     DATETIME2      NOT NULL DEFAULT GETDATE()

Roles
  Id            INT IDENTITY PK
  Name          NVARCHAR(50)   NOT NULL UNIQUE   -- admin, teacher, accountant, secretary
  NameAr        NVARCHAR(50)   NOT NULL          -- مدير، معلم، محاسب، سكرتير
  CreatedAt     DATETIME2      NOT NULL DEFAULT GETDATE()
  UpdatedAt     DATETIME2      NOT NULL DEFAULT GETDATE()
```

**ب) إعدادات المدرسة**

```
SchoolSettings
  Id                 INT IDENTITY PK
  SchoolName         NVARCHAR(200)  NOT NULL
  CurrentAcademicYearId INT        NULL FK→AcademicYears
  OfficialPhone      NVARCHAR(20)   NULL
  LogoPath           NVARCHAR(500)  NULL
  CreatedAt          DATETIME2      NOT NULL DEFAULT GETDATE()
  UpdatedAt          DATETIME2      NOT NULL DEFAULT GETDATE()
```

**ج) الهيكل الأكاديمي**

```
AcademicYears
  Id            INT IDENTITY PK
  Name          NVARCHAR(20)   NOT NULL   -- مثال: 2024-2023
  StartDate     DATE           NOT NULL
  EndDate       DATE           NOT NULL
  IsCurrent     BIT            NOT NULL DEFAULT 0
  CreatedAt     DATETIME2      NOT NULL DEFAULT GETDATE()
  UpdatedAt     DATETIME2      NOT NULL DEFAULT GETDATE()

Terms                                     -- الفصول الدراسية
  Id              INT IDENTITY PK
  AcademicYearId  INT          NOT NULL FK→AcademicYears ON DELETE CASCADE
  Name            NVARCHAR(50) NOT NULL   -- الفصل الدراسي الأول
  StartDate       DATE         NOT NULL
  EndDate         DATE         NOT NULL
  IsCurrent       BIT          NOT NULL DEFAULT 0
  CreatedAt       DATETIME2    NOT NULL DEFAULT GETDATE()
  UpdatedAt       DATETIME2    NOT NULL DEFAULT GETDATE()

GradeLevels                               -- الصفوف الدراسية (الأول، الثاني...)
  Id            INT IDENTITY PK
  Name          NVARCHAR(50)   NOT NULL   -- الصف الأول الابتدائي
  ShortName     NVARCHAR(20)   NOT NULL   -- الأول
  LevelOrder    INT            NOT NULL   -- للترتيب
  CreatedAt     DATETIME2      NOT NULL DEFAULT GETDATE()
  UpdatedAt     DATETIME2      NOT NULL DEFAULT GETDATE()

Classes                                   -- الشُّعب/الفصول (الأول-أ، الأول-ب...)
  Id              INT IDENTITY PK
  GradeLevelId    INT          NOT NULL FK→GradeLevels ON DELETE RESTRICT
  Name            NVARCHAR(10) NOT NULL   -- أ، ب، ج
  AcademicYearId  INT          NOT NULL FK→AcademicYears ON DELETE RESTRICT
  HomeTeacherId   INT          NULL FK→Teachers ON DELETE SET NULL
  CreatedAt       DATETIME2    NOT NULL DEFAULT GETDATE()
  UpdatedAt       DATETIME2    NOT NULL DEFAULT GETDATE()
```

**د) الطلاب وأولياء الأمور**

```
Guardians                                 -- أولياء الأمور
  Id            INT IDENTITY PK
  FullName      NVARCHAR(100)  NOT NULL
  Phone         NVARCHAR(20)   NOT NULL
  Relation      NVARCHAR(30)   NOT NULL   -- الأب، الأم، الأخ، الوصي...
  CreatedAt     DATETIME2      NOT NULL DEFAULT GETDATE()
  UpdatedAt     DATETIME2      NOT NULL DEFAULT GETDATE()

Students
  Id              INT IDENTITY PK
  StudentNumber   NVARCHAR(20)   NOT NULL UNIQUE  -- STU-2024-0145 (مولَّد في الكود)
  FirstName       NVARCHAR(50)   NOT NULL
  FatherName      NVARCHAR(50)   NOT NULL
  FamilyName      NVARCHAR(50)   NOT NULL
  DateOfBirth     DATE           NOT NULL
  Nationality     NVARCHAR(50)   NOT NULL DEFAULT N'سعودي'
  ClassId         INT            NULL FK→Classes ON DELETE SET NULL
  GuardianId      INT            NOT NULL FK→Guardians ON DELETE RESTRICT
  EnrollmentDate  DATE           NOT NULL
  Status          TINYINT        NOT NULL DEFAULT 1  -- 1=نشط، 2=منسحب، 3=منقول
  PhotoPath       NVARCHAR(500)  NULL
  Notes           NVARCHAR(1000) NULL
  CreatedAt       DATETIME2      NOT NULL DEFAULT GETDATE()
  UpdatedAt       DATETIME2      NOT NULL DEFAULT GETDATE()
```

**هـ) المعلمون والمواد**

```
Teachers
  Id              INT IDENTITY PK
  EmployeeId      NVARCHAR(20)   NOT NULL UNIQUE  -- TCH-2023-044 (مولَّد في الكود)
  FullName        NVARCHAR(100)  NOT NULL
  Specialization  NVARCHAR(100)  NOT NULL
  Phone           NVARCHAR(20)   NOT NULL
  Status          TINYINT        NOT NULL DEFAULT 1  -- 1=على رأس العمل، 2=إجازة، 3=معلَّق
  UserId          INT            NULL FK→Users ON DELETE SET NULL
  HireDate        DATE           NOT NULL
  CreatedAt       DATETIME2      NOT NULL DEFAULT GETDATE()
  UpdatedAt       DATETIME2      NOT NULL DEFAULT GETDATE()

Subjects                                  -- المواد الدراسية
  Id              INT IDENTITY PK
  Name            NVARCHAR(100)  NOT NULL
  GradeLevelId    INT            NULL FK→GradeLevels ON DELETE SET NULL  -- NULL=لكل الصفوف
  CreatedAt       DATETIME2      NOT NULL DEFAULT GETDATE()
  UpdatedAt       DATETIME2      NOT NULL DEFAULT GETDATE()

TeacherSubjectClasses                     -- ربط المعلم بالمادة والفصل
  Id              INT IDENTITY PK
  TeacherId       INT            NOT NULL FK→Teachers ON DELETE CASCADE
  SubjectId       INT            NOT NULL FK→Subjects ON DELETE CASCADE
  ClassId         INT            NOT NULL FK→Classes ON DELETE CASCADE
  AcademicYearId  INT            NOT NULL FK→AcademicYears ON DELETE RESTRICT
  CreatedAt       DATETIME2      NOT NULL DEFAULT GETDATE()
  UpdatedAt       DATETIME2      NOT NULL DEFAULT GETDATE()
  UNIQUE (TeacherId, SubjectId, ClassId, AcademicYearId)
```

**و) الجدول الدراسي**

```
SchedulePeriods                           -- الحصص والفسحات (قابلة للتخصيص)
  Id              INT IDENTITY PK
  Name            NVARCHAR(50)   NOT NULL  -- الحصة الأولى، الفسحة الأولى...
  StartTime       TIME           NOT NULL
  EndTime         TIME           NOT NULL
  IsBreak         BIT            NOT NULL DEFAULT 0
  DisplayOrder    INT            NOT NULL
  CreatedAt       DATETIME2      NOT NULL DEFAULT GETDATE()
  UpdatedAt       DATETIME2      NOT NULL DEFAULT GETDATE()

ScheduleSlots                             -- خانات الجدول
  Id              INT IDENTITY PK
  ClassId         INT            NOT NULL FK→Classes ON DELETE CASCADE
  SubjectId       INT            NOT NULL FK→Subjects ON DELETE RESTRICT
  TeacherId       INT            NOT NULL FK→Teachers ON DELETE RESTRICT
  PeriodId        INT            NOT NULL FK→SchedulePeriods ON DELETE RESTRICT
  DayOfWeek       TINYINT        NOT NULL  -- 0=الأحد، 1=الاثنين... 4=الخميس
  AcademicYearId  INT            NOT NULL FK→AcademicYears ON DELETE RESTRICT
  Room            NVARCHAR(50)   NULL
  CreatedAt       DATETIME2      NOT NULL DEFAULT GETDATE()
  UpdatedAt       DATETIME2      NOT NULL DEFAULT GETDATE()
  UNIQUE (ClassId, PeriodId, DayOfWeek, AcademicYearId)
```

**ز) الحضور والغياب**

```
Attendance
  Id              INT IDENTITY PK
  StudentId       INT            NOT NULL FK→Students ON DELETE RESTRICT
  ClassId         INT            NOT NULL FK→Classes ON DELETE RESTRICT
  Date            DATE           NOT NULL
  Status          TINYINT        NOT NULL  -- 1=حاضر، 2=غائب، 3=متأخر
  ExcuseType      NVARCHAR(50)   NULL      -- مرض، عذر طبي، ظرف عائلي...
  Notes           NVARCHAR(200)  NULL
  RecordedByUserId INT           NULL FK→Users ON DELETE SET NULL
  CreatedAt       DATETIME2      NOT NULL DEFAULT GETDATE()
  UpdatedAt       DATETIME2      NOT NULL DEFAULT GETDATE()
  UNIQUE (StudentId, Date)
```

**ح) الدرجات والتقييم**

```
ExamTypes                                 -- أنواع التقييم
  Id              INT IDENTITY PK
  Name            NVARCHAR(100)  NOT NULL  -- اختبار منتصف الفصل، الاختبار النهائي...
  MaxScore        DECIMAL(5,2)   NOT NULL  -- الدرجة الكاملة
  AcademicYearId  INT            NOT NULL FK→AcademicYears ON DELETE RESTRICT
  CreatedAt       DATETIME2      NOT NULL DEFAULT GETDATE()
  UpdatedAt       DATETIME2      NOT NULL DEFAULT GETDATE()

Marks                                     -- درجات الطلاب
  Id              INT IDENTITY PK
  StudentId       INT            NOT NULL FK→Students ON DELETE RESTRICT
  SubjectId       INT            NOT NULL FK→Subjects ON DELETE RESTRICT
  ExamTypeId      INT            NOT NULL FK→ExamTypes ON DELETE RESTRICT
  TermId          INT            NOT NULL FK→Terms ON DELETE RESTRICT
  Score           DECIMAL(5,2)   NULL      -- NULL = لم تُرصد بعد
  TeacherNotes    NVARCHAR(200)  NULL
  RecordedByUserId INT           NULL FK→Users ON DELETE SET NULL
  CreatedAt       DATETIME2      NOT NULL DEFAULT GETDATE()
  UpdatedAt       DATETIME2      NOT NULL DEFAULT GETDATE()
  UNIQUE (StudentId, SubjectId, ExamTypeId, TermId)
```

**ط) الشؤون المالية**

```
FeeStructures                             -- هيكل الرسوم
  Id              INT IDENTITY PK
  Name            NVARCHAR(100)  NOT NULL  -- رسوم الصف الأول الابتدائي
  Amount          DECIMAL(10,2)  NOT NULL
  GradeLevelId    INT            NULL FK→GradeLevels ON DELETE SET NULL  -- NULL=لكل الصفوف
  AcademicYearId  INT            NOT NULL FK→AcademicYears ON DELETE RESTRICT
  CreatedAt       DATETIME2      NOT NULL DEFAULT GETDATE()
  UpdatedAt       DATETIME2      NOT NULL DEFAULT GETDATE()

StudentFees                               -- الرسوم المخصصة لكل طالب
  Id              INT IDENTITY PK
  StudentId       INT            NOT NULL FK→Students ON DELETE RESTRICT
  FeeStructureId  INT            NOT NULL FK→FeeStructures ON DELETE RESTRICT
  AcademicYearId  INT            NOT NULL FK→AcademicYears ON DELETE RESTRICT
  TotalAmount     DECIMAL(10,2)  NOT NULL  -- قد يختلف عن FeeStructure (خصم/إعفاء)
  Status          TINYINT        NOT NULL DEFAULT 3  -- 1=مدفوع، 2=جزئي، 3=غير مدفوع
  CreatedAt       DATETIME2      NOT NULL DEFAULT GETDATE()
  UpdatedAt       DATETIME2      NOT NULL DEFAULT GETDATE()
  UNIQUE (StudentId, FeeStructureId, AcademicYearId)

Payments                                  -- سجل المدفوعات
  Id              INT IDENTITY PK
  StudentFeeId    INT            NOT NULL FK→StudentFees ON DELETE RESTRICT
  Amount          DECIMAL(10,2)  NOT NULL
  PaymentDate     DATE           NOT NULL
  ReceiptNumber   NVARCHAR(50)   NULL
  ReceivedByUserId INT           NULL FK→Users ON DELETE SET NULL
  Notes           NVARCHAR(200)  NULL
  CreatedAt       DATETIME2      NOT NULL DEFAULT GETDATE()
  UpdatedAt       DATETIME2      NOT NULL DEFAULT GETDATE()
```

**تحقق الإكمال**: وثّق كل الجداول في `Agent.md` مع العلاقات ثم انتقل لـ 0.2.

---

### 0.2 — هيكل Solution والمشاريع الأربعة

**الحالة**: 🔄 قيد التنفيذ

**المهام**:

- [ ] إنشاء Solution جديد (أو إعادة هيكلة القائم) باسم `Manara`
- [ ] إنشاء مشروع `Manara.UI` (WPF App، .NET 10، Windows)
- [ ] إنشاء مشروع `Manara.Domain` (Class Library، .NET 10)
- [ ] إنشاء مشروع `Manara.Data` (Class Library، .NET 10)
- [ ] إنشاء مشروع `Manara.Services` (Class Library، .NET 10)
- [ ] إضافة المراجع: UI → Services → Data → Domain (سلسلة أحادية الاتجاه)
- [ ] إنشاء بنية المجلدات الكاملة داخل كل مشروع وفق ما في `PROJECT_GUIDELINES.md`
- [ ] إنشاء ملف `appsettings.json` (أو `app.config`) في `Manara.UI` للـ Connection String
- [ ] التأكد من أن الـ Solution يُبنى بدون أخطاء (build succeeds)

**ملفات نقطة البداية في `Manara.Domain`**:
- جميع الـ Entities المقابلة لجداول 0.1
- الـ Enums: `AttendanceStatus`, `StudentStatus`, `PaymentStatus`, `TeacherStatus`, `UserRole`

**ملفات نقطة البداية في `Manara.Data`**:
- `ManaraDbContext.cs` مع DbSet لكل Entity
- `IRepository<T>` و `Repository<T>` (Generic Repository)

---

### 0.3 — نظام تسجيل الدخول والأدوار

**الحالة**: ⬜ لم تبدأ

**المهام**:

- [ ] إنشاء `LoginView.xaml` مع حقلي اسم المستخدم وكلمة المرور وزر الدخول
  - تصميم بسيط: بطاقة مركزية، شعار منارة، خط Tajawal، ألوان نظام التصميم
  - لا شريط جانبي في شاشة الدخول
- [ ] إنشاء `LoginViewModel.cs` مع `LoginCommand`
- [ ] إنشاء `AuthService` في `Manara.Services`:
  - التحقق من اسم المستخدم/كلمة المرور مقابل جدول `Users`
  - **التشفير: BCrypt** (مكتبة `BCrypt.Net-Next`)
  - إرجاع `CurrentUser` object عند نجاح الدخول
- [ ] إنشاء `CurrentUserSession` (Singleton) يحمل بيانات المستخدم المسجَّل دخوله:
  - الاسم، الدور، الصلاحيات
- [ ] ربط ظهور/إخفاء عناصر القائمة الجانبية بالدور (مبدأ تصريح بسيط قائم على الدور)
- [ ] بيانات Seed في `DbInitializer.cs`:
  - الأدوار الأربعة: `admin`، `teacher`، `accountant`، `secretary`
  - مستخدم مدير افتراضي: Username=`admin`، Password=`Admin@2024`

---

### 0.4 — تطبيق نظام التصميم (Design System)

**الحالة**: ⬜ لم تبدأ

**المهام**:

- [ ] تنزيل وتضمين خطوط Tajawal (.ttf) في `Manara.UI/Resources/Fonts/`
  - Tajawal-Regular.ttf (400)
  - Tajawal-Medium.ttf (500)
  - Tajawal-Bold.ttf (700)
- [ ] إنشاء `Colors.xaml` بكل مفاتيح الألوان الـ 16 (انظر `PROJECT_GUIDELINES.md` قسم 4)
- [ ] إنشاء `Typography.xaml` بأنماط TextBlock لكل المستويات النصية الثمانية
- [ ] إنشاء `Buttons.xaml` (Primary / Secondary / Danger / Ghost / Icon)
- [ ] إنشاء `Inputs.xaml` (TextBox / ComboBox / DatePicker / SearchBox مع أيقونة داخلية)
- [ ] إنشاء `Cards.xaml` (Standard Card + KPI Card مع حد ألوان جانبي)
- [ ] إنشاء `Badges.xaml` (كل أنواع الشارات: نشط، غائب، متأخر، مدفوع، ممتاز...)
- [ ] إنشاء `DataGrid.xaml` (Style مخصص: header bg، row height 48px، hover، no vertical borders)
- [ ] تحميل كل ResourceDictionaries في `App.xaml` بالترتيب الصحيح
- [ ] ضبط `FlowDirection="RightToLeft"` على Application + `FontFamily` = Tajawal
- [ ] بناء `ShellView.xaml`:
  - شريط جانبي 230px (ثابت، لا يطوى)
  - الجزء العلوي: شعار المدرسة + اسمها + "نظام إدارة المدارس"
  - 8 عناصر تنقل مع أيقونات (Outline style) وتسميات عربية
  - الجزء السفلي: عنصرا الإعدادات وتسجيل الخروج
  - شريط علوي 56px: العنوان يمين، الأزرار + جرس يسار
  - منطقة محتوى: `ContentPresenter` أو `Frame` يعرض الشاشة الحالية
- [ ] بناء 8 شاشات `Placeholder` فارغة (View + ViewModel لكل منها) بعنوان فقط
- [ ] اختبار التنقل بين الشاشات عبر الشريط الجانبي

**التحقق البصري الإلزامي**: قارن الشريط الجانبي والشريط العلوي بصور `UI/_1/` و`UI/_2/`
قبل الاعتبار مكتملة.

---

### 0.5 — الاتصال بقاعدة البيانات والتهيئة

**الحالة**: ⬜ لم تبدأ

**المهام**:

- [ ] تثبيت NuGet packages المطلوبة:
  - `Microsoft.EntityFrameworkCore.SqlServer`
  - `Microsoft.EntityFrameworkCore.Tools`
  - `BCrypt.Net-Next`
  - `Microsoft.Extensions.DependencyInjection`
  - `Microsoft.Extensions.Configuration.Json`
- [ ] إعداد Connection String في `appsettings.json` للـ LocalDB:
  ```json
  "ConnectionStrings": {
    "ManaraDb": "Server=(localdb)\\mssqllocaldb;Database=ManaraDb;Trusted_Connection=True;"
  }
  ```
- [ ] تهيئة DbContext في `App.xaml.cs` مع DI container
- [ ] إنشاء `Migration` الأولى باسم `Phase0_InitialSchema` تبني كل جداول 0.1
- [ ] تشغيل الـ Migration والتحقق من إنشاء قاعدة البيانات
- [ ] تشغيل `DbInitializer.cs` عند بدء التطبيق لإضافة:
  - الأدوار الأربعة الأساسية
  - المستخدم المدير الافتراضي (admin / Admin@2024)
  - سنة دراسية حالية: "2024-2025"، فصل دراسي أول
  - إعدادات مدرسة افتراضية: "مدرسة الأمل الابتدائية"
  - فترات جدول دراسي افتراضية: 4 حصص + فسحة

---

### معايير الإنجاز للمرحلة 0 (Definition of Done)

يجب أن تتحقق **جميع** الشروط التالية لاعتبار المرحلة 0 مكتملة:

- [ ] المشروع يُبنى (`dotnet build`) بدون أخطاء أو تحذيرات.
- [ ] التطبيق ينطلق بدون استثناءات.
- [ ] شاشة تسجيل الدخول تظهر عند بدء التطبيق.
- [ ] تسجيل الدخول يعمل بالمستخدم الافتراضي (`admin` / `Admin@2024`).
- [ ] الشريط الجانبي يظهر بعد الدخول مع 8 عناصر تنقل و الإعدادات والخروج.
- [ ] التنقل بين الشاشات الـ 8 يعمل (شاشات placeholder فارغة مقبولة في هذه المرحلة).
- [ ] الواجهة كاملة RTL، خط Tajawal في كل مكان.
- [ ] ألوان الواجهة تطابق نظام التصميم بصرياً (مقارنة بـ `UI/_1/` و`UI/_2/`).
- [ ] قاعدة البيانات منشأة في LocalDB بكل الجداول الموثقة في 0.1.
- [ ] Seed data موجود: أدوار + مستخدم + سنة دراسية + إعدادات + حصص.
- [ ] `Agent.md` محدَّث بحالات مكتملة لكل مهام المرحلة 0 + تاريخ الانتهاء.

---

## قرارات وتغييرات

> هذا القسم يُملأ تدريجياً أثناء التنفيذ. كل إدخال يحمل: التاريخ، المهمة المرتبطة،
> القرار المتخذ، والسبب. لا تنتظر نهاية الجلسة — سجّل القرار فور اتخاذه.

| التاريخ | المهمة | القرار | السبب |
|---|---|---|---|
| 2026-06-14 | 0.3 | BCrypt (BCrypt.Net-Next) لتشفير كلمات المرور | خوارزمية موثوقة وآمنة ضد هجمات القواميس، سهلة التضمين |
| 2026-06-14 | 0.1 | حقل `Status` في Students كـ TINYINT مع قيم رقمية | أداء أفضل في الاستعلامات من NVARCHAR، القيم موثقة في Enum |
| 2026-06-14 | 0.1 | اسم الطالب مقسم (FirstName, FatherName, FamilyName) | يتوافق مع النظام السعودي لأسماء الطلاب في السجلات الرسمية |
| 2026-06-14 | 0.2 | إبقاء المشروع الحالي ManaraApp كـ Manara.UI ونقل الملفات | تجنب فقدان إعدادات .slnx الحالية وإعادة الربط يدوياً |

---

*آخر تحديث: 2026-06-14 — إنشاء الخطة التأسيسية الأولية*

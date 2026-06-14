# PROJECT_GUIDELINES.md — دليل مشروع منارة

> **قرأ هذا الملف أولاً — في كل محادثة جديدة — قبل أي شيء آخر.**
> ثم اقرأ `Agent.md` لمعرفة الحالة الراهنة وآخر مهمة منفذة.

---

## 1. نظرة عامة سريعة

**منارة** نظام سطح مكتب لإدارة المدارس، يستهدف مديري المدارس والسكرتاريا والإداريين.
يعالج: سجلات الطلاب، الحضور اليومي، الدرجات الأكاديمية، إدارة المعلمين، الجداول الدراسية،
والشؤون المالية.

### الملفات المرجعية الثلاثة الملزمة

| الملف | الدور |
|---|---|
| [`manara_stitch_prompt.md`](manara_stitch_prompt.md) | نظام التصميم الكامل: ألوان، خطوط، مسافات، مكونات، توصيف الشاشات |
| [`UI/`](UI/) | صور التصاميم الفعلية (المصدر البصري النهائي والملزم) — 11 شاشة |
| [`Agent.md`](Agent.md) | الخطة الحية: حالة المراحل، المهام، القرارات |

### شاشات مجلد UI/ (للرجوع السريع)

| المجلد | الشاشة |
|---|---|
| `UI/_1/` | لوحة التحكم (Dashboard) |
| `UI/_2/` | قائمة الطلاب |
| `UI/_3/` | رصد الدرجات |
| `UI/_4/` | تسجيل الحضور والغياب |
| `UI/_5/` | ملف الطالب (Profile) |
| `UI/_6/` | الشؤون المالية — الرسوم المدرسية |
| `UI/_7/` | إدارة المعلمين |
| `UI/_8/` | الجدول الدراسي |
| `UI/_9/` | مركز التقارير |
| `UI/_10/` | إدارة المستخدمين (ضمن الإعدادات) |
| `UI/_11/` | إعدادات المدرسة والحصص |

---

## 2. بنية الحل (Solution Structure)

الحل يتكون من **أربعة مشاريع** داخل Solution واحد، بنية MVVM نظيفة:

```
ManaraApp.slnx
│
├── Manara.UI/                      ← مشروع WPF (.NET 10, Windows)
│   ├── App.xaml / App.xaml.cs
│   ├── Views/
│   │   ├── Login/
│   │   │   └── LoginView.xaml
│   │   ├── Shell/
│   │   │   └── ShellView.xaml      ← الهيكل الرئيسي (sidebar + topbar + content)
│   │   ├── Dashboard/
│   │   ├── Students/
│   │   │   ├── StudentListView.xaml
│   │   │   └── StudentProfileView.xaml
│   │   ├── Attendance/
│   │   ├── Grades/
│   │   ├── Teachers/
│   │   ├── Schedule/
│   │   ├── Finance/
│   │   ├── Reports/
│   │   └── Settings/
│   │       ├── SchoolSettingsView.xaml
│   │       └── UserManagementView.xaml
│   ├── ViewModels/
│   │   ├── Base/
│   │   │   ├── ViewModelBase.cs    ← INotifyPropertyChanged
│   │   │   └── RelayCommand.cs
│   │   ├── LoginViewModel.cs
│   │   ├── ShellViewModel.cs
│   │   ├── Dashboard/
│   │   ├── Students/
│   │   ├── Attendance/
│   │   ├── Grades/
│   │   ├── Teachers/
│   │   ├── Schedule/
│   │   ├── Finance/
│   │   ├── Reports/
│   │   └── Settings/
│   ├── Resources/
│   │   ├── Colors.xaml             ← كل الألوان كـ SolidColorBrush
│   │   ├── Typography.xaml         ← TextBlock styles لكل مستوى نصي
│   │   ├── Buttons.xaml            ← Primary / Secondary / Danger / Ghost / Icon
│   │   ├── Inputs.xaml             ← TextBox / ComboBox / DatePicker / SearchBox
│   │   ├── Cards.xaml              ← Standard card + KPI card styles
│   │   ├── Badges.xaml             ← كل أنواع الشارات/البادجات
│   │   ├── DataGrid.xaml           ← DataGrid style المخصص
│   │   └── Fonts/                  ← ملفات Tajawal .ttf
│   ├── Controls/                   ← UserControls مخصصة قابلة لإعادة الاستخدام
│   ├── Converters/                 ← IValueConverter implementations
│   └── Navigation/
│       └── NavigationService.cs
│
├── Manara.Domain/                  ← Class Library — كيانات نقية، لا مراجع خارجية
│   ├── Entities/                   ← الكيانات (انظر قسم قاعدة البيانات)
│   └── Enums/
│       ├── AttendanceStatus.cs
│       ├── StudentStatus.cs
│       ├── PaymentStatus.cs
│       ├── TeacherStatus.cs
│       └── UserRole.cs
│
├── Manara.Data/                    ← Class Library — EF Core + SQL Server
│   ├── ManaraDbContext.cs
│   ├── Migrations/
│   ├── Repositories/
│   │   ├── Interfaces/
│   │   └── Implementations/
│   └── Seed/
│       └── DbInitializer.cs       ← البيانات الأولية (seed data)
│
└── Manara.Services/                ← Class Library — منطق الأعمال
    ├── Interfaces/
    └── Implementations/
```

---

## 3. معايير الكود

### تسمية الملفات والفئات

| العنصر | الأسلوب | مثال |
|---|---|---|
| الفئات (Classes) | PascalCase | `StudentListViewModel` |
| الواجهات (Interfaces) | PascalCase + I | `IStudentRepository` |
| المتغيرات المحلية | camelCase | `studentName` |
| الحقول الخاصة | _camelCase | `_studentService` |
| الخصائص (Properties) | PascalCase | `SelectedStudent` |
| الأوامر (Commands) | PascalCase + Command | `SaveAttendanceCommand` |
| ملفات XAML | PascalCase + View/ViewModel | `StudentListView.xaml` |
| ملفات Resources | PascalCase | `Colors.xaml` |

### قواعد MVVM الصارمة

- **لا منطق أعمال في code-behind** — ملفات `.xaml.cs` تحتوي على `InitializeComponent()` فقط وما يستلزم WPF إلزامياً (مثل التنقل بين صفحات).
- كل تفاعل مستخدم يمر عبر `ICommand` و Data Binding.
- الـ ViewModels لا تعرف Manara.Data مباشرة — تتواصل عبر واجهات Services فقط.
- الـ Services لا تعرف ViewModels أو WPF types.

### التعليقات والتوثيق

- **أسماء الفئات والمتغيرات والخصائص**: بالإنجليزية دائماً (PascalCase/camelCase).
- **التعليقات التوضيحية داخل الكود**: بالعربية عند الحاجة لتوضيح سلوك غير بديهي.
- لا تعليقات تصف ما يفعله الكود الواضح؛ التعليق فقط للـ "لماذا" غير الواضح.
- لا XML doc comments (///) على الدوال العادية.

### حقن التبعيات (Dependency Injection)

- استخدام `Microsoft.Extensions.DependencyInjection` (أو ما يعادله).
- كل Service و Repository مُسجَّل في `App.xaml.cs` عند بدء التطبيق.
- الـ ViewModels تُحقن عبر Constructor Injection.

---

## 4. معايير الواجهات (UI Standards)

### القاعدة الأولى: التصاميم في `UI/` هي المرجع البصري النهائي

كل شاشة يجب مقارنتها بصورتها في `UI/` قبل اعتبارها مكتملة. الصور تكشف تفاصيل
لا يذكرها النص: نسب الأعمدة، أحجام الأيقونات، محاذاة العناصر الدقيقة.

### نظام الألوان — ResourceDictionary واحد (`Colors.xaml`)

```xml
<!-- استخدم هذه المفاتيح حرفياً في كل مكان -->
<Color x:Key="PageBgColor">#F5F4F0</Color>
<Color x:Key="SurfaceColor">#FFFFFF</Color>
<Color x:Key="PrimaryColor">#185FA5</Color>
<Color x:Key="PrimaryLightColor">#E6F1FB</Color>
<Color x:Key="SuccessColor">#0F6E56</Color>
<Color x:Key="SuccessLightColor">#E1F5EE</Color>
<Color x:Key="WarningColor">#C07A0E</Color>
<Color x:Key="WarningLightColor">#FDF3E3</Color>
<Color x:Key="DangerColor">#C04030</Color>
<Color x:Key="DangerLightColor">#FAECE7</Color>
<Color x:Key="PurpleColor">#534AB7</Color>
<Color x:Key="PurpleLightColor">#EEEDFE</Color>
<Color x:Key="TextPrimaryColor">#1E1E1C</Color>
<Color x:Key="TextSecondaryColor">#6A6A62</Color>
<Color x:Key="TextTertiaryColor">#A8A8A0</Color>
<Color x:Key="BorderDefaultColor">#E5E4DE</Color>
<Color x:Key="BorderFocusColor">#185FA5</Color>
<Color x:Key="TableHeaderBgColor">#F9F8F5</Color>
```

### الخط — Tajawal

- خط **Tajawal** الوحيد في كل مكان (أرقام، تسميات، عناوين، مدخلات).
- يُعرَّف كـ `FontFamily` افتراضي في `App.xaml` على مستوى التطبيق.
- ملفات الخط (.ttf) توضع داخل `Manara.UI/Resources/Fonts/`.
- تحميل الخط في `App.xaml` عبر: `<FontFamily x:Key="TajawalFont">./Resources/Fonts/Tajawal/#Tajawal</FontFamily>`

### مستويات الخط (من `Typography.xaml`)

| المفتاح | الحجم | الوزن | الاستخدام |
|---|---|---|---|
| `PageTitleStyle` | 22px | 700 | عنوان الشريط العلوي |
| `SectionHeaderStyle` | 17px | 500 | عناوين البطاقات |
| `CardTitleStyle` | 15px | 500 | عناوين الأقسام الفرعية |
| `BodyStyle` | 14px | 400 | نصوص الجداول، تسميات النماذج |
| `TableHeaderStyle` | 12px | 500 | رؤوس أعمدة الجداول |
| `BadgeStyle` | 11px | 500 | الشارات والعلامات |
| `KpiNumberStyle` | 32px | 700 | أرقام مؤشرات KPI |
| `SubKpiStyle` | 12px | 400 | النصوص الثانوية للـ KPI |

### الهيكل العام (Shell Layout)

```
┌──────────────────────────────────────────────────────────┐
│  [شريط جانبي 230px، أبيض، حد يمين 0.5px]               │
│  ┌──────────┐  ┌─────────────────────────────────────┐  │
│  │ شعار +   │  │ شريط علوي 56px (أبيض، حد أسفل)     │  │
│  │ اسم      │  │ يمين: عنوان الصفحة (22px/700)       │  │
│  │ المدرسة  │  │ يسار: أزرار CTA + جرس الإشعارات    │  │
│  │──────────│  ├─────────────────────────────────────┤  │
│  │ 8 عناصر  │  │ منطقة المحتوى (#F5F4F0، 24px هوامش) │  │
│  │ تنقل     │  │                                     │  │
│  │──────────│  │                                     │  │
│  │ إعدادات  │  │                                     │  │
│  │ خروج     │  │                                     │  │
│  └──────────┘  └─────────────────────────────────────┘  │
└──────────────────────────────────────────────────────────┘
```

### عناصر التنقل الثمانية (بالترتيب)

1. لوحة القيادة
2. الطلاب
3. الحضور والغياب
4. الدرجات
5. المعلمون
6. الجدول الدراسي
7. المالية
8. التقارير

في أسفل الشريط: **الإعدادات** + **تسجيل الخروج**

### حالة العنصر النشط في الشريط الجانبي

- خلفية: `PrimaryLightColor` (#E6F1FB)
- لون النص والأيقونة: `PrimaryColor` (#185FA5)
- حد يمين (الجانب الأقرب للمحتوى): 3px صلب `PrimaryColor`

### قواعد الواجهات الإلزامية

- `FlowDirection="RightToLeft"` على Window/Application بالكامل.
- **لا نصوص إنجليزية** في أي واجهة مستخدم نهائية (حتى الأرقام في الجداول عربية).
- **لا Box Shadows** — العمق عبر التباين اللوني فقط.
- **لا Gradients** — ألوان صلبة فقط.
- الحد الافتراضي لكل البطاقات: `0.5px BorderDefaultColor`.
- `BorderRadius` للبطاقات: 10px. للأزرار والمدخلات: 6px. للمودالات: 14px.
- الصف في الجداول: 48px (أو 52px إذا احتوى نصاً ثانوياً).
- رؤوس الجداول: `TableHeaderBgColor` خلفية، `BorderDefaultColor` حد أسفل.

### قائمة المحظورات (من ملف التصميم)

- لا شريط جانبي داكن أو أي وضع مظلم.
- لا تدرجات لونية، لا خلفيات زخرفية.
- لا أزرار FAB عائمة.
- لا شريط تنقل سفلي.
- لا Toast Notifications فوق المحتوى (استخدم تنبيهات مضمنة).
- لا قوائم Hamburger.
- لا صور بطولية أو بنرات تسويقية.

---

## 5. معايير قاعدة البيانات

### أسماء الجداول والأعمدة

- جميع الأسماء بالإنجليزية PascalCase.
- أسماء وصفية تعبّر عن المعنى (لا اختصارات غامضة).
- كل تعديل على المخطط عبر Migration موثقة — **لا تعديل مباشر على قاعدة بيانات قائمة**.

### الحقول الإلزامية في كل جدول

```
Id          INT IDENTITY PRIMARY KEY
CreatedAt   DATETIME2   NOT NULL DEFAULT GETDATE()
UpdatedAt   DATETIME2   NOT NULL DEFAULT GETDATE()
```

### العلاقات

- علاقات One-to-Many: Foreign Key في جدول الـ Many.
- علاقات Many-to-Many: جدول وسيط بإعطائه اسماً وصفياً (مثال: `TeacherSubjectClasses`).
- كل FK يحتوي على `ON DELETE` behavior محدداً (Restrict أو Cascade — لا NOACTION الضمني).

### ترقيم الطلاب والمعلمين

- الطلاب: `STU-{year}-{4digits}` (مثال: `STU-2024-0145`) — يُولَّد في الكود، لا في DB.
- المعلمون: `TCH-{year}-{3digits}` (مثال: `TCH-2023-044`).

### Migrations

- اسم كل Migration وصفي ويبدأ بالمرحلة، مثال: `Phase0_InitialSchema`.
- Migration أول تبني كل الجداول المصممة في المرحلة 0.

---

## 6. بروتوكول العمل بين الوكلاء

### القاعدة الأساسية

**`Agent.md` هو المصدر الوحيد للحقيقة لحالة المشروع.** لا تعتمد على ذاكرة المحادثة
أو ملخصات خارجية أو افتراضات. الكود الموجود على disk هو الحالة الفعلية؛
`Agent.md` هو خريطة الطريق.

### عند بدء أي محادثة جديدة — ثلاث خطوات إلزامية

1. اقرأ `PROJECT_GUIDELINES.md` كاملاً (هذا الملف).
2. اقرأ `Agent.md` كاملاً لمعرفة آخر حالة وآخر مهمة منفذة.
3. ابدأ من **أول مهمة غير مكتملة** في المرحلة الحالية — لا من بداية المرحلة.

### عند إكمال أي مهمة فرعية — قبل الانتقال للتالية

حدّث حالتها في `Agent.md` **فوراً** بما يلي:
- تغيير رمز الحالة إلى `✅ مكتملة`
- إضافة تاريخ الإكمال
- ملاحظة قصيرة عن أي قرار تنفيذي يجب أن يعرفه الوكيل التالي

### عند إكمال مرحلة كاملة

1. غيّر حالة المرحلة في جدول الملخص العام إلى `✅ مكتملة` مع التاريخ.
2. اكتب التفصيل التنفيذي الكامل للمرحلة التالية في `Agent.md` قبل البدء بها.
3. **مبدأ التفصيل المتأخر**: التفصيل يُكتب مرحلة بمرحلة — قرارات المراحل السابقة
   تؤثر على تفاصيل اللاحقة، لذا لا تُفصَّل المراحل البعيدة مسبقاً.

### عند أي انحراف عن الخطة

سجّل القرار **بنفس لحظة اتخاذه** في قسم `## قرارات وتغييرات` داخل `Agent.md`.
لا تنتظر نهاية الجلسة. يشمل ذلك:
- تغيير في تصميم قاعدة البيانات
- تغيير في بنية المجلدات
- إلغاء أو إضافة وظيفة
- اختيار مكتبة طرف ثالث
- أي قرار تنفيذي غير بديهي

### دليل رموز الحالة (استخدم هذه الرموز حرفياً)

| الرمز | المعنى |
|---|---|
| `⬜ لم تبدأ` | المهمة/المرحلة لم تبدأ بعد |
| `🔄 قيد التنفيذ` | يعمل عليها الوكيل الحالي |
| `✅ مكتملة` | منجزة ومتحقق منها |
| `⏸️ مؤجلة` | متوقفة بقرار واعٍ مع سبب |

---

## 7. القيود التقنية الثابتة (للتذكير)

| القيد | القيمة |
|---|---|
| اللغة | C# (.NET 10) |
| إطار الواجهة | WPF |
| قاعدة البيانات | SQL Server (LocalDB للتطوير) |
| ORM | Entity Framework Core |
| البنية المعمارية | MVVM |
| اتجاه الواجهة | RTL (عربي بالكامل) |
| الخط | Tajawal فقط |
| الحد الأدنى للدقة | 1280×800 |
| الفلسفة | بساطة مطلقة، وظائف فعلية مستخدمة فقط |

---

*آخر تحديث لهذا الملف: 2026-06-14 (مرحلة التأسيس)*

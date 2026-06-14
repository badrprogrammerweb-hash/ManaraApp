# Manara — UI Design Prompt for Google Stitch
# نظام منارة لإدارة المدارس — برومبت التصميم

---

## APPLICATION OVERVIEW

Design a professional Windows desktop application called **"منارة" (Manara)** — an Arabic school
management system for school principals, secretaries, and administrative staff. The app handles
student records, daily attendance, academic grades, teacher management, class schedules, and fees.
This is a serious administrative tool, not a consumer app. Clarity and efficiency are paramount.

---

## CRITICAL CONSTRAINTS — READ FIRST

- **RTL LAYOUT ONLY**: Full right-to-left interface. Sidebar on the LEFT. All text aligns RIGHT.
  Navigation flows right-to-left. Inputs are right-aligned. This is non-negotiable.
- **ARABIC TEXT THROUGHOUT**: All labels, buttons, table headers, placeholders, and content
  must be in Arabic. Use realistic Arabic placeholder data (Arabic names, Arabic labels).
- **FONT**: Tajawal (Google Fonts) for all text — numbers, labels, headings, inputs.
- **PLATFORM**: Desktop (1280×800 minimum). Not mobile. Not tablet. No bottom nav bars.
- **STYLE**: Clean government-grade enterprise UI. Zero decoration. Zero gradients.
  Zero dark panels. White cards on a warm off-white page. Professional and trustworthy.

---

## DESIGN SYSTEM

### Color Palette

| Role                    | Hex       | Usage                                      |
|-------------------------|-----------|--------------------------------------------|
| Page background         | #F5F4F0   | App canvas behind all cards                |
| Surface / Card          | #FFFFFF   | All cards, sidebar, modals                 |
| Sidebar background      | #FFFFFF   | Same white as cards                        |
| Primary action (blue)   | #185FA5   | Primary buttons, active nav, links         |
| Primary light bg        | #E6F1FB   | Active nav item bg, info badges            |
| Success (teal)          | #0F6E56   | Present/active/paid status                 |
| Success light bg        | #E1F5EE   | Present badges, success states             |
| Warning (amber)         | #C07A0E   | Late arrivals, pending payments            |
| Warning light bg        | #FDF3E3   | Late badges, warning backgrounds           |
| Danger (coral)          | #C04030   | Absent, unpaid, alerts                     |
| Danger light bg         | #FAECE7   | Absent badges, error states                |
| Purple (grades)         | #534AB7   | Academic grades module accent              |
| Purple light bg         | #EEEDFE   | Grade module badges                        |
| Text primary            | #1E1E1C   | All main content text                      |
| Text secondary          | #6A6A62   | Captions, labels, secondary info           |
| Text tertiary           | #A8A8A0   | Placeholders, disabled text                |
| Border default          | #E5E4DE   | All card borders, table dividers (0.5px)   |
| Border focus            | #185FA5   | Input focus state (1.5px)                  |

### Typography — Tajawal

| Level           | Size  | Weight | Usage                                    |
|-----------------|-------|--------|------------------------------------------|
| Page Title      | 22px  | 700    | Top bar page heading                     |
| Section Header  | 17px  | 500    | Card titles, section labels              |
| Card Title      | 15px  | 500    | Sub-section headers                      |
| Body            | 14px  | 400    | Paragraphs, table cells, form labels     |
| Table Header    | 12px  | 500    | Column headers (uppercase-equivalent)    |
| Badge / Caption | 11px  | 500    | Pills, tags, small labels                |
| KPI Number      | 32px  | 700    | Dashboard metric numbers                 |
| Sub-KPI         | 12px  | 400    | KPI supporting text                      |

### Spacing
Base unit: 4px.
Common values: 8px (tight), 12px (compact), 16px (default), 20px (medium), 24px (section), 32px (page padding).

### Border Radius
- Small components (badges, inputs, buttons): 6px
- Cards and panels: 10px
- Large modals: 14px
- Avatars and dot indicators: 50%

### Elevation
**No box shadows.** Depth achieved through:
- Background contrast (card #FFF on page #F5F4F0)
- 0.5px border #E5E4DE on all cards
- Slight background tint for table headers (#F9F8F5)

---

## LAYOUT SHELL — APPLIES TO ALL SCREENS

```
┌─────────────────────────────────────────────────────────────────┐
│  [SIDEBAR 230px]  │  [TOP BAR — full width, 56px tall]          │
│                   ├────────────────────────────────────────────  │
│  Logo + nav +     │  [CONTENT AREA — #F5F4F0, 24px padding]     │
│  user profile     │                                              │
│                   │                                              │
└─────────────────────────────────────────────────────────────────┘
```

### Sidebar (230px, white, right border 0.5px #E5E4DE)

**Top section** — school identity (52px tall):
- School emblem/logo circle (32px) on the RIGHT side
- School name "مدرسة الأمل الابتدائية" — 13px/500, truncated if long
- Thin divider line below

**Navigation items** — 8 items, each 44px tall:
- Layout: icon (20px outline style) + Arabic label, 14px/400
- Item padding: 14px right, 14px left
- Icon and label on the SAME ROW, icon to the RIGHT of the label (RTL)
- **Active state**: #E6F1FB background, #185FA5 text and icon, 3px RIGHT-side border in #185FA5
- **Hover state**: #F5F4F0 background
- **Default state**: #6A6A62 icon and text

Navigation items in order:
1. لوحة التحكم — grid icon ← **SHOW AS ACTIVE on dashboard screen**
2. الطلاب — users icon
3. الحضور والغياب — calendar-check icon
4. الدرجات والنتائج — certificate icon
5. المعلمون — person-chalkboard icon
6. الجدول الدراسي — table icon
7. الشؤون المالية — banknote icon
8. التقارير — chart-bar icon

**Bottom section** — user profile:
- Avatar: 32px circle, initials "أز" in blue (#185FA5) on light blue (#E6F1FB) background
- Name: "أحمد الزهراني" — 13px/500
- Role badge: "مدير المدرسة" — 11px, secondary color
- Settings gear icon to the left of the avatar row

### Top Bar (56px, white, bottom border 0.5px #E5E4DE)
- RIGHT side: Page title (22px/700) with breadcrumb below (12px, secondary)
- LEFT side: Primary CTA button + optional secondary button + notification bell icon (with red dot if count > 0)
- 24px horizontal padding

---

## SCREEN 1 — DASHBOARD (لوحة التحكم)

**Breadcrumb**: الرئيسية
**No CTA buttons** on this screen's top bar.
**Notification bell**: shows red dot badge "3"

### Row 1 — KPI Cards (4 equal cards, 16px gap)

Each card: white, 10px radius, 0.5px border, 16px padding, 3px LEFT-side accent border (colored).
Card inner layout (RTL): metric label top-right (12px/400, secondary), large number below (32px/700),
sub-label below number (12px/400, secondary). Small icon top-left (24px, colored, matching accent).

Card 1 — Blue accent (#185FA5), left border #185FA5:
- Label: "إجمالي الطلاب"
- Number: **847**
- Sub-label: "↑ 12 طالب منذ الشهر الماضي"
- Icon: users

Card 2 — Teal accent (#0F6E56), left border #0F6E56:
- Label: "نسبة الحضور اليوم"
- Number: **94.2%**
- Sub-label: "798 حاضر من 847 طالب"
- Icon: calendar-check

Card 3 — Amber accent (#C07A0E), left border #C07A0E:
- Label: "رسوم غير مدفوعة"
- Number: **23 طالباً**
- Sub-label: "47,500 ريال متأخرة"
- Icon: banknote

Card 4 — Coral accent (#C04030), left border #C04030:
- Label: "غائبون اليوم"
- Number: **49 طالباً**
- Sub-label: "18 غياب مبرر · 31 غير مبرر"
- Icon: person-x

### Row 2 — Two columns (58% left + 40% right, 16px gap)

**Left card — "الحضور الأسبوعي" (weekly attendance chart)**:
- Card title: "الحضور الأسبوعي" (17px/500), caption "الأسبوع الحالي" (12px, secondary) next to it
- Simple vertical bar chart, 5 bars for days: الأحد، الاثنين، الثلاثاء، الأربعاء، الخميس
- Bars: #185FA5 fill, rounded top corners, 40px wide each
- Heights (sample): 96%, 93%, 98%, 91%, 94%
- Percentage label above each bar (12px, primary)
- Day label below each bar (12px, secondary)
- Horizontal baseline, no other gridlines
- Y-axis: just 75% and 100% labels on right side

**Right card — "غيابات اليوم" (today's absences)**:
- Card title: "غيابات اليوم" + "49 غائباً" as a coral badge (11px/500)
- List of 5 students, each row 40px:
  - Student initial avatar (28px circle, warm gray bg, 12px initials)
  - Student name (14px/500) to the LEFT of avatar (RTL)
  - Class badge "5/أ" (pill, gray bg, 11px) far LEFT
  - Status badge: "غياب" (coral, 11px) or "تأخر" (amber, 11px)
  - Thin 0.5px divider between rows
- Sample students: محمد السالم، نورة العمر، عبدالله الخالد، ريم المطيري، خالد الدوسري
- "عرض كل الغيابات ←" link at bottom (13px, blue)

### Row 3 — Two columns (40% left + 58% right, 16px gap)

**Left card — "آخر المدفوعات"**:
- Card title: "آخر المدفوعات"
- 5 payment rows, each 40px:
  - Student name (14px/500) + class below (12px, secondary)
  - Amount in teal "500 ريال" (14px/500) — left-aligned
  - Time "منذ ساعتين" (11px, secondary) below amount
  - Thin dividers between rows
- "عرض كل المدفوعات ←" link at bottom

**Right card — "إشعارات سريعة"**:
- Card title: "إشعارات سريعة" + notification count badge
- 4 notification rows, each ~48px:
  - Colored dot (8px circle) on the RIGHT: blue/amber/coral based on type
  - Notification message (13px/400, primary) — main text
  - Timestamp (11px, secondary, left-aligned): "اليوم 9:15 ص"
- Sample notifications:
  - 🔵 "تم تسجيل 3 طلاب جدد في الصف الأول الابتدائي"
  - 🟠 "لم يُرصد حضور الصف الخامس أ حتى الآن"
  - 🔴 "47,500 ريال رسوم متأخرة لم تُسدَّد"
  - 🔵 "اكتمل رصد درجات الفصل الدراسي الأول للصف الثالث"

---

## SCREEN 2 — STUDENT LIST (قائمة الطلاب)

**Top bar**: Title "الطلاب" | CTA: "+ تسجيل طالب جديد" (primary blue) + "تصدير" (outlined secondary)

### Filter Bar (white card, 48px tall, full width, below top bar)
Right to left:
- Search input (300px): magnifying glass icon inside on RIGHT, placeholder "ابحث باسم الطالب أو رقمه..."
- Divider
- Dropdown: "جميع الصفوف ▾"
- Dropdown: "جميع الفصول ▾"
- Dropdown: "الحالة ▾"
- Results text left-aligned: "847 طالب"

### Data Table (white card, full width)

**Table header row** (#F9F8F5 bg, 44px tall, 0.5px bottom border):
- Columns (RIGHT to LEFT): # | اسم الطالب | الصف والفصل | ولي الأمر | الجوال | الحالة | إجراءات

**Table rows** (48px each, 0.5px bottom border, hover #F9F8F5):

Column details:
- **#**: Row number, 11px, secondary color, centered
- **اسم الطالب**: 
  - Colored avatar circle (32px, initials, one of 4-5 colors rotating)
  - Name 14px/500 to the LEFT of avatar
  - Student ID below name "2024-00145" in 11px secondary
- **الصف والفصل**: "الصف الخامس" in 13px + pill badge "5/أ" in gray
- **ولي الأمر**: Parent name, 13px, secondary
- **الجوال**: Phone in LTR direction (numbers), 13px, secondary, "05xxxxxxxx"
- **الحالة**: Pill badge only — "نشط" (teal bg/text) or "منسحب" (gray)
- **إجراءات**: Three icon buttons: eye (view), pencil (edit), dots (more). 24px each, secondary color.

Show 10 data rows with realistic Arabic names. Pagination at bottom.

Sample student names: محمد عبدالله السالم، نورة أحمد العمر، عبدالرحمن خالد الخالد، ريم سعد المطيري، فيصل عمر الدوسري، هند محمد النجار، بدر علي العتيبي، لمى يوسف الشمري، تركي حسن الغامدي، منى سليمان الزهراني

---

## SCREEN 3 — DAILY ATTENDANCE (تسجيل الحضور اليومي)

**Top bar**: Title "الحضور والغياب" | Sub: "الأربعاء، 11 ديسمبر 2024"

### Control Bar (white card, full width, 56px)
Right to left:
- Date picker button: "الأربعاء 11/12/2024" with calendar icon — outlined, 36px tall
- Class dropdown: "الصف الخامس أ — 28 طالباً ▾"
- Left-aligned: summary chips: "حاضر 24" (teal) | "غائب 2" (coral) | "متأخر 1" (amber) | "لم يُسجَّل 1" (gray)
- Far left: "حفظ الحضور" primary button — disabled until all recorded

### Attendance Table (white card)

**Header** (#F9F8F5, 40px): # | اسم الطالب | الحضور | ملاحظة غياب

**Student rows** (52px each):
- **#**: Number (11px secondary)
- **اسم الطالب**: Avatar (28px) + name (14px/500)
- **الحضور**: Three segmented toggle buttons inline:
  - "حاضر" — when active: #E1F5EE bg + #0F6E56 text + checkmark icon
  - "غائب" — when active: #FAECE7 bg + #C04030 text + x icon
  - "متأخر" — when active: #FDF3E3 bg + #C07A0E text + clock icon
  - Inactive state: #F5F4F0 bg + secondary text, all same size (72px × 30px each, 6px radius, gap 4px)
- **ملاحظة**: Small text input (placeholder "سبب الغياب..."), visible only when "غائب" or "متأخر" selected

Show mixed states in the preview:
- Rows 1-5: "حاضر" active (green)
- Row 6: "غائب" active (coral) with note "مرض"
- Row 7: "متأخر" active (amber)
- Row 8: default (none selected yet, all buttons neutral)
- Rows 9-15: "حاضر" active

**Footer row** (sticky, 44px, #F9F8F5 bg): "الإجمالي: 28 طالباً | حاضر: 24 | غائب: 2 | متأخر: 1 | لم يُسجَّل: 1"

---

## SCREEN 4 — GRADE ENTRY (رصد الدرجات)

**Top bar**: Title "الدرجات والنتائج"

### Filter/Context Bar (white card, 56px, full width)
Right to left:
- "الفصل الدراسي الثاني" dropdown
- Separator "/"
- "الصف الخامس" dropdown
- "5/أ" dropdown
- "الرياضيات" dropdown
- "الاختبار الفصلي" dropdown
- Badge: "الدرجة الكاملة: 100"
- Left: "حفظ الدرجات" primary button

### Grade Table (white card)

**Header** (40px, #F9F8F5): # | اسم الطالب | الدرجة (من 100) | التقدير | الملاحظة

**Student rows** (48px each):
- **#**: Sequential number
- **اسم الطالب**: Avatar + name
- **الدرجة**: Number input — centered, 80px wide, 36px tall, 6px radius.
  On focus: blue border. Contains the grade number. Placeholder "—"
- **التقدير** (auto-calculated grade badge):
  - 90–100: "ممتاز" — #EAF3DE bg + #3B6D11 text
  - 80–89: "جيد جداً" — #E6F1FB bg + #185FA5 text
  - 70–79: "جيد" — #EEEDFE bg + #534AB7 text
  - 60–69: "مقبول" — #FDF3E3 bg + #C07A0E text
  - Below 60: "ضعيف" — #FAECE7 bg + #C04030 text
  - Empty if no grade entered
- **الملاحظة**: Small text input, optional

Show a mix of entered and empty grades (rows 1-8 filled, 9-15 empty).

**Statistics footer row** (44px, #F9F8F5): 
"متوسط الفصل: **78.4** | الأعلى: **98** | الأدنى: **52** | لم تُرصد درجاتهم: **7 طلاب**"

---

## SCREEN 5 — STUDENT PROFILE (ملف الطالب)

**Top bar**: Title "ملف الطالب" | Breadcrumb: الطلاب ← محمد عبدالله السالم
**Action buttons**: "تعديل البيانات" (outlined) | "طباعة الملف" (outlined)

### Profile Layout — Two columns (35% right + 63% left, 16px gap)

**Right column — identity card** (white card, centered content):
- Large avatar circle (72px): initials "مع" in blue
- Student name: "محمد عبدالله السالم" (20px/700)
- Class badge: "الصف الخامس أ" (14px, teal pill)
- Status badge: "نشط" (green pill)
- Divider
- Info rows (each 36px):
  - رقم الطالب: 2024-00145
  - تاريخ الميلاد: 15 / 03 / 2014
  - الجنسية: سعودي
  - تاريخ التسجيل: 01 / 09 / 2024
- Divider
- Parent section title: "ولي الأمر"
  - الاسم: عبدالله سعد السالم
  - الجوال: 0501234567 (LTR number)
  - صلة القرابة: الأب

**Left column — tabs + content**:

**Tab bar** (3 tabs): الأكاديمي | الحضور | المالي
Active tab: blue underline, primary text. Show "الأكاديمي" as active.

**Academic tab content**:
- Mini grade summary: current term averages by subject in a simple table
  - المادة | الدرجة | التقدير
  - الرياضيات | 88 | جيد جداً
  - اللغة العربية | 92 | ممتاز
  - العلوم | 75 | جيد
  - الاجتماعيات | 80 | جيد جداً
  - التربية الإسلامية | 95 | ممتاز
  - Overall average at bottom: "المعدل العام: 86.0 — جيد جداً"

---

## SCREEN 6 — FEES & FINANCIAL (الشؤون المالية)

**Top bar**: Title "الشؤون المالية" | Breadcrumb: الرسوم الدراسية
**Actions**: "+ تسجيل دفعة جديدة" (primary)

### Summary KPI row (3 cards):
- "إجمالي الرسوم المستحقة": **284,500 ريال** (blue)
- "المبالغ المحصلة": **237,000 ريال** (teal)
- "المتأخرات": **47,500 ريال** (coral)

### Student Fees Table (white card)

**Filter bar**: Search input | "جميع الصفوف ▾" | "حالة الدفع ▾" | "الفصل الدراسي ▾"

**Table header**: اسم الطالب | الصف | الرسوم المستحقة | المدفوع | المتبقي | الحالة | إجراءات

**Rows** (52px each):
- **اسم الطالب**: avatar + name (14px/500) + ID below (11px secondary)
- **الصف**: "الصف الخامس أ"
- **الرسوم المستحقة**: "12,000 ريال" (14px)
- **المدفوع**: "12,000 ريال" (teal, 14px/500) or partial "6,000 ريال" (amber)
- **المتبقي**: "—" if zero (secondary) or "6,000 ريال" (coral/700)
- **الحالة**: pill badge:
  - "مدفوع بالكامل" — teal
  - "مدفوع جزئياً" — amber
  - "لم يُدفع" — coral
- **إجراءات**: receipt icon (print) + add payment icon

---

## COMPONENT REFERENCE

### Buttons

**Primary**: #185FA5 bg, #FFFFFF text, Tajawal 14px/500, 36px height, 16px H-padding, 6px radius, no shadow. Hover: darken 8%.

**Secondary/Outlined**: #FFFFFF bg, 0.5px #185FA5 border, #185FA5 text. Same dimensions. Hover: #E6F1FB bg.

**Danger**: #C04030 bg, white text. Same dimensions.

**Ghost/Link**: No border, no bg. #185FA5 text. 13px. Hover: underline.

**Icon button**: 32px × 32px, 6px radius. Default: secondary icon. Hover: #F5F4F0 bg.

### Inputs

**Text input**: #FFFFFF bg, 0.5px #E5E4DE border, 36px height, 14px Tajawal, 12px padding, 6px radius, right-aligned text. Focus: 1.5px #185FA5 border. Placeholder: #A8A8A0. Error state: coral border + coral error message below.

**Dropdown/Select**: Same as text input with chevron icon on LEFT side.

**Date picker**: Same style, calendar icon on left.

**Search input**: Magnifying glass icon INSIDE on RIGHT side. Text flows right-to-left.

### Status Badges (Pills)

All badges: 5px radius, 4px V-padding, 10px H-padding, 11px/500 Tajawal.

| Label         | Background | Text Color |
|---------------|------------|------------|
| نشط           | #E1F5EE    | #0F6E56    |
| منسحب         | #F1EFE8    | #5F5E5A    |
| غائب          | #FAECE7    | #C04030    |
| متأخر         | #FDF3E3    | #C07A0E    |
| مدفوع بالكامل | #E1F5EE    | #0F6E56    |
| مدفوع جزئياً  | #FDF3E3    | #C07A0E    |
| لم يُدفع      | #FAECE7    | #C04030    |
| ممتاز         | #EAF3DE    | #3B6D11    |
| جيد جداً      | #E6F1FB    | #185FA5    |
| جيد           | #EEEDFE    | #534AB7    |
| مقبول         | #FDF3E3    | #C07A0E    |
| ضعيف          | #FAECE7    | #C04030    |

### Cards

**Standard data card**: #FFFFFF bg, 10px radius, 0.5px border #E5E4DE. No shadow. 16px padding. Card title: 17px/500, black. Optional secondary caption: 12px, secondary color.

**KPI metric card**: Same as above + 3px colored LEFT border accent.

### Data Tables

- Header row: #F9F8F5 bg, 12px/500, secondary text, 0.5px bottom border
- Data rows: 48px height (or 52px with sub-text), 0.5px bottom border, hover #F9F8F5
- Cell padding: 14px horizontal
- No vertical column borders (horizontal only)
- Alternating rows: NOT used (clean rows with hover only)

### Avatar Circles

- Sizes: 28px (list compact), 32px (table), 40px (card medium), 72px (profile large)
- Background: one of 5 colors rotating: #E6F1FB, #E1F5EE, #EEEDFE, #FAEEDA, #FAECE7
- Text: matching dark text from each color family
- Content: 2-letter Arabic initials

---

## WHAT NOT TO DESIGN — EXCLUSION LIST

- No dark sidebar or dark theme of any kind
- No color gradients, background patterns, or decorative illustrations
- No floating action buttons (FAB)
- No bottom navigation bars
- No card carousels or horizontal scrolling elements
- No toast notifications overlapping content (use inline alerts instead)
- No complex modal stacks (keep modals to one level maximum)
- No maps, social feeds, or media galleries
- No hamburger menu (sidebar is always visible on desktop)
- No hero images or marketing-style banners in the UI

---

## DESIGN INTENT SUMMARY

Manara should feel like the most trustworthy software a school administrator has ever used.
Every interaction is predictable. Every number is easy to read. Every action requires minimum clicks.
The aesthetic is closer to a well-designed government portal than a startup SaaS product.
When a user opens Manara at 7:30 AM to take attendance for 28 students, it should take under 90 seconds.
Design for that user, every screen, every day.

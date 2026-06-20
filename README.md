<div align="center">

# 📚 Najah Library — مكتبة النجاح

**A professional ASP.NET Core web platform for managing a stationery shop, services, appointments, and an admin dashboard.**

**منصّة ويب احترافية لإدارة متجر الأدوات المكتبية، الخدمات، المواعيد، ولوحة تحكم إدارية.**

[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?logo=dotnet&logoColor=white)](https://learn.microsoft.com/aspnet/core)
[![EF Core](https://img.shields.io/badge/EF%20Core-9.0-512BD4)](https://learn.microsoft.com/ef/core/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE.txt)

</div>

---

## 🌐 Language / اللغة

- [English](#-english)
- [العربية](#-العربية)

---

## 🇬🇧 English

### Overview
Najah Library is a full-stack ASP.NET Core MVC application for a Moroccan stationery & services business. It combines a public storefront (shop, blog, services, appointment booking, service requests) with a secure admin dashboard for managing users, products, services, appointments, and requests. The UI is fully RTL (Arabic) with interactive 3D and chart-driven analytics.

### ✨ Features
- 🛒 **Online shop** — products, categories, shopping cart, reviews
- 🗓️ **Appointments** — booking and management
- 🧾 **Service requests** — multi-step requests with file uploads and status history
- 📝 **Blog** — articles with categories
- 🔐 **Authentication & roles** — ASP.NET Core Identity (Admin / Employee / Client) with strong password policy and lockout
- 📊 **Admin dashboard** — KPIs, sales charts, top products, recent activity
- 🎨 **Modern UI** — Three.js 3D hero, GSAP ScrollTrigger animations, Chart.js, full RTL, responsive, `prefers-reduced-motion` aware
- 📧 **Email** — MailKit/MimeKit integration (SMTP)
- 🖼️ **Image processing** — SixLabors.ImageSharp
- 🪵 **Structured logging** — Serilog (console + rolling file)
- 🧱 **Clean architecture** — Repository + Unit of Work, FluentValidation, AutoMapper, EF Core migrations & data seeding

### 🧰 Tech Stack
| Layer | Technology |
|-------|-----------|
| Runtime | .NET 9 |
| Web | ASP.NET Core MVC + Razor (Runtime Compilation) |
| ORM / DB | Entity Framework Core 9 · SQL Server / LocalDB |
| Auth | ASP.NET Core Identity · JWT Bearer |
| Mapping / Validation | AutoMapper · FluentValidation |
| Logging | Serilog (Console + File) |
| Email / Images | MailKit · MimeKit · SixLabors.ImageSharp |
| Frontend | Three.js · GSAP ScrollTrigger · Chart.js · RTL CSS |
| Patterns | Repository · Unit of Work · DI |

### 🚀 Getting Started

**Prerequisites:** .NET 9 SDK · SQL Server or LocalDB · (optional) Visual Studio 2022 / VS Code

```bash
# 1. Clone
git clone https://github.com/Sdl40f/NajahLibrary.git
cd NajahLibrary/NajahLibrary

# 2. Configure the connection string in appsettings.json
#    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=NajahLibraryDb;Trusted_Connection=True;MultipleActiveResultSets=true"

# 3. Apply migrations (or let the app run db.Database.Migrate() on startup)
dotnet ef database update --project NajahLibrary

# 4. Run
dotnet run --project NajahLibrary
```

Then open `https://localhost:5001/`.

### 📁 Project Structure
```
NajahLibrary/
├── Controllers/          MVC + Admin + API controllers
├── Domain/
│   ├── Entities/         Product, Service, Appointment, Article, Client, …
│   └── Enums/            OrderStatus, PaymentStatus, RequestStatus, …
├── Data/
│   ├── AppDbContext.cs
│   ├── Configurations/   EF Core Fluent API configs
│   └── Seeds/            DataSeeder
├── Repositories/         IRepository + UnitOfWork
├── Services/             Business logic services
├── ViewModels/           View DTOs
├── Views/                Razor views (Home, Shop, Services, Blog, Admin, …)
├── Migrations/           EF Core migrations
└── wwwroot/              css / js / uploads
```

### 🔒 Security Notes
- **Default seed credentials are for development only.** `DataSeeder` creates demo accounts (admin / employee / client) with default passwords. **Change the admin password immediately after the first run**, and do not seed demo accounts in production.
- **No real secrets are committed.** Email/SMS credentials in `appsettings.json` are empty placeholders, and the connection string targets LocalDB. Provide real credentials via **User Secrets** (`dotnet user-secrets`), environment variables, or `appsettings.Local.json` (git-ignored) — never commit them.
- Identity enforces a strong password policy (length ≥ 8, digits, uppercase, non-alphanumeric) and account lockout after 5 failed attempts.
- This repository is **private**.

---

## 🇲🇦 العربية

### نظرة عامة
**مكتبة النجاح** تطبيق ويب متكامل مبني بـ ASP.NET Core MVC لإدارة متجر أدوات مكتبية وخدمات بالمغرب. يجمع بين واجهة عمومية (متجر، مدوّنة، خدمات، حجز مواعيد، طلبات خدمات) ولوحة تحكّم إدارية آمنة لإدارة المستخدمين والمنتجات والخدمات والمواعيد والطلبات. الواجهة بالكامل من اليمين لليسار (RTL) عربية، مع مشاهد ثلاثية الأبعاد ورسوم بيانية تفاعلية.

### ✨ المميزات
- 🛒 **متجر إلكتروني** — منتجات، فئات، سلة شراء، تقييمات
- 🗓️ **المواعيد** — حجز وإدارة
- 🧾 **طلبات الخدمات** — طلبات متعددة الخطوات مع رفع ملفات وتتبّع الحالة
- 📝 **مدوّنة** — مقالات بفئات
- 🔐 **مصادقة وأدوار** — ASP.NET Core Identity (مدير / موظف / عميل) بسياسة كلمات سر قوية وقفل الحساب
- 📊 **لوحة تحكّم** — مؤشرات أداء، رسوم مبيعات، أفضل المنتجات، آخر الأنشطة
- 🎨 **واجهة عصرية** — Three.js، أنيميشن GSAP ScrollTrigger، Chart.js، RTL كامل، متجاوبة، تدعم `prefers-reduced-motion`
- 📧 **البريد** — تكامل MailKit/MimeKit
- 🖼️ **معالجة الصور** — SixLabors.ImageSharp
- 🪵 **تسجيل منظّم** — Serilog (Console + ملف يومي)
- 🧱 **بنية نظيفة** — Repository + Unit of Work، FluentValidation، AutoMapper، Migrations وزرع بيانات

### 🧰 التقنيات
| الطبقة | التقنية |
|--------|---------|
| البيئة | .NET 9 |
| الويب | ASP.NET Core MVC + Razor |
| قاعدة البيانات | EF Core 9 · SQL Server / LocalDB |
| المصادقة | ASP.NET Core Identity · JWT |
| التحقق والتحويل | AutoMapper · FluentValidation |
| السجلّات | Serilog |
| البريد والصور | MailKit · MimeKit · ImageSharp |
| الواجهة | Three.js · GSAP · Chart.js · RTL |
| الأنماط | Repository · Unit of Work · DI |

### 🚀 التشغيل
**المتطلبات:** .NET 9 SDK · SQL Server أو LocalDB · (اختياري) Visual Studio 2022 / VS Code

```bash
# 1. استنساخ المشروع
git clone https://github.com/Sdl40f/NajahLibrary.git
cd NajahLibrary/NajahLibrary

# 2. ضبط connection string في appsettings.json

# 3. إنشاء قاعدة البيانات (أو اتركها تُنفَّذ تلقائياً عند التشغيل)
dotnet ef database update --project NajahLibrary

# 4. التشغيل
dotnet run --project NajahLibrary
```

ثم افتح `https://localhost:5001/`.

### 📁 بنية المشروع
انظر مخطّط البنية في القسم الإنجليزي أعلاه.

### 🔒 ملاحظات الأمان
- **كلمات السر المزروعة (seed) للتطوير فقط.** ملف `DataSeeder` ينشئ حسابات تجريبية (مدير/موظف/عميل) بكلمات سر افتراضية. **غيّر كلمة سر المدير فوراً بعد أول تشغيل**، ولا تزرع الحسابات التجريبية في الإنتاج.
- **لا توجد أسرار حقيقية في المستودع.** بيانات البريد/SMS في `appsettings.json` فارغة، وسلسلة الاتصال موجّهة لـ LocalDB. ضع البيانات الحقيقية عبر **User Secrets** أو متغيرات البيئة أو `appsettings.Local.json` (متجاهَل في git) — لا ترفعها أبداً.
- Identity يفرض سياسة كلمات سر قوية وقفل الحساب بعد 5 محاولات فاشلة.
- هذا المستودع **خاص (private)**.

---

<div align="center">

**License:** [MIT](LICENSE.txt) · Made with ❤️ for Najah Library

</div>

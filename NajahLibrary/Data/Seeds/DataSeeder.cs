using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartAdmin.Domain.Entities;
using SmartAdmin.Domain.Enums;

namespace SmartAdmin.Data.Seeds;

public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext db, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        await SeedRolesAsync(roleManager);
        await SeedUsersAsync(userManager, db);
        await SeedCategoriesAsync(db);
        await SeedServicesAsync(db);
        await SeedChaabiCashAsync(db);
        await SeedArticleCategoriesAsync(db);
        await SeedArticlesAsync(db);
        await SeedRequestsAsync(db);
        await SeedProductCategoriesAsync(db);
        await SeedProductsAsync(db);
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        string[] roles = [Roles.Admin, Roles.Employee, Roles.Client];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    private static async Task SeedUsersAsync(UserManager<ApplicationUser> userManager, AppDbContext db)
    {
        if (await userManager.Users.AnyAsync()) return;

        var admin = new ApplicationUser
        {
            UserName = "admin@najahlib.ma",
            Email = "admin@najahlib.ma",
            FirstName = "مدير",
            LastName = "النظام",
            City = "الرباط",
            PhoneNumber = "0600000001",
            EmailConfirmed = true,
            IsActive = true
        };
        await userManager.CreateAsync(admin, "Admin@123456");
        await userManager.AddToRoleAsync(admin, Roles.Admin);

        var emp = new ApplicationUser
        {
            UserName = "employe@najahlib.ma",
            Email = "employe@najahlib.ma",
            FirstName = "أحمد",
            LastName = "المنصوري",
            City = "الدار البيضاء",
            PhoneNumber = "0600000002",
            EmailConfirmed = true,
            IsActive = true
        };
        await userManager.CreateAsync(emp, "Employe@123456");
        await userManager.AddToRoleAsync(emp, Roles.Employee);
        db.Employees.Add(new Employee { UserId = emp.Id, Position = "موظف إداري", Department = "الخدمات الإدارية" });

        var clients = new[]
        {
            ("يوسف", "الإدريسي", "youssef@gmail.com", "0661234567", "مراكش"),
            ("فاطمة", "بنعلي", "fatima@gmail.com", "0672345678", "فاس"),
            ("محمد", "الزاهر", "mohammed@gmail.com", "0683456789", "طنجة"),
            ("خديجة", "الشريف", "khadija@gmail.com", "0694567890", "أكادير"),
            ("عمر", "بوزيد", "omar@gmail.com", "0605678901", "مكناس")
        };

        foreach (var (fn, ln, email, phone, city) in clients)
        {
            var u = new ApplicationUser
            {
                UserName = email, Email = email,
                FirstName = fn, LastName = ln,
                City = city, PhoneNumber = phone,
                EmailConfirmed = true, IsActive = true
            };
            await userManager.CreateAsync(u, "Client@123456");
            await userManager.AddToRoleAsync(u, Roles.Client);
            db.Clients.Add(new Client { UserId = u.Id });
        }

        await db.SaveChangesAsync();
    }

    private static async Task SeedCategoriesAsync(AppDbContext db)
    {
        if (await db.ServiceCategories.AnyAsync()) return;

        var cats = new List<ServiceCategory>
        {
            new() { NameAr = "التسجيل والدراسة", NameFr = "Inscription et Formation", IconClass = "fas fa-graduation-cap", ColorHex = "#C41E3A", SortOrder = 1 },
            new() { NameAr = "خدمات التشغيل", NameFr = "Services d'Emploi", IconClass = "fas fa-briefcase", ColorHex = "#006233", SortOrder = 2 },
            new() { NameAr = "الوثائق الإدارية", NameFr = "Documents Administratifs", IconClass = "fas fa-file-alt", ColorHex = "#C41E3A", SortOrder = 3 },
            new() { NameAr = "خدمات السيارات", NameFr = "Services Automobile", IconClass = "fas fa-car", ColorHex = "#006233", SortOrder = 4 },
            new() { NameAr = "خدمات الشركات", NameFr = "Services Entreprise", IconClass = "fas fa-building", ColorHex = "#C41E3A", SortOrder = 5 },
            new() { NameAr = "الخدمات الرقمية", NameFr = "Services Numériques", IconClass = "fas fa-laptop-code", ColorHex = "#006233", SortOrder = 6 },
            new() { NameAr = "خدمات الترجمة", NameFr = "Services de Traduction", IconClass = "fas fa-language", ColorHex = "#C41E3A", SortOrder = 7 },
            new() { NameAr = "التأشيرات والسفر", NameFr = "Visas et Voyage", IconClass = "fas fa-passport", ColorHex = "#006233", SortOrder = 8 }
        };
        db.ServiceCategories.AddRange(cats);
        await db.SaveChangesAsync();
    }

    private static async Task SeedServicesAsync(AppDbContext db)
    {
        if (await db.Services.AnyAsync()) return;

        var cats = await db.ServiceCategories.ToListAsync();
        int catId(string name) => cats.First(c => c.NameAr == name).Id;

        var services = new List<Service>
        {
            new() { CategoryId = catId("التسجيل والدراسة"), NameAr = "التسجيل في OFPPT", NameFr = "Inscription OFPPT", Price = 150, EstimatedDays = 5, RequiredDocumentsAr = "- نسخة من البطاقة الوطنية\n- شهادة الباكالوريا\n- صورة شمسية\n- ملف الترشيح" },
            new() { CategoryId = catId("التسجيل والدراسة"), NameAr = "التسجيل في الجامعات المغربية", NameFr = "Inscription Universités", Price = 200, EstimatedDays = 7 },
            new() { CategoryId = catId("التسجيل والدراسة"), NameAr = "التسجيل في مدارس التمريض", NameFr = "Inscription Écoles Infirmiers", Price = 180, EstimatedDays = 5, IsFeatured = true },
            new() { CategoryId = catId("خدمات التشغيل"), NameAr = "التسجيل في ANAPEC", NameFr = "Inscription ANAPEC", Price = 80, EstimatedDays = 2 },
            new() { CategoryId = catId("خدمات التشغيل"), NameAr = "إعداد السيرة الذاتية CV", NameFr = "Rédaction CV Professionnel", Price = 100, EstimatedDays = 1, IsFeatured = true },
            new() { CategoryId = catId("خدمات التشغيل"), NameAr = "كتابة رسالة التحفيز", NameFr = "Lettre de Motivation", Price = 80, EstimatedDays = 1 },
            new() { CategoryId = catId("الوثائق الإدارية"), NameAr = "طلب السجل العدلي", NameFr = "Casier Judiciaire", Price = 50, EstimatedDays = 3, IsFeatured = true },
            new() { CategoryId = catId("الوثائق الإدارية"), NameAr = "شهادة السكنى", NameFr = "Certificat de Résidence", Price = 40, EstimatedDays = 2 },
            new() { CategoryId = catId("الوثائق الإدارية"), NameAr = "عقد الازدياد", NameFr = "Acte de Naissance", Price = 40, EstimatedDays = 3 },
            new() { CategoryId = catId("الوثائق الإدارية"), NameAr = "طلب جواز السفر", NameFr = "Passeport Marocain", Price = 100, EstimatedDays = 21 },
            new() { CategoryId = catId("خدمات السيارات"), NameAr = "تحويل ملكية السيارة", NameFr = "Transfert de Propriété", Price = 300, EstimatedDays = 7 },
            new() { CategoryId = catId("خدمات السيارات"), NameAr = "البطاقة الرمادية", NameFr = "Carte Grise", Price = 200, EstimatedDays = 5 },
            new() { CategoryId = catId("خدمات الشركات"), NameAr = "إنشاء مقاولة", NameFr = "Création d'Entreprise", Price = 500, EstimatedDays = 10, IsFeatured = true },
            new() { CategoryId = catId("خدمات الشركات"), NameAr = "Auto-Entrepreneur", NameFr = "Auto-Entrepreneur", Price = 250, EstimatedDays = 5 },
            new() { CategoryId = catId("خدمات الشركات"), NameAr = "التسجيل الضريبي (IF)", NameFr = "Identifiant Fiscal", Price = 200, EstimatedDays = 7 },
            new() { CategoryId = catId("الخدمات الرقمية"), NameAr = "إنشاء موقع إلكتروني", NameFr = "Création Site Web", Price = 2000, EstimatedDays = 30 },
            new() { CategoryId = catId("الخدمات الرقمية"), NameAr = "تصميم الشعار (Logo)", NameFr = "Design Logo", Price = 500, EstimatedDays = 5, IsFeatured = true },
            new() { CategoryId = catId("خدمات الترجمة"), NameAr = "ترجمة الوثائق الرسمية", NameFr = "Traduction Documents Officiels", Price = 150, EstimatedDays = 3 },
            new() { CategoryId = catId("خدمات الترجمة"), NameAr = "ترجمة الشهادات والدبلومات", NameFr = "Traduction Diplômes", Price = 200, EstimatedDays = 3 },
            new() { CategoryId = catId("التأشيرات والسفر"), NameAr = "طلب تأشيرة شنغن", NameFr = "Visa Schengen", Price = 400, EstimatedDays = 30, IsFeatured = true },
            new() { CategoryId = catId("التأشيرات والسفر"), NameAr = "حجز موعد السفارة", NameFr = "Rendez-vous Ambassade", Price = 150, EstimatedDays = 7 }
        };

        db.Services.AddRange(services);
        await db.SaveChangesAsync();
    }

    private static async Task SeedChaabiCashAsync(AppDbContext db)
    {
        if (await db.ServiceCategories.AnyAsync(c => c.NameAr == "خدمات الشعبي كاش")) return;

        var cat = new ServiceCategory
        {
            NameAr = "خدمات الشعبي كاش",
            NameFr = "Services Chaabi Cash",
            DescriptionAr = "خدمات مالية ومعاملات حكومية عبر شبكة الشعبي كاش — تحويل الأموال، الفواتير، الضرائب، التذاكر وأكثر.",
            DescriptionFr = "Services financiers et administratifs via le réseau Chaabi Cash — transferts, factures, impôts, billets et plus.",
            IconClass = "fas fa-money-bill-wave",
            ColorHex = "#C09000",
            SortOrder = 9,
            IsActive = true
        };
        db.ServiceCategories.Add(cat);
        await db.SaveChangesAsync();

        var catId = cat.Id;
        var services = new List<Service>
        {
            // 1. تحويل الأموال
            new() { CategoryId = catId, NameAr = "تحويل الأموال الوطني", NameFr = "Transfert National",
                DescriptionAr = "إرسال واستلام الأموال داخل المغرب في الوقت الحقيقي وبدون حساب بنكي.",
                DescriptionFr = "Envoi et réception d'argent à travers le Maroc en temps réel, sans compte bancaire.",
                RequiredDocumentsAr = "- البطاقة الوطنية أو وثيقة هوية سارية المفعول",
                Price = 30, EstimatedDays = 0, IsFeatured = true, AllowOnlineRequest = true, AllowAppointment = false, SortOrder = 1 },

            new() { CategoryId = catId, NameAr = "استقبال التحويلات الدولية", NameFr = "Réception Transferts Internationaux",
                DescriptionAr = "استلام الأموال المرسلة من الخارج عبر Western Union، MoneyGram وشركاء آخرين.",
                DescriptionFr = "Réception des fonds envoyés depuis l'étranger via Western Union, MoneyGram et autres partenaires.",
                RequiredDocumentsAr = "- البطاقة الوطنية\n- رقم المرجع (MTCN / Reference Number)",
                Price = 30, EstimatedDays = 0, IsFeatured = true, AllowOnlineRequest = true, AllowAppointment = false, SortOrder = 2 },

            // 2. صرف العملات
            new() { CategoryId = catId, NameAr = "صرف العملات الأجنبية", NameFr = "Change de Devises",
                DescriptionAr = "تغيير العملات الأجنبية مقابل الدرهم المغربي في الوكالات المعتمدة.",
                DescriptionFr = "Échange de devises étrangères contre le Dirham marocain dans les agences agréées.",
                RequiredDocumentsAr = "- البطاقة الوطنية أو جواز السفر",
                Price = 20, EstimatedDays = 0, AllowOnlineRequest = true, AllowAppointment = false, SortOrder = 3 },

            // 3. فواتير
            new() { CategoryId = catId, NameAr = "أداء فواتير الماء والكهرباء", NameFr = "Paiement Factures Eau & Électricité",
                DescriptionAr = "دفع فواتير ONEE، Lydec، Redal، Radeema وغيرها من الشركات الوطنية والمحلية.",
                DescriptionFr = "Paiement des factures ONEE, Lydec, Redal, Radeema et autres distributeurs.",
                RequiredDocumentsAr = "- رقم الحساب أو رقم الفاتورة",
                Price = 10, EstimatedDays = 0, IsFeatured = true, AllowOnlineRequest = true, AllowAppointment = false, SortOrder = 4 },

            new() { CategoryId = catId, NameAr = "أداء فواتير الاتصالات وتعبئة الرصيد", NameFr = "Factures Télécom & Recharge",
                DescriptionAr = "دفع فواتير وتعبئة رصيد Maroc Telecom، Orange وInwi.",
                DescriptionFr = "Paiement de factures et recharge Maroc Telecom, Orange et Inwi.",
                RequiredDocumentsAr = "- رقم الهاتف أو رقم الحساب",
                Price = 5, EstimatedDays = 0, AllowOnlineRequest = true, AllowAppointment = false, SortOrder = 5 },

            // 4. ضرائب ورسوم حكومية
            new() { CategoryId = catId, NameAr = "أداء الضريبة السنوية على السيارات (Vignette)", NameFr = "Vignette Automobile",
                DescriptionAr = "دفع الضريبة السنوية للسيارات (Vignette) لدى وكالات الشعبي كاش.",
                DescriptionFr = "Paiement de la vignette automobile annuelle dans les agences Chaabi Cash.",
                RequiredDocumentsAr = "- البطاقة الرمادية للسيارة\n- البطاقة الوطنية",
                Price = 50, EstimatedDays = 1, IsFeatured = true, AllowOnlineRequest = true, AllowAppointment = false, SortOrder = 6 },

            new() { CategoryId = catId, NameAr = "أداء الضرائب والرسوم (DGI / الجمارك)", NameFr = "Impôts & Taxes DGI / Douanes",
                DescriptionAr = "تسديد مختلف الضرائب والرسوم التابعة للمديرية العامة للضرائب وإدارة الجمارك.",
                DescriptionFr = "Règlement des impôts et taxes de la DGI et de l'Administration des Douanes.",
                RequiredDocumentsAr = "- رقم المعرف الضريبي (IF)\n- إشعار الأداء",
                Price = 50, EstimatedDays = 1, AllowOnlineRequest = true, AllowAppointment = false, SortOrder = 7 },

            new() { CategoryId = catId, NameAr = "أداء مستحقات المحافظة العقارية", NameFr = "Droits Conservation Foncière",
                DescriptionAr = "تسديد رسوم التسجيل المستحقة للمحافظة العقارية.",
                DescriptionFr = "Paiement des droits d'enregistrement auprès de la Conservation Foncière.",
                RequiredDocumentsAr = "- رقم الملف العقاري\n- إشعار الأداء",
                Price = 100, EstimatedDays = 2, AllowOnlineRequest = true, AllowAppointment = true, SortOrder = 8 },

            // 5. نقل وتنقل
            new() { CategoryId = catId, NameAr = "شراء تذاكر ONCF (القطار)", NameFr = "Billets ONCF (Train)",
                DescriptionAr = "اقتناء تذاكر السفر بالقطار عبر المكتب الوطني للسكك الحديدية.",
                DescriptionFr = "Achat de billets de train auprès de l'Office National des Chemins de Fer.",
                RequiredDocumentsAr = "- البطاقة الوطنية\n- تحديد محطة الانطلاق والوجهة والتاريخ",
                Price = 10, EstimatedDays = 0, IsFeatured = true, AllowOnlineRequest = true, AllowAppointment = false, SortOrder = 9 },

            new() { CategoryId = catId, NameAr = "شراء تذاكر CTM / Supratours (الحافلة)", NameFr = "Billets CTM / Supratours",
                DescriptionAr = "شراء تذاكر سفر شركة CTM وSupratours للنقل بين المدن.",
                DescriptionFr = "Achat de billets CTM et Supratours pour le transport interurbain.",
                RequiredDocumentsAr = "- البطاقة الوطنية\n- تحديد محطة الانطلاق والوجهة والتاريخ",
                Price = 10, EstimatedDays = 0, AllowOnlineRequest = true, AllowAppointment = false, SortOrder = 10 },

            new() { CategoryId = catId, NameAr = "تعبئة جواز المرور (Pass Jawaz)", NameFr = "Recharge Pass Jawaz",
                DescriptionAr = "إعادة تعبئة رصيد جواز المرور للطرق السيارة (Pass Jawaz).",
                DescriptionFr = "Rechargement du solde du Pass Jawaz pour les autoroutes.",
                RequiredDocumentsAr = "- رقم الجواز (Pass Jawaz)",
                Price = 10, EstimatedDays = 0, AllowOnlineRequest = true, AllowAppointment = false, SortOrder = 11 },

            // 6. تأمينات واجتماعية
            new() { CategoryId = catId, NameAr = "اشتراكات الضمان الاجتماعي (CNSS)", NameFr = "Cotisations CNSS",
                DescriptionAr = "أداء واجبات الاشتراك والتسجيل لدى الصندوق الوطني للضمان الاجتماعي.",
                DescriptionFr = "Règlement des cotisations et frais d'inscription à la CNSS.",
                RequiredDocumentsAr = "- رقم الانتساب في CNSS\n- كشف الاشتراكات",
                Price = 30, EstimatedDays = 1, AllowOnlineRequest = true, AllowAppointment = false, SortOrder = 12 },

            new() { CategoryId = catId, NameAr = "دفع رسوم واشتراكات التأمين", NameFr = "Paiement Assurances",
                DescriptionAr = "دفع أقساط ورسوم اشتراكات شركات التأمين المتعاملة مع شبكة الشعبي كاش.",
                DescriptionFr = "Paiement des primes et cotisations des compagnies d'assurance partenaires.",
                RequiredDocumentsAr = "- رقم عقد التأمين\n- إشعار القسط",
                Price = 50, EstimatedDays = 1, AllowOnlineRequest = true, AllowAppointment = false, SortOrder = 13 },

            // 7. Chaabi Pay
            new() { CategoryId = catId, NameAr = "خدمات Chaabi Pay (سحب وإيداع)", NameFr = "Services Chaabi Pay (Retrait / Dépôt)",
                DescriptionAr = "دعم عمليات السحب والإيداع المرتبطة بمحفظة Chaabi Pay الإلكترونية دون الحاجة لحساب بنكي.",
                DescriptionFr = "Assistance pour les opérations de retrait et de dépôt liées au portefeuille électronique Chaabi Pay.",
                RequiredDocumentsAr = "- البطاقة الوطنية\n- رقم الهاتف المرتبط بـ Chaabi Pay",
                Price = 10, EstimatedDays = 0, IsFeatured = true, AllowOnlineRequest = true, AllowAppointment = false, SortOrder = 14 },
        };

        db.Services.AddRange(services);
        await db.SaveChangesAsync();
    }

    private static async Task SeedArticleCategoriesAsync(AppDbContext db)
    {
        if (await db.ArticleCategories.AnyAsync()) return;

        db.ArticleCategories.AddRange(
            new ArticleCategory { NameAr = "المستجدات الإدارية", NameFr = "Actualités Admin", Slug = "actualites", ColorHex = "#C41E3A" },
            new ArticleCategory { NameAr = "فرص التشغيل", NameFr = "Offres d'Emploi", Slug = "emploi", ColorHex = "#006233" },
            new ArticleCategory { NameAr = "التسجيلات الدراسية", NameFr = "Inscriptions", Slug = "inscriptions", ColorHex = "#C41E3A" },
            new ArticleCategory { NameAr = "المنح الدراسية", NameFr = "Bourses", Slug = "bourses", ColorHex = "#006233" },
            new ArticleCategory { NameAr = "نصائح ريادة الأعمال", NameFr = "Conseils Entrepreneuriat", Slug = "entrepreneuriat", ColorHex = "#C41E3A" }
        );
        await db.SaveChangesAsync();
    }

    private static async Task SeedArticlesAsync(AppDbContext db)
    {
        if (await db.Articles.AnyAsync()) return;

        var catId = await db.ArticleCategories.Where(c => c.Slug == "actualites").Select(c => c.Id).FirstAsync();

        db.Articles.AddRange(
            new Article
            {
                CategoryId = catId,
                TitleAr = "فتح باب التسجيل في OFPPT للموسم 2025",
                TitleFr = "Ouverture des inscriptions OFPPT 2025",
                Slug = "inscription-ofppt-2025",
                SummaryAr = "أعلن المكتب الوطني للتكوين المهني عن فتح باب التسجيل للموسم التكويني 2025.",
                SummaryFr = "L'OFPPT annonce l'ouverture des inscriptions pour la saison 2025.",
                ContentAr = "أعلن المكتب الوطني للتكوين المهني وإنعاش الشغل عن فتح باب التسجيل للموسم التكويني 2025...",
                ContentFr = "L'OFPPT annonce l'ouverture des inscriptions pour plus de 500 spécialités...",
                IsPublished = true, PublishedAt = DateTime.UtcNow.AddDays(-5), IsFeatured = true
            },
            new Article
            {
                CategoryId = catId,
                TitleAr = "كيف تحصل على السجل العدلي بسهولة في 2025",
                TitleFr = "Comment obtenir le casier judiciaire facilement",
                Slug = "casier-judiciaire-2025",
                SummaryAr = "دليل شامل للحصول على السجل العدلي دون التنقل للمحاكم.",
                SummaryFr = "Guide complet pour obtenir le casier judiciaire sans se déplacer.",
                ContentAr = "أصبح بإمكان المواطنين المغاربة طلب السجل العدلي عبر الإنترنت...",
                ContentFr = "Les citoyens marocains peuvent désormais demander leur casier judiciaire en ligne...",
                IsPublished = true, PublishedAt = DateTime.UtcNow.AddDays(-3)
            },
            new Article
            {
                CategoryId = catId,
                TitleAr = "خطوات إنشاء مقاولة في المغرب 2025",
                TitleFr = "Étapes de création d'entreprise au Maroc 2025",
                Slug = "creation-entreprise-2025",
                SummaryAr = "دليل عملي لإنشاء شركتك في المغرب: من الفكرة إلى الحصول على الاعتراف القانوني.",
                SummaryFr = "Guide pratique pour créer votre entreprise au Maroc.",
                ContentAr = "يعتبر المغرب من أفضل البيئات الاستثمارية في إفريقيا...",
                ContentFr = "Le Maroc est l'une des meilleures destinations d'investissement en Afrique...",
                IsPublished = true, PublishedAt = DateTime.UtcNow.AddDays(-1), IsFeatured = true
            }
        );
        await db.SaveChangesAsync();
    }

    private static async Task SeedRequestsAsync(AppDbContext db)
    {
        if (await db.ServiceRequests.AnyAsync()) return;

        var clients = await db.Clients.Take(3).ToListAsync();
        var services = await db.Services.Take(5).ToListAsync();
        if (!clients.Any() || !services.Any()) return;

        var statuses = new[] { RequestStatus.New, RequestStatus.InProgress, RequestStatus.Completed };
        var rnd = new Random();

        for (int i = 0; i < 10; i++)
        {
            var client = clients[i % clients.Count];
            var service = services[i % services.Count];
            var status = statuses[i % statuses.Length];
            var req = new ServiceRequest
            {
                TrackingNumber = $"SA{DateTime.Now.Year}{(i + 1):D4}",
                ServiceId = service.Id,
                ClientId = client.Id,
                Status = status,
                ServicePrice = service.Price,
                CreatedAt = DateTime.UtcNow.AddDays(-rnd.Next(1, 30))
            };
            if (status == RequestStatus.Completed)
                req.CompletedAt = req.CreatedAt.AddDays(service.EstimatedDays);
            db.ServiceRequests.Add(req);
        }
        await db.SaveChangesAsync();
    }

    private static async Task SeedProductCategoriesAsync(AppDbContext db)
    {
        if (await db.ProductCategories.AnyAsync()) return;

        db.ProductCategories.AddRange(
            new() { NameAr = "كتب تعليمية", NameFr = "Livres Scolaires", IconClass = "fas fa-book", ColorHex = "#C41E3A", SortOrder = 1,
                ImageUrl = "https://images.unsplash.com/photo-1543002588-bfa74002ed7e?fit=crop&w=600&h=400&q=80" },
            new() { NameAr = "أقلام ومستلزمات", NameFr = "Stylos & Fournitures", IconClass = "fas fa-pen", ColorHex = "#006233", SortOrder = 2,
                ImageUrl = "https://images.unsplash.com/photo-1583485088034-697b5bc54ccd?fit=crop&w=600&h=400&q=80" },
            new() { NameAr = "مناهج دراسية", NameFr = "Manuels Scolaires", IconClass = "fas fa-graduation-cap", ColorHex = "#C09000", SortOrder = 3,
                ImageUrl = "https://images.unsplash.com/photo-1532012197267-da84d127e765?fit=crop&w=600&h=400&q=80" },
            new() { NameAr = "أدوات مكتبية", NameFr = "Fournitures Bureau", IconClass = "fas fa-pencil-ruler", ColorHex = "#0d6efd", SortOrder = 4,
                ImageUrl = "https://images.unsplash.com/photo-1568871375463-a81b5b56f3a1?fit=crop&w=600&h=400&q=80" }
        );
        await db.SaveChangesAsync();
    }

    private static async Task SeedProductsAsync(AppDbContext db)
    {
        if (await db.Products.AnyAsync()) return;

        var cats = await db.ProductCategories.ToListAsync();
        int cId(string name) => cats.First(c => c.NameAr == name).Id;

        db.Products.AddRange(
            // كتب تعليمية
            new() { CategoryId = cId("كتب تعليمية"), NameAr = "كتاب الرياضيات - باكالوريا علوم", NameFr = "Mathématiques Bac Sciences", Brand = "Dar Al Kotob",
                Price = 55, StockQuantity = 120, IsFeatured = true, SortOrder = 1, TotalSales = 342,
                DescriptionAr = "كتاب شامل لمادة الرياضيات لمستوى الباكالوريا علوم، يشمل جميع الدروس والتمارين المحلولة.",
                ImageUrl = "https://images.unsplash.com/photo-1509062522246-3755977927d7?fit=crop&w=500&h=500&q=80" },

            new() { CategoryId = cId("كتب تعليمية"), NameAr = "كتاب اللغة العربية - الثانوي", NameFr = "Langue Arabe - Secondaire", Brand = "Maktabat Al Madrasa",
                Price = 40, DiscountedPrice = 35, StockQuantity = 85, SortOrder = 2, TotalSales = 198,
                DescriptionAr = "مرجع متكامل في تعليم اللغة العربية للمرحلة الثانوية مع تمارين تطبيقية.",
                ImageUrl = "https://images.unsplash.com/photo-1544947950-fa07a98d237f?fit=crop&w=500&h=500&q=80" },

            new() { CategoryId = cId("كتب تعليمية"), NameAr = "قاموس عربي-فرنسي Larousse", NameFr = "Dictionnaire Arabe-Français Larousse", Brand = "Larousse",
                Price = 145, StockQuantity = 60, IsFeatured = true, SortOrder = 3, TotalSales = 287,
                DescriptionAr = "القاموس الشامل عربي-فرنسي من دار لاروس، يحتوي على أكثر من 60.000 مدخل.",
                ImageUrl = "https://images.unsplash.com/photo-1481627834876-b7833e8f5570?fit=crop&w=500&h=500&q=80" },

            new() { CategoryId = cId("كتب تعليمية"), NameAr = "كتاب الإنجليزية - المستوى الأول", NameFr = "Anglais - Niveau Débutant", Brand = "Oxford",
                Price = 65, DiscountedPrice = 55, StockQuantity = 95, SortOrder = 4, TotalSales = 156,
                DescriptionAr = "كتاب تعليم اللغة الإنجليزية للمبتدئين من إصدار دار أكسفورد.",
                ImageUrl = "https://images.unsplash.com/photo-1497633762265-9d179a990aa6?fit=crop&w=500&h=500&q=80" },

            // أقلام ومستلزمات
            new() { CategoryId = cId("أقلام ومستلزمات"), NameAr = "أقلام BIC كريستال (علبة 10)", NameFr = "Stylos BIC Cristal (Boîte 10)", Brand = "BIC",
                Price = 28, StockQuantity = 500, IsFeatured = true, SortOrder = 1, TotalSales = 821,
                DescriptionAr = "الأقلام الكلاسيكية BIC كريستال، حبر أزرق، مثالية للكتابة اليومية.",
                ImageUrl = "https://images.unsplash.com/photo-1583485088034-697b5bc54ccd?fit=crop&w=500&h=500&q=80" },

            new() { CategoryId = cId("أقلام ومستلزمات"), NameAr = "أقلام ملونة Stabilo (24 لون)", NameFr = "Crayons Stabilo (24 couleurs)", Brand = "Stabilo",
                Price = 75, DiscountedPrice = 65, StockQuantity = 200, SortOrder = 2, TotalSales = 445,
                DescriptionAr = "مجموعة أقلام التلوين Stabilo بـ 24 لوناً زاهياً للرسم والتلوين.",
                ImageUrl = "https://images.unsplash.com/photo-1456513080510-7bf3a84b82f8?fit=crop&w=500&h=500&q=80" },

            new() { CategoryId = cId("أقلام ومستلزمات"), NameAr = "ماركر Staedtler للتخطيط", NameFr = "Marqueurs Staedtler", Brand = "Staedtler",
                Price = 90, StockQuantity = 150, SortOrder = 3, TotalSales = 312,
                DescriptionAr = "أقلام ماركر احترافية Staedtler مثالية للعروض والرسم التقني.",
                ImageUrl = "https://images.unsplash.com/photo-1513542789411-b6a5d4f31634?fit=crop&w=500&h=500&q=80" },

            new() { CategoryId = cId("أقلام ومستلزمات"), NameAr = "أقلام رصاص Faber-Castell (علبة 12)", NameFr = "Crayons Faber-Castell (Boîte 12)", Brand = "Faber-Castell",
                Price = 35, StockQuantity = 300, SortOrder = 4, TotalSales = 267,
                DescriptionAr = "أقلام رصاص عالية الجودة من فابر-كاستل، متوفرة بدرجات مختلفة.",
                ImageUrl = "https://images.unsplash.com/photo-1585366119957-e9730b6d0f60?fit=crop&w=500&h=500&q=80" },

            // مناهج دراسية
            new() { CategoryId = cId("مناهج دراسية"), NameAr = "منهج الرياضيات - الثالث ثانوي", NameFr = "Programme Maths - 3ème Bac", Brand = "وزارة التربية الوطنية",
                Price = 45, StockQuantity = 200, IsFeatured = true, SortOrder = 1, TotalSales = 534,
                DescriptionAr = "المنهج الرسمي لمادة الرياضيات للسنة الثالثة ثانوي وفق برنامج وزارة التربية الوطنية.",
                ImageUrl = "https://images.unsplash.com/photo-1635070041078-e363dbe005cb?fit=crop&w=500&h=500&q=80" },

            new() { CategoryId = cId("مناهج دراسية"), NameAr = "منهج العلوم الطبيعية - باكالوريا", NameFr = "Sciences Naturelles - Bac", Brand = "وزارة التربية الوطنية",
                Price = 45, DiscountedPrice = 40, StockQuantity = 180, SortOrder = 2, TotalSales = 389,
                DescriptionAr = "منهج العلوم الطبيعية للباكالوريا، يشمل الأحياء والجيولوجيا.",
                ImageUrl = "https://images.unsplash.com/photo-1532012197267-da84d127e765?fit=crop&w=500&h=500&q=80" },

            new() { CategoryId = cId("مناهج دراسية"), NameAr = "منهج الفيزياء والكيمياء", NameFr = "Physique-Chimie - Terminale", Brand = "وزارة التربية الوطنية",
                Price = 40, StockQuantity = 160, SortOrder = 3, TotalSales = 278,
                DescriptionAr = "منهج الفيزياء والكيمياء للمرحلة النهائية وفق المقرر الرسمي.",
                ImageUrl = "https://images.unsplash.com/photo-1532153975070-2e9ab71f1b14?fit=crop&w=500&h=500&q=80" },

            new() { CategoryId = cId("مناهج دراسية"), NameAr = "منهج التاريخ والجغرافيا - ثانوي", NameFr = "Histoire-Géographie - Lycée", Brand = "وزارة التربية الوطنية",
                Price = 38, StockQuantity = 140, SortOrder = 4, TotalSales = 201,
                DescriptionAr = "منهج مادة التاريخ والجغرافيا للمستوى الثانوي التأهيلي.",
                ImageUrl = "https://images.unsplash.com/photo-1543002588-bfa74002ed7e?fit=crop&w=500&h=500&q=80" },

            // أدوات مكتبية
            new() { CategoryId = cId("أدوات مكتبية"), NameAr = "دفتر سبيرال A4 (200 ورقة)", NameFr = "Cahier Spirale A4 (200 pages)", Brand = "Clairefontaine",
                Price = 18, StockQuantity = 800, IsFeatured = true, SortOrder = 1, TotalSales = 1247,
                DescriptionAr = "دفتر سبيرال A4 من Clairefontaine، ورق عالي الجودة، 200 ورقة سطرية.",
                ImageUrl = "https://images.unsplash.com/photo-1531346878377-a5be20888e57?fit=crop&w=500&h=500&q=80" },

            new() { CategoryId = cId("أدوات مكتبية"), NameAr = "مقلمة مدرسية بلاستيكية", NameFr = "Trousse Scolaire Plastique", Brand = "Maped",
                Price = 22, DiscountedPrice = 18, StockQuantity = 350, SortOrder = 2, TotalSales = 567,
                DescriptionAr = "مقلمة بلاستيكية متينة من Maped، تتسع لجميع أدوات الكتابة.",
                ImageUrl = "https://images.unsplash.com/photo-1515378791036-0648a3ef77b2?fit=crop&w=500&h=500&q=80" },

            new() { CategoryId = cId("أدوات مكتبية"), NameAr = "مجموعة أدوات هندسية", NameFr = "Kit Géométrie Complet", Brand = "Maped",
                Price = 30, StockQuantity = 250, SortOrder = 3, TotalSales = 423,
                DescriptionAr = "مجموعة أدوات الهندسة الكاملة: مسطرة، مثلثات، منقلة، فرجار - من إنتاج Maped.",
                ImageUrl = "https://images.unsplash.com/photo-1568871375463-a81b5b56f3a1?fit=crop&w=500&h=500&q=80" },

            new() { CategoryId = cId("أدوات مكتبية"), NameAr = "حقيبة مدرسية (أسود/رمادي)", NameFr = "Sac à Dos Scolaire (Noir/Gris)", Brand = "Eastpak",
                Price = 220, DiscountedPrice = 185, StockQuantity = 75, IsFeatured = true, SortOrder = 4, TotalSales = 189,
                DescriptionAr = "حقيبة مدرسية عصرية من Eastpak، خامة متينة، حجم كبير، مناسبة لجميع المراحل الدراسية.",
                ImageUrl = "https://images.unsplash.com/photo-1580894912989-0bc892f4efd0?fit=crop&w=500&h=500&q=80" }
        );
        await db.SaveChangesAsync();
    }
}

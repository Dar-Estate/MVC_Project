using Dar_Estate.Models;
using Dar_Estate.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Dar_Estate.Data
{
    public static class DbSeeder
    {
        public static async Task SeedRolesAndAdmin(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            // Seed roles
            string[] roles = { "Admin", "Seller", "Buyer" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // Seed default admin
            var adminEmail = "admin@darestate.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail, Email = adminEmail,
                    FullName = "System Administrator",
                    EmailConfirmed = true, CreatedAt = DateTime.UtcNow
                };
                var result = await userManager.CreateAsync(adminUser, "Admin@123");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }

        public static async Task SeedSampleData(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            // Skip if data already seeded
            if (await context.Properties.AnyAsync()) return;

            // Create seller users
            var sellers = new[]
            {
                ("ahmed@darestate.com", "Ahmed Hassan", "Seller"),
                ("fatma@darestate.com", "Fatma El-Sayed", "Seller"),
                ("omar@darestate.com", "Omar Mostafa", "Seller"),
            };

            var sellerIds = new List<string>();
            foreach (var (email, name, role) in sellers)
            {
                var user = await userManager.FindByEmailAsync(email);
                if (user == null)
                {
                    user = new ApplicationUser
                    {
                        UserName = email, Email = email, FullName = name,
                        EmailConfirmed = true, CreatedAt = DateTime.UtcNow,
                        ProfileImageUrl = "https://images.unsplash.com/photo-1472099645785-5658abf4ff4e?w=150&h=150&fit=crop"
                    };
                    await userManager.CreateAsync(user, "Seller@123");
                    await userManager.AddToRoleAsync(user, role);
                }
                sellerIds.Add(user.Id);
            }

            // Create buyer users
            var buyers = new[]
            {
                ("sara@darestate.com", "Sara Ibrahim", "Buyer"),
                ("khaled@darestate.com", "Khaled Nabil", "Buyer"),
            };
            foreach (var (email, name, role) in buyers)
            {
                var user = await userManager.FindByEmailAsync(email);
                if (user == null)
                {
                    user = new ApplicationUser
                    {
                        UserName = email, Email = email, FullName = name,
                        EmailConfirmed = true, CreatedAt = DateTime.UtcNow,
                    };
                    await userManager.CreateAsync(user, "Buyer@123");
                    await userManager.AddToRoleAsync(user, role);
                }
            }

            // Property seed data
            var properties = new List<Property>
            {
                new Property
                {
                    Title = "شقة فاخرة في التجمع الخامس",
                    Description = "شقة مميزة بتشطيب سوبر لوكس في قلب التجمع الخامس، تطل على حديقة خاصة. تتميز بمساحات واسعة وتصميم عصري مع إضاءة طبيعية ممتازة. قريبة من الخدمات والمولات التجارية وأفضل المدارس الدولية. الشقة جاهزة للسكن الفوري.",
                    Price = 3500000m, Location = "القاهرة الجديدة", Address = "التجمع الخامس، شارع التسعين الجنوبي",
                    PropertyType = PropertyType.Apartment, ListingType = ListingType.Sale,
                    Rooms = 3, Bathrooms = 2, Area = 180m,
                    Status = PropertyStatus.Approved, AgentId = sellerIds[0],
                    CreatedAt = DateTime.UtcNow.AddDays(-30)
                },
                new Property
                {
                    Title = "فيلا مستقلة في الشيخ زايد",
                    Description = "فيلا مستقلة فاخرة في كمبوند راقي بالشيخ زايد. تتكون من 5 غرف نوم و4 حمامات وصالة كبيرة ومطبخ مجهز بالكامل. تحتوي على حديقة خاصة وحمام سباحة وجراج لسيارتين. تشطيب ألترا سوبر لوكس.",
                    Price = 12000000m, Location = "الشيخ زايد", Address = "كمبوند بيفرلي هيلز، الشيخ زايد",
                    PropertyType = PropertyType.Villa, ListingType = ListingType.Sale,
                    Rooms = 5, Bathrooms = 4, Area = 450m,
                    Status = PropertyStatus.Approved, AgentId = sellerIds[1],
                    CreatedAt = DateTime.UtcNow.AddDays(-25)
                },
                new Property
                {
                    Title = "استوديو مفروش للإيجار في المعادي",
                    Description = "استوديو مفروش بالكامل في المعادي الجديدة، مناسب للأفراد أو الطلاب. يتميز بموقع ممتاز بالقرب من المترو والخدمات. مكيف ومجهز بالكامل بأثاث حديث وإنترنت.",
                    Price = 8000m, Location = "المعادي", Address = "المعادي الجديدة، بالقرب من كارفور",
                    PropertyType = PropertyType.Studio, ListingType = ListingType.Rent,
                    Rooms = 1, Bathrooms = 1, Area = 55m,
                    Status = PropertyStatus.Approved, AgentId = sellerIds[0],
                    CreatedAt = DateTime.UtcNow.AddDays(-20)
                },
                new Property
                {
                    Title = "مكتب إداري في وسط البلد",
                    Description = "مكتب إداري مميز في قلب القاهرة بشارع طلعت حرب. مساحة واسعة مناسبة لشركات المحاماة والاستشارات. تشطيب فاخر مع نظام تكييف مركزي وأمن 24 ساعة. الموقع حيوي بالقرب من المترو والبنوك.",
                    Price = 15000m, Location = "وسط البلد", Address = "شارع طلعت حرب، وسط البلد، القاهرة",
                    PropertyType = PropertyType.Office, ListingType = ListingType.Rent,
                    Rooms = 4, Bathrooms = 2, Area = 120m,
                    Status = PropertyStatus.Approved, AgentId = sellerIds[2],
                    CreatedAt = DateTime.UtcNow.AddDays(-18)
                },
                new Property
                {
                    Title = "شقة بإطلالة بحرية في الإسكندرية",
                    Description = "شقة رائعة على كورنيش الإسكندرية مباشرة بإطلالة بانورامية على البحر المتوسط. 3 غرف نوم واسعة وريسبشن كبير وبلكونة بإطلالة مفتوحة على البحر. تشطيب سوبر لوكس وعمارة راقية بمصعد وأمن.",
                    Price = 4200000m, Location = "الإسكندرية", Address = "كورنيش الإسكندرية، سيدي بشر",
                    PropertyType = PropertyType.Apartment, ListingType = ListingType.Sale,
                    Rooms = 3, Bathrooms = 2, Area = 165m,
                    Status = PropertyStatus.Approved, AgentId = sellerIds[1],
                    CreatedAt = DateTime.UtcNow.AddDays(-15)
                },
                new Property
                {
                    Title = "أرض للبيع في العاصمة الإدارية",
                    Description = "قطعة أرض مميزة في العاصمة الإدارية الجديدة بموقع استراتيجي بالقرب من الحي الحكومي. مناسبة للبناء السكني أو التجاري. جميع المرافق متوفرة (مياه، كهرباء، صرف). فرصة استثمارية ممتازة.",
                    Price = 8500000m, Location = "العاصمة الإدارية", Address = "الحي السابع R7، العاصمة الإدارية الجديدة",
                    PropertyType = PropertyType.Land, ListingType = ListingType.Sale,
                    Rooms = 0, Bathrooms = 0, Area = 600m,
                    Status = PropertyStatus.Approved, AgentId = sellerIds[2],
                    CreatedAt = DateTime.UtcNow.AddDays(-12)
                },
                new Property
                {
                    Title = "فيلا توين هاوس في الجونة",
                    Description = "فيلا توين هاوس فاخرة في منتجع الجونة على البحر الأحمر. تصميم عصري مع إطلالة على اللاجون. 4 غرف نوم ماستر وحمام سباحة خاص وحديقة. قريبة من مارينا الجونة والشاطئ الخاص. مفروشة بالكامل.",
                    Price = 18000000m, Location = "الغردقة", Address = "الجونة، البحر الأحمر",
                    PropertyType = PropertyType.Villa, ListingType = ListingType.Sale,
                    Rooms = 4, Bathrooms = 4, Area = 350m,
                    Status = PropertyStatus.Approved, AgentId = sellerIds[0],
                    CreatedAt = DateTime.UtcNow.AddDays(-10)
                },
                new Property
                {
                    Title = "شقة دوبلكس في مدينة نصر",
                    Description = "شقة دوبلكس فاخرة في مدينة نصر بالقرب من سيتي ستارز. الدور الأول يحتوي على ريسبشن واسع ومطبخ مجهز وحمام ضيوف. الدور الثاني يحتوي على 3 غرف نوم ماستر. تشطيب سوبر لوكس مع تكييفات مركزية.",
                    Price = 5800000m, Location = "مدينة نصر", Address = "مدينة نصر، بالقرب من سيتي ستارز",
                    PropertyType = PropertyType.Apartment, ListingType = ListingType.Sale,
                    Rooms = 4, Bathrooms = 3, Area = 280m,
                    Status = PropertyStatus.Approved, AgentId = sellerIds[1],
                    CreatedAt = DateTime.UtcNow.AddDays(-8)
                },
                new Property
                {
                    Title = "شقة للإيجار في مصر الجديدة",
                    Description = "شقة مميزة للإيجار في مصر الجديدة بالقرب من نادي هليوبوليس. 2 غرفة نوم وصالة كبيرة ومطبخ مجهز. تشطيب ممتاز مع باركيه في جميع الغرف. موقع حيوي قريب من المترو والخدمات.",
                    Price = 12000m, Location = "مصر الجديدة", Address = "شارع الحجاز، مصر الجديدة",
                    PropertyType = PropertyType.Apartment, ListingType = ListingType.Rent,
                    Rooms = 2, Bathrooms = 1, Area = 130m,
                    Status = PropertyStatus.Approved, AgentId = sellerIds[2],
                    CreatedAt = DateTime.UtcNow.AddDays(-5)
                },
                new Property
                {
                    Title = "مكتب إداري في سمارت فيليج",
                    Description = "مكتب إداري جاهز للشركات في القرية الذكية (سمارت فيليج). مساحة مفتوحة قابلة للتقسيم. تكييف مركزي وإنترنت فائق السرعة وخدمات أمن ونظافة على مدار الساعة. مناسب لشركات التكنولوجيا والاستشارات.",
                    Price = 25000m, Location = "6 أكتوبر", Address = "القرية الذكية، طريق القاهرة الإسكندرية الصحراوي",
                    PropertyType = PropertyType.Office, ListingType = ListingType.Rent,
                    Rooms = 6, Bathrooms = 3, Area = 200m,
                    Status = PropertyStatus.Approved, AgentId = sellerIds[0],
                    CreatedAt = DateTime.UtcNow.AddDays(-3)
                },
                new Property
                {
                    Title = "شقة بحديقة في المنصورة",
                    Description = "شقة أرضي بحديقة خاصة في موقع مميز بالمنصورة. 3 غرف نوم و2 حمام وريسبشن كبير. حديقة خاصة 80 متر. تشطيب سوبر لوكس. قريبة من جامعة المنصورة والخدمات الرئيسية.",
                    Price = 1800000m, Location = "المنصورة", Address = "حي الجامعة، المنصورة، الدقهلية",
                    PropertyType = PropertyType.Apartment, ListingType = ListingType.Sale,
                    Rooms = 3, Bathrooms = 2, Area = 160m,
                    Status = PropertyStatus.Approved, AgentId = sellerIds[1],
                    CreatedAt = DateTime.UtcNow.AddDays(-2)
                },
                new Property
                {
                    Title = "شاليه في الساحل الشمالي",
                    Description = "شاليه فاخر في قرية مراسي الساحل الشمالي. إطلالة مباشرة على البحر مع شاطئ رملي خاص. 2 غرفة نوم وريسبشن وتراس واسع. مفروش بالكامل وجاهز للاستلام. حمام سباحة مشترك ونادي صحي.",
                    Price = 6500000m, Location = "الساحل الشمالي", Address = "مراسي، سيدي عبد الرحمن، الساحل الشمالي",
                    PropertyType = PropertyType.Apartment, ListingType = ListingType.Sale,
                    Rooms = 2, Bathrooms = 2, Area = 130m,
                    Status = PropertyStatus.Approved, AgentId = sellerIds[2],
                    CreatedAt = DateTime.UtcNow.AddDays(-1)
                },
            };

            context.Properties.AddRange(properties);
            await context.SaveChangesAsync();

            // Add images for each property using Unsplash URLs
            var imageUrls = new Dictionary<int, string[]>();
            for (int i = 0; i < properties.Count; i++)
            {
                var pid = properties[i].Id;
                imageUrls[pid] = GetImagesForIndex(i);
            }

            foreach (var kvp in imageUrls)
            {
                foreach (var url in kvp.Value)
                {
                    context.PropertyImages.Add(new PropertyImage { PropertyId = kvp.Key, ImageUrl = url });
                }
            }
            await context.SaveChangesAsync();
        }

        private static string[] GetImagesForIndex(int index)
        {
            return index switch
            {
                0 => new[] // شقة التجمع
                {
                    "https://images.unsplash.com/photo-1545324418-cc1a3fa10c00?w=800&h=600&fit=crop",
                    "https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?w=800&h=600&fit=crop",
                    "https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?w=800&h=600&fit=crop",
                },
                1 => new[] // فيلا الشيخ زايد
                {
                    "https://images.unsplash.com/photo-1613490493576-7fde63acd811?w=800&h=600&fit=crop",
                    "https://images.unsplash.com/photo-1600596542815-ffad4c1539a9?w=800&h=600&fit=crop",
                    "https://images.unsplash.com/photo-1600585154340-be6161a56a0c?w=800&h=600&fit=crop",
                },
                2 => new[] // استوديو المعادي
                {
                    "https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?w=800&h=600&fit=crop",
                    "https://images.unsplash.com/photo-1560448075-bb485b067938?w=800&h=600&fit=crop",
                },
                3 => new[] // مكتب وسط البلد
                {
                    "https://images.unsplash.com/photo-1497366216548-37526070297c?w=800&h=600&fit=crop",
                    "https://images.unsplash.com/photo-1497366811353-6870744d04b2?w=800&h=600&fit=crop",
                },
                4 => new[] // شقة الإسكندرية
                {
                    "https://images.unsplash.com/photo-1512917774080-9991f1c4c750?w=800&h=600&fit=crop",
                    "https://images.unsplash.com/photo-1484154218962-a197022b5858?w=800&h=600&fit=crop",
                    "https://images.unsplash.com/photo-1574362848149-11496d93a7c7?w=800&h=600&fit=crop",
                },
                5 => new[] // أرض العاصمة الإدارية
                {
                    "https://images.unsplash.com/photo-1500382017468-9049fed747ef?w=800&h=600&fit=crop",
                    "https://images.unsplash.com/photo-1628624747186-a941c476b7ef?w=800&h=600&fit=crop",
                },
                6 => new[] // فيلا الجونة
                {
                    "https://images.unsplash.com/photo-1580587771525-78b9dba3b914?w=800&h=600&fit=crop",
                    "https://images.unsplash.com/photo-1600607687939-ce8a6c25118c?w=800&h=600&fit=crop",
                    "https://images.unsplash.com/photo-1600566753190-17f0baa2a6c3?w=800&h=600&fit=crop",
                },
                7 => new[] // دوبلكس مدينة نصر
                {
                    "https://images.unsplash.com/photo-1493809842364-78817add7ffb?w=800&h=600&fit=crop",
                    "https://images.unsplash.com/photo-1560185007-cde436f6a4d0?w=800&h=600&fit=crop",
                },
                8 => new[] // شقة مصر الجديدة
                {
                    "https://images.unsplash.com/photo-1460317442991-0ec209397118?w=800&h=600&fit=crop",
                    "https://images.unsplash.com/photo-1505691938895-1758d7feb511?w=800&h=600&fit=crop",
                },
                9 => new[] // مكتب سمارت فيليج
                {
                    "https://images.unsplash.com/photo-1504384308090-c894fdcc538d?w=800&h=600&fit=crop",
                    "https://images.unsplash.com/photo-1556761175-4b46a572b786?w=800&h=600&fit=crop",
                },
                10 => new[] // شقة المنصورة
                {
                    "https://images.unsplash.com/photo-1570129477492-45c003edd2be?w=800&h=600&fit=crop",
                    "https://images.unsplash.com/photo-1583608205776-bfd35f0d9f83?w=800&h=600&fit=crop",
                },
                11 => new[] // شاليه الساحل
                {
                    "https://images.unsplash.com/photo-1499793983690-e29da59ef1c2?w=800&h=600&fit=crop",
                    "https://images.unsplash.com/photo-1507525428034-b723cf961d3e?w=800&h=600&fit=crop",
                    "https://images.unsplash.com/photo-1520250497591-112f2f40a3f4?w=800&h=600&fit=crop",
                },
                _ => new[] { "https://images.unsplash.com/photo-1564013799919-ab600027ffc6?w=800&h=600&fit=crop" }
            };
        }
    }
}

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
            var userManager  = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var context      = serviceProvider.GetRequiredService<ApplicationDbContext>();

            // ── 1. Seed roles ────────────────────────────────────────────────
            string[] roles = { "Admin", "Agent", "User" };
            foreach (var role in roles)
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));

            // ── 2. Seed Admin ────────────────────────────────────────────────
            var adminEmail = "admin@darestate.com";
            var adminUser  = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName       = adminEmail,
                    Email          = adminEmail,
                    FullName       = "System Administrator",
                    EmailConfirmed = true,
                    CreatedAt      = DateTime.UtcNow
                };
                var result = await userManager.CreateAsync(adminUser, "Admin@123");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(adminUser, "Admin");
            }

            // ── 3. Seed Agent accounts ───────────────────────────────────────
            async Task<ApplicationUser> EnsureAgent(string email, string name, string password)
            {
                var user = await userManager.FindByEmailAsync(email);
                if (user == null)
                {
                    user = new ApplicationUser
                    {
                        UserName       = email,
                        Email          = email,
                        FullName       = name,
                        EmailConfirmed = true,
                        CreatedAt      = DateTime.UtcNow,
                        ProfileImageUrl = $"https://ui-avatars.com/api/?name={Uri.EscapeDataString(name)}&background=4f46e5&color=fff&size=200"
                    };
                    var r = await userManager.CreateAsync(user, password);
                    if (r.Succeeded)
                        await userManager.AddToRoleAsync(user, "Agent");
                }
                return user;
            }

            var agent1 = await EnsureAgent("james.carter@darestate.com",   "James Carter",   "Agent@123");
            var agent2 = await EnsureAgent("sarah.mitchell@darestate.com", "Sarah Mitchell", "Agent@123");

            // ── 4. Clear old property data then seed fresh ───────────────────
            if (await context.Properties.AnyAsync())
            {
                context.PropertyImages.RemoveRange(context.PropertyImages);
                context.Favorites.RemoveRange(context.Favorites);
                context.Messages.RemoveRange(context.Messages);
                context.Properties.RemoveRange(context.Properties);
                await context.SaveChangesAsync();
            }

            // ── 5. Property seed data with real Unsplash photos ─────────────
            var now = DateTime.UtcNow;

            var properties = new List<(Property prop, string[] imageUrls)>
            {
                // ─── Apartments ────────────────────────────────────────────
                (new Property
                {
                    Title        = "Modern Luxury Apartment in Downtown",
                    Description  = "Stunning high-rise apartment with panoramic city views. Features an open-plan kitchen, floor-to-ceiling windows, and premium finishes throughout. Building amenities include a rooftop pool, 24-hour concierge, and private parking.",
                    Price        = 850_000m,
                    Location     = "New York",
                    Address      = "220 E 42nd St, New York, NY 10017",
                    PropertyType = PropertyType.Apartment,
                    ListingType  = ListingType.Sale,
                    Rooms        = 3,
                    Bathrooms    = 2,
                    Area         = 145m,
                    Status       = PropertyStatus.Approved,
                    AgentId      = agent1.Id,
                    CreatedAt    = now.AddDays(-30)
                },
                new[]
                {
                    "https://images.unsplash.com/photo-1545324418-cc1a3fa10c00?w=800&q=80",
                    "https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?w=800&q=80",
                    "https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?w=800&q=80"
                }),

                (new Property
                {
                    Title        = "Cozy Studio in the Heart of Paris",
                    Description  = "Charming Haussmann-style studio apartment located steps from the Eiffel Tower. Fully furnished with elegant décor, hardwood floors, and exposed stone walls. Perfect pied-à-terre or investment property.",
                    Price        = 3_200m,
                    Location     = "Paris",
                    Address      = "15 Rue de la Paix, 75001 Paris, France",
                    PropertyType = PropertyType.Studio,
                    ListingType  = ListingType.Rent,
                    Rooms        = 1,
                    Bathrooms    = 1,
                    Area         = 38m,
                    Status       = PropertyStatus.Approved,
                    AgentId      = agent2.Id,
                    CreatedAt    = now.AddDays(-25)
                },
                new[]
                {
                    "https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?w=800&q=80",
                    "https://images.unsplash.com/photo-1533090161767-e6ffed986c88?w=800&q=80"
                }),

                (new Property
                {
                    Title        = "Spacious Family Apartment with Garden",
                    Description  = "Bright and airy 4-bedroom apartment on the top floor of a modern residence. Features a large wraparound terrace with mature landscaping, gourmet kitchen, and a dedicated home office. Ideal for families.",
                    Price        = 1_250_000m,
                    Location     = "Dubai",
                    Address      = "Downtown Dubai, Sheikh Mohammed Bin Rashid Blvd",
                    PropertyType = PropertyType.Apartment,
                    ListingType  = ListingType.Sale,
                    Rooms        = 4,
                    Bathrooms    = 3,
                    Area         = 220m,
                    Status       = PropertyStatus.Approved,
                    AgentId      = agent1.Id,
                    CreatedAt    = now.AddDays(-20)
                },
                new[]
                {
                    "https://images.unsplash.com/photo-1512917774080-9991f1c4c750?w=800&q=80",
                    "https://images.unsplash.com/photo-1484154218962-a197022b5858?w=800&q=80",
                    "https://images.unsplash.com/photo-1558618666-fcd25c85cd64?w=800&q=80"
                }),

                // ─── Villas ────────────────────────────────────────────────
                (new Property
                {
                    Title        = "Beachfront Villa with Private Pool",
                    Description  = "An exceptional Mediterranean-style villa nestled on the shores of the Côte d'Azur. This magnificent property offers 5 en-suite bedrooms, a 25-metre private pool, wine cellar, home cinema, and direct beach access.",
                    Price        = 8_500_000m,
                    Location     = "Nice",
                    Address      = "Promenade des Anglais, 06000 Nice, France",
                    PropertyType = PropertyType.Villa,
                    ListingType  = ListingType.Sale,
                    Rooms        = 5,
                    Bathrooms    = 5,
                    Area         = 680m,
                    Status       = PropertyStatus.Approved,
                    AgentId      = agent2.Id,
                    CreatedAt    = now.AddDays(-45)
                },
                new[]
                {
                    "https://images.unsplash.com/photo-1613490493576-7fde63acd811?w=800&q=80",
                    "https://images.unsplash.com/photo-1499793983690-e29da59ef1c2?w=800&q=80",
                    "https://images.unsplash.com/photo-1578683010236-d716f9a3f461?w=800&q=80"
                }),

                (new Property
                {
                    Title        = "Contemporary Desert Villa",
                    Description  = "Breathtaking contemporary villa set against a dramatic desert backdrop. The open-plan living area flows seamlessly to an infinity pool overlooking the skyline. Features 4 bedrooms, a gourmet kitchen, and smart home automation throughout.",
                    Price        = 18_000m,
                    Location     = "Dubai",
                    Address      = "Emirates Hills, Dubai, UAE",
                    PropertyType = PropertyType.Villa,
                    ListingType  = ListingType.Rent,
                    Rooms        = 4,
                    Bathrooms    = 4,
                    Area         = 450m,
                    Status       = PropertyStatus.Approved,
                    AgentId      = agent1.Id,
                    CreatedAt    = now.AddDays(-15)
                },
                new[]
                {
                    "https://images.unsplash.com/photo-1564013799919-ab600027ffc6?w=800&q=80",
                    "https://images.unsplash.com/photo-1600585154340-be6161a56a0c?w=800&q=80",
                    "https://images.unsplash.com/photo-1600566753086-00f18fb6b3ea?w=800&q=80"
                }),

                // ─── Offices ───────────────────────────────────────────────
                (new Property
                {
                    Title        = "Premium Office Suite – Financial District",
                    Description  = "Grade-A office space in a prestigious tower within the Financial District. The floor plate provides an efficient open-plan layout with a private boardroom, kitchen, and stunning harbour views. 24/7 security and on-site parking included.",
                    Price        = 12_500m,
                    Location     = "London",
                    Address      = "1 Canada Square, Canary Wharf, London E14 5AB",
                    PropertyType = PropertyType.Office,
                    ListingType  = ListingType.Rent,
                    Rooms        = 0,
                    Bathrooms    = 2,
                    Area         = 320m,
                    Status       = PropertyStatus.Approved,
                    AgentId      = agent2.Id,
                    CreatedAt    = now.AddDays(-10)
                },
                new[]
                {
                    "https://images.unsplash.com/photo-1497366216548-37526070297c?w=800&q=80",
                    "https://images.unsplash.com/photo-1497366811353-6870744d04b2?w=800&q=80"
                }),

                (new Property
                {
                    Title        = "Modern Co-Working Office Space",
                    Description  = "Flexible and fully furnished co-working office in a vibrant creative hub. Includes dedicated desks, private meeting rooms, high-speed internet, a fully equipped kitchen, and reception services. Ideal for startups and growing teams.",
                    Price        = 3_800m,
                    Location     = "New York",
                    Address      = "WeWork, 524 Broadway, New York, NY 10012",
                    PropertyType = PropertyType.Office,
                    ListingType  = ListingType.Rent,
                    Rooms        = 0,
                    Bathrooms    = 2,
                    Area         = 180m,
                    Status       = PropertyStatus.Approved,
                    AgentId      = agent1.Id,
                    CreatedAt    = now.AddDays(-8)
                },
                new[]
                {
                    "https://images.unsplash.com/photo-1497366754035-f200968a6e72?w=800&q=80",
                    "https://images.unsplash.com/photo-1519389950473-47ba0277781c?w=800&q=80"
                }),

                // ─── Land ──────────────────────────────────────────────────
                (new Property
                {
                    Title        = "Prime Development Land – City Centre",
                    Description  = "A rare opportunity to acquire a cleared development site in the city centre with full planning permission granted for a 12-storey mixed-use development. The site benefits from excellent transport links and prominent road frontage.",
                    Price        = 4_200_000m,
                    Location     = "London",
                    Address      = "King's Cross, London N1C 4AX",
                    PropertyType = PropertyType.Land,
                    ListingType  = ListingType.Sale,
                    Rooms        = 0,
                    Bathrooms    = 0,
                    Area         = 1_200m,
                    Status       = PropertyStatus.Approved,
                    AgentId      = agent2.Id,
                    CreatedAt    = now.AddDays(-60)
                },
                new[]
                {
                    "https://images.unsplash.com/photo-1500382017468-9049fed747ef?w=800&q=80",
                    "https://images.unsplash.com/photo-1464822759023-fed622ff2c3b?w=800&q=80"
                }),

                (new Property
                {
                    Title        = "Agricultural Land with Mountain Views",
                    Description  = "Expansive agricultural land parcel with breathtaking mountain panoramas. Fertile soil with access to natural spring water. Suitable for farming, eco-tourism development, or an exclusive rural retreat. Electricity and road access available.",
                    Price        = 580_000m,
                    Location     = "Colorado",
                    Address      = "Rocky Mountain National Park Area, Colorado, USA",
                    PropertyType = PropertyType.Land,
                    ListingType  = ListingType.Sale,
                    Rooms        = 0,
                    Bathrooms    = 0,
                    Area         = 50_000m,
                    Status       = PropertyStatus.Approved,
                    AgentId      = agent1.Id,
                    CreatedAt    = now.AddDays(-50)
                },
                new[]
                {
                    "https://images.unsplash.com/photo-1500534314209-a25ddb2bd429?w=800&q=80",
                    "https://images.unsplash.com/photo-1506905925346-21bda4d32df4?w=800&q=80"
                }),

                // ─── More Villas & Apartments ──────────────────────────────
                (new Property
                {
                    Title        = "Tropical Hillside Villa – Bali",
                    Description  = "An enchanting 3-bedroom villa perched on a lush hillside in Ubud, Bali. Featuring a traditional Joglo pavilion design, private jungle infinity pool, outdoor dining terrace, and dedicated staff including a chef and housekeeper.",
                    Price        = 950_000m,
                    Location     = "Bali",
                    Address      = "Jl. Raya Ubud, Ubud, Gianyar, Bali 80571, Indonesia",
                    PropertyType = PropertyType.Villa,
                    ListingType  = ListingType.Sale,
                    Rooms        = 3,
                    Bathrooms    = 3,
                    Area         = 380m,
                    Status       = PropertyStatus.Approved,
                    AgentId      = agent2.Id,
                    CreatedAt    = now.AddDays(-35)
                },
                new[]
                {
                    "https://images.unsplash.com/photo-1518780664697-55e3ad937233?w=800&q=80",
                    "https://images.unsplash.com/photo-1566073771259-6a8506099945?w=800&q=80",
                    "https://images.unsplash.com/photo-1571896349842-33c89424de2d?w=800&q=80"
                }),

                (new Property
                {
                    Title        = "Sky Penthouse with Rooftop Terrace",
                    Description  = "Exclusive full-floor penthouse occupying the 47th floor of a landmark tower. This extraordinary home features 5 bedrooms, a private rooftop terrace with outdoor kitchen, gymnasium, and a dedicated butler's pantry. Truly one of a kind.",
                    Price        = 15_000_000m,
                    Location     = "Dubai",
                    Address      = "Burj Khalifa District, Dubai, UAE",
                    PropertyType = PropertyType.Apartment,
                    ListingType  = ListingType.Sale,
                    Rooms        = 5,
                    Bathrooms    = 6,
                    Area         = 900m,
                    Status       = PropertyStatus.Approved,
                    AgentId      = agent1.Id,
                    CreatedAt    = now.AddDays(-5)
                },
                new[]
                {
                    "https://images.unsplash.com/photo-1567767292278-a4f21aa2d36e?w=800&q=80",
                    "https://images.unsplash.com/photo-1531971589569-0d9370cbe1e5?w=800&q=80",
                    "https://images.unsplash.com/photo-1604014237800-1c9102c219da?w=800&q=80"
                }),

                (new Property
                {
                    Title        = "Boutique Studio near Central Park",
                    Description  = "A meticulously renovated studio apartment just two blocks from Central Park. Features exposed brick walls, a chef's kitchen with marble countertops, custom built-ins, and Juliet balcony. Building has a doorman and fitness centre.",
                    Price        = 4_500m,
                    Location     = "New York",
                    Address      = "100 W 72nd St, New York, NY 10023",
                    PropertyType = PropertyType.Studio,
                    ListingType  = ListingType.Rent,
                    Rooms        = 1,
                    Bathrooms    = 1,
                    Area         = 55m,
                    Status       = PropertyStatus.Approved,
                    AgentId      = agent2.Id,
                    CreatedAt    = now.AddDays(-3)
                },
                new[]
                {
                    "https://images.unsplash.com/photo-1493809842364-78817add7ffb?w=800&q=80",
                    "https://images.unsplash.com/photo-1585421514738-01798e348b17?w=800&q=80"
                }),
            };

            foreach (var (prop, imageUrls) in properties)
            {
                context.Properties.Add(prop);
                await context.SaveChangesAsync();   // get the new Id

                foreach (var url in imageUrls)
                {
                    context.PropertyImages.Add(new PropertyImage
                    {
                        PropertyId = prop.Id,
                        ImageUrl   = url
                    });
                }
            }

            await context.SaveChangesAsync();
        }
    }
}

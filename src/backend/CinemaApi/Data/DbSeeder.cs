using CinemaApi.Models;
using CinemaApi.Services;
using Microsoft.EntityFrameworkCore;

namespace CinemaApi.Data;

// Yalnızca Development ortamında çalışır: örnek kullanıcı, salon, film ve seans ekler.
// Örnek kullanıcı şifreleri koda yazılmaz; appsettings.Development.json içindeki
// "Seed" bölümünden okunur. Bölüm yoksa örnek kullanıcılar eklenmez.
public static class DbSeeder
{
    private static readonly TimeOnly[] Times =
    {
        new(11, 0), new(14, 0), new(17, 30), new(20, 45)
    };

    public static async Task SeedAsync(CinemaDbContext db, IConfiguration config)
    {
        var adminPassword = config["Seed:AdminPassword"];
        var userPassword = config["Seed:UserPassword"];

        if (!await db.Users.AnyAsync() &&
            !string.IsNullOrWhiteSpace(adminPassword) && !string.IsNullOrWhiteSpace(userPassword))
        {
            db.Users.AddRange(
                new User { Name = "Yönetici", Email = "admin@example.com", Role = Roles.Admin,
                           PasswordHash = BCrypt.Net.BCrypt.HashPassword(adminPassword) },
                new User { Name = "Deniz Öğrenci", Email = "ogrenci@example.com", Role = Roles.User,
                           PasswordHash = BCrypt.Net.BCrypt.HashPassword(userPassword) });
        }

        if (!await db.Halls.AnyAsync())
        {
            db.Halls.AddRange(
                new Hall { Name = "Salon 1" }, new Hall { Name = "Salon 2" }, new Hall { Name = "Salon 3" });
        }

        if (!await db.Movies.AnyAsync())
        {
            db.Movies.AddRange(
                M("Gece Yarısı Treni", "Gerilim", 118, "13+", "#8c5a2b", "Son sefere binen bir grup yolcu, vagonlardan birinde saklanan sırrı çözmek zorunda kalır."),
                M("Kahve Kokulu Sokaklar", "Romantik Komedi", 104, "Genel", "#b08a5f", "İstanbul'un arka sokaklarında açılan küçük bir kafe, iki yabancının hayatını değiştirir."),
                M("Toprağın Çocukları", "Dram", 132, "7+", "#7a5a3a", "Anadolu'da üç kuşaktan bir ailenin, bağ bozumu mevsiminde yüzleşmesi."),
                M("Yıldız Tozu Yolculuğu", "Bilim Kurgu", 141, "13+", "#9c7a52", "Küçük bir mürettebat, kaybolan bir kolonin izini sürmek için galaksinin kıyısına gider."),
                M("Minik Kaşifler", "Animasyon", 92, "Genel", "#c49a6c", "Bahçedeki karıncalar, evin duvarlarının ardındaki gizli dünyayı keşfe çıkar."),
                M("Son Perde", "Dram", 110, "15+", "#6b4a2c", "Kapanmak üzere olan eski bir tiyatroda, oyuncular son gösteri için bir araya gelir."));
        }

        await db.SaveChangesAsync();   // film ve salon Id'lerinin oluşması için

        if (!await db.Showtimes.AnyAsync())
        {
            var movies = await db.Movies.OrderBy(m => m.Id).ToListAsync();
            var halls = await db.Halls.OrderBy(h => h.Id).ToListAsync();
            var today = TimeHelper.Today;

            // Haftanın her günü (bugünden itibaren 7 gün) seans. Her film günde 2 seans;
            // salon-saat çakışması olmaz (3 salon x 4 saat = 12 seans/gün).
            for (var day = 0; day < 7; day++)
            {
                for (var k = 0; k < movies.Count && k < 6; k++)
                {
                    var hall = halls[k % halls.Count];
                    var slots = k < 3 ? new[] { Times[0], Times[2] } : new[] { Times[1], Times[3] };
                    foreach (var t in slots)
                        db.Showtimes.Add(new Showtime { MovieId = movies[k].Id, HallId = hall.Id, ShowDate = today.AddDays(day), StartTime = t });
                }
            }
            await db.SaveChangesAsync();
        }
    }

    private static Movie M(string title, string genre, int minutes, string rating, string color, string synopsis) => new()
    {
        Title = title, Genre = genre, DurationMinutes = minutes, AgeRating = rating, PosterColor = color, Synopsis = synopsis
    };
}

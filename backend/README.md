# Kahve Sineması – Arka Uç (REST API, Veritabanı, Kimlik Doğrulama)

ASP.NET Core 8 Web API + Entity Framework Core + PostgreSQL. Ön yüz (React) ile aynı fiyat kurallarını kullanır.

## Klasör yapısı
```
backend/
├── db/schema.sql              # PostgreSQL şema betiği (6 tablo, FK ilişkileri)
└── CinemaApi/
    ├── Controllers/           # Auth, Movies, Halls, Showtimes, Reservations
    ├── Models/                # EF Core varlıkları
    ├── Data/                  # CinemaDbContext, DbSeeder (örnek veri)
    ├── Dtos/                  # İstek/yanıt modelleri ve doğrulama kuralları
    ├── Services/              # TokenService (JWT), Pricing (fiyat kuralları), TimeHelper
    ├── Program.cs             # JWT, CORS, Swagger, bağımlılık ayarları
    └── CinemaApi.http         # Örnek istekler
```

## Kurulum ve çalıştırma
Gereksinimler: .NET 8 SDK, PostgreSQL 14+.

```bash
# 1) Veritabanını oluştur ve şemayı yükle
createdb -U postgres cinema_db
psql -U postgres -d cinema_db -f backend/db/schema.sql

# 2) Gizli bilgileri user-secrets ile ver (dosyaya veya Git'e yazılmaz)
cd backend/CinemaApi
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=cinema_db;Username=postgres;Password=SIFRENIZ"
dotnet user-secrets set "Jwt:Key" "en-az-32-karakterlik-rastgele-uzun-bir-anahtar-yazin"

# 3) Çalıştır (http://localhost:5000)
dotnet run
```
- Swagger arayüzü: `http://localhost:5000/swagger` (sağ üstteki **Authorize** düğmesine token yapıştırılır).
- Development ortamında ilk çalıştırmada örnek kullanıcı, 3 salon, 6 film ve önümüzdeki 7 gün için seanslar otomatik eklenir.
- Ortam değişkeni ile de verilebilir: `ConnectionStrings__Default`, `Jwt__Key`.

## Veritabanı (6 tablo)
| Tablo | Açıklama | Önemli ilişkiler |
|---|---|---|
| `users` | Kullanıcılar, bcrypt hash'li şifre, rol (Admin/User) | – |
| `movies` | Filmler | – |
| `halls` | Salonlar (kapasite 100) | – |
| `showtimes` | Seanslar (film + salon + gün + saat) | FK → movies (CASCADE), halls (RESTRICT) |
| `reservations` | Rezervasyonlar | FK → users, showtimes |
| `reservation_seats` | Rezervasyondaki koltuklar/biletler | FK → reservations (CASCADE), showtimes |

Öne çıkan kısıtlar: e-posta tekil; aynı salonda aynı gün/saatte tek seans; `(showtime_id, seat_row, seat_number)` tekil olduğu için **aynı koltuk aynı seansta iki kez satılamaz**; koltuk sırası A–J, numara 1–10.

## Kimlik doğrulama ve yetkilendirme
- Kayıt (`/api/auth/register`) ve giriş (`/api/auth/login`); şifreler **bcrypt** ile hash'lenir, düz metin saklanmaz.
- Giriş başarılı olunca **JWT** döner (varsayılan 120 dk). İstekler `Authorization: Bearer <token>` başlığıyla yapılır.
- İki rol: **Admin** ve **User**. Kayıt olan herkes `User` olur; Admin yalnızca örnek veriyle gelir.
- Yetki: film/seans ekleme-güncelleme-silme ve tüm rezervasyonları listeleme **Admin**'e; rezervasyon yapma/görme/iptal etme giriş yapmış kullanıcıya (başkasının rezervasyonuna erişilemez, Admin hariç) aittir.

## REST API uç noktaları (18 uç nokta)
| Metot | Adres | Yetki | Durum kodları |
|---|---|---|---|
| POST | `/api/auth/register` | Herkes | 201, 400, 409 |
| POST | `/api/auth/login` | Herkes | 200, 400, 401 |
| GET | `/api/auth/me` | Giriş | 200, 401 |
| GET | `/api/movies?search=&genre=` | Herkes | 200 |
| GET | `/api/movies/{id}` | Herkes | 200, 404 |
| POST | `/api/movies` | Admin | 201, 400, 401, 403 |
| PUT | `/api/movies/{id}` | Admin | 200, 400, 401, 403, 404 |
| DELETE | `/api/movies/{id}` | Admin | 204, 401, 403, 404, 409 |
| GET | `/api/halls` | Herkes | 200 |
| GET | `/api/showtimes?movieId=&date=` | Herkes | 200 |
| GET | `/api/showtimes/{id}` | Herkes | 200, 404 |
| POST | `/api/showtimes` | Admin | 201, 400, 401, 403, 404, 409 |
| DELETE | `/api/showtimes/{id}` | Admin | 204, 401, 403, 404, 409 |
| POST | `/api/reservations` | Giriş | 201, 400, 401, 404, 409 |
| GET | `/api/reservations/mine` | Giriş | 200, 401 |
| GET | `/api/reservations` | Admin | 200, 401, 403 |
| GET | `/api/reservations/{id}` | Sahibi/Admin | 200, 401, 403, 404 |
| DELETE | `/api/reservations/{id}` | Sahibi/Admin | 204, 400, 401, 403, 404 |

Durum kodu anlamları: 400 doğrulama/iş kuralı hatası, 401 token yok/geçersiz, 403 rolün yetkisi yok, 404 kayıt bulunamadı, 409 çakışma (dolu koltuk, tekrar eden kayıt).

## İş kuralları (sunucuda uygulanır)
- Çarşamba halk günü tüm biletler **250 TL**; diğer günler öğrenci **360 TL**, tam **390 TL**.
- Her bilete **15 TL hizmet bedeli** eklenir. Fiyatı istemci değil sunucu hesaplar.
- Salon 100 kişilik (A–J × 1–10); tek rezervasyonda en fazla 8 koltuk.
- Başlamış seans için rezervasyon yapılamaz ve iptal edilemez.

## Örnek kullanıcılar (yalnızca Development örnek verisi)
| Rol | E-posta | Şifre |
|---|---|---|
| Admin | `admin@example.com` | `Admin123!` |
| User | `ogrenci@example.com` | `Demo123!` |

## Yapay zekâ aracı kullanımı
Bu arka uç bölümünün ilk taslağı Claude (Anthropic) ile hazırlanmıştır. Kod tarafımca incelenip çalıştırılarak test edilmelidir.

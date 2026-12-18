# Aşama 5 ve 6 – README'ye eklenecek bölümler

> Bu dosya teslim edilmez. Aşağıdaki bölümleri ana `README.md` dosyasına kopyala.

## Güvenlik

| Gereksinim | Nasıl karşılandı | Dosya |
|---|---|---|
| SQL Injection | Tüm veritabanı işlemleri Entity Framework Core (LINQ) ile yapılır; değerler SQL'e **parametre** olarak gider, ham SQL (`FromSqlRaw`) kullanılmaz. Arama metnindeki `% _ \` karakterleri ayrıca kaçırılır. | `Controllers/*`, `Services/SearchEscaper.cs` |
| Sunucu tarafı girdi doğrulama | Tüm istekler ayrı DTO sınıflarıyla alınır (Id gibi alanlar istemciden değiştirilemez). Zorunluluk, uzunluk, aralık, e-posta, şifre kuralı, izin verilen değer listeleri (tür, yaş sınırı, sıralama alanı) ve `SafeText` kuralı sunucuda denetlenir; hatalı istek `400` döner. İstek gövdesi 1 MB ile sınırlıdır. Şifre 8-72 karakter (bcrypt sınırı). | `Dtos/*`, `Validation/SafeTextAttribute.cs`, `Program.cs` |
| XSS – çıktı kodlama | 1) `SafeText` kuralı metin alanlarında `<` `>` ve kontrol karakterlerini reddeder. 2) API'nin JSON çıktısı `JavaScriptEncoder` ile kodlanır (`<` → `\u003C`). 3) React, ekrana yazılan tüm metni otomatik HTML-kodlar; projede `dangerouslySetInnerHTML` kullanılmaz. Arama parametreleri `URLSearchParams` ile kodlanır. | `Program.cs`, `Validation/`, `src/` |
| Gizli bilgiler | Veritabanı şifresi ve JWT anahtarı koda/Git'e yazılmaz: `dotnet user-secrets` veya ortam değişkeni ile verilir. `appsettings.json` içinde yalnızca boş/örnek değer vardır. Örnek kullanıcı şifreleri koda gömülü değildir, `appsettings.Development.json` içindeki `Seed` bölümünden okunur. `.env` dosyaları `.gitignore` ile dışarıda tutulur, yalnızca `.env.example` Git'e girer. | `appsettings*.json`, `.env.example`, `.gitignore`, `DbSeeder.cs` |
| Hata sızıntısı | Üretimde beklenmeyen hatalar ayrıntısız (stack trace içermeyen) `500` ProblemDetails olarak döner. | `Program.cs` |

### Güvenlik testleri
`backend/CinemaApi/CinemaApi.http` dosyasında hazır istekler var:
- `<script>` içeren film adı → **400**
- Geçersiz tür / süre → **400**
- `?search=' OR 1=1 --` → **200, boş liste** (düz metin olarak aranır)
- Token olmadan film ekleme → **401**
- Zayıf şifreyle kayıt → **400**

## Liste işlemleri (arama, filtreleme, sıralama, sayfalama)

Ana liste = film listesi. İşlemler **sunucuda** yapılır; yalnızca istenen sayfa veritabanından çekilir.

`GET /api/movies?search=&genre=&sort=&order=&page=&pageSize=`

| Parametre | Açıklama | Varsayılan / sınır |
|---|---|---|
| `search` | Başlık veya özette arama (büyük/küçük harf duyarsız) | en fazla 100 karakter |
| `genre` | Tür filtresi | – |
| `sort` | `title`, `duration`, `newest` | `title` |
| `order` | `asc`, `desc` | `asc` |
| `page` | Sayfa numarası | 1 |
| `pageSize` | Sayfa başına kayıt | 10 (en fazla 50) |

Yanıt:
```json
{ "items": [ ... ], "page": 1, "pageSize": 6, "totalCount": 14, "totalPages": 3, "hasPrevious": false, "hasNext": true }
```
Geçersiz parametre (ör. `pageSize=500`, `sort=password`) → **400**.

`GET /api/reservations/mine` ve `GET /api/reservations` (Admin) de `page` ve `pageSize` ile sayfalıdır.

**Ön yüz:** Film listesi sayfasında arama kutusu (350 ms gecikmeli), tür filtresi, sıralama, sayfa numaraları ve Önceki/Sonraki düğmeleri vardır. Durum adres çubuğunda tutulur (`/filmler?q=kahve&tur=Dram&sayfa=2`), bu yüzden sayfa yenilenince veya adres paylaşılınca liste aynı kalır. API çalışmıyorsa aynı kurallarla örnek veri gösterilir ve bilgi mesajı çıkar.

### API'yi ön yüze bağlama
Proje kökünde `.env.example` dosyasını `.env` olarak kopyala (adres `http://localhost:5000`). Önce API'yi (`dotnet run`), sonra ön yüzü (`npm run dev`) çalıştır.

## Yapay zekâ aracı kullanımı (ekle)
Güvenlik sertleştirmesi ve liste işlemleri (sayfalama, arama/filtreleme) kodunun ilk taslağı Claude (Anthropic) ile hazırlanmış; tarafımca incelenip test edilmiştir.

# Kahve Sineması – Sinema Seans ve Koltuk Seçimi

**BMB315 Web Programlama dönem ödevi** – Hilal Orman (1240606050)

Bu depo ödevin **ön yüz (front-end)** bölümünü içerir. Arka uç (ASP.NET Core Web API, EF Core, PostgreSQL / SQL Server, kimlik doğrulama, rate limiting + güvenlik sertleştirme, test) sonraki haftalarda eklenecektir. Şu an veri ve giriş işlemleri **geçici (mock)** olarak tarayıcıda (`localStorage`) tutulur.

## Kullanılan teknolojiler
- React 18 + React Router 6
- Vite 5 (geliştirme sunucusu ve derleme)
- Semantik HTML5, saf CSS (duyarlı tasarım, CSS değişkenleri)
- Planlanan arka uç: ASP.NET Core Web API, EF Core, PostgreSQL / SQL Server

## Kurulum ve çalıştırma
Gereksinim: Node.js 18 veya üzeri.

```bash
npm install
npm run dev      # http://localhost:5173
npm run build    # üretim derlemesi (dist/ klasörü Git'e alınmaz)
```

## Ekranlar (4 ekran)
| Ekran | Adres |
|---|---|
| Giriş | `/giris` |
| Film listesi | `/filmler` |
| Film detayı (gün, seans, koltuk seçimi, fiyat özeti) | `/filmler/:id` |
| Film ekleme / düzenleme (yalnızca yönetici) | `/yonetim/film/yeni`, `/yonetim/film/:id/duzenle` |

## İş kuralları
- Haftanın her günü bilet alınabilir (bugünden itibaren 7 gün, günde 4 seans).
- **Çarşamba halk günü:** tüm biletler **250 TL**.
- Diğer günler: **öğrenci 360 TL**, **tam 390 TL**.
- Her bilete **15 TL hizmet bedeli** eklenir.
- Her salon **100 kişilik** (10 sıra × 10 koltuk). Tek seferde en fazla 8 koltuk seçilebilir.

## Örnek kullanıcı bilgileri
| Rol | E-posta | Şifre |
|---|---|---|
| Kullanıcı | `ogrenci@example.com` | `Demo123!` |
| Yönetici | `admin@example.com` | `Admin123!` |

> Bu hesaplar yalnızca ön yüz aşaması için örnektir; gerçek kimlik doğrulama arka uçta yapılacaktır.

## Erişilebilirlik ve duyarlılık
Semantik etiketler (`header`, `nav`, `main`, `section`, `article`, `aside`, `footer`), "ana içeriğe geç" bağlantısı, görünür odak çerçevesi, form etiketleri ve hata mesajları, ekran okuyucu için koltuk etiketleri, mobil/tablet/masaüstü kırılım noktaları ve `prefers-reduced-motion` desteği bulunur.

## Ekran görüntüleri
<!-- Ekran görüntülerini docs/ekran-goruntuleri/ klasörüne ekleyip aşağıdaki satırları açın -->
<!--
![Giriş](docs/ekran-goruntuleri/giris.png)
![Film listesi](docs/ekran-goruntuleri/liste.png)
![Film detayı ve koltuk seçimi](docs/ekran-goruntuleri/detay.png)
![Film ekleme](docs/ekran-goruntuleri/ekleme.png)
-->

## Yapay zekâ aracı kullanımı
Bu ön yüz bölümünün ilk taslağı (React bileşenleri, CSS ve iskelet) **Claude (Anthropic)** yapay zekâ asistanı ile hazırlanmıştır. Tasarım gereksinimleri (açık kahverengi tema, fiyat kuralları, salon kapasitesi) tarafımca belirlenmiştir. Kod tarafımca incelenip çalıştırılmış ve sonraki aşamalarda geliştirilecektir.

# CarBook - Araç Kiralama Platformu

Ziyaretçilerin lokasyona göre müsait araçları listeleyip rezervasyon oluşturabildiği, yöneticilerin de araçları, fiyatları, blog yazılarını ve site içeriğini panelden yönetebildiği bir araç kiralama uygulaması.

Backend tarafında **ASP.NET Core 8 Web API**, **Onion Architecture** ve **CQRS + MediatR**; arayüz tarafında API'yi tüketen bir **ASP.NET Core MVC** projesi kullandım.

> *A car rental platform built with ASP.NET Core 8 Web API, Onion Architecture, CQRS + MediatR, EF Core and JWT on the backend, and an ASP.NET Core MVC front end with an admin panel that consumes the API.*

---

## İçindekiler

- [Proje hakkında](#proje-hakkında)
- [Özellikler](#özellikler)
- [Kullanılan teknolojiler](#kullanılan-teknolojiler)
- [Mimari](#mimari)
- [Klasör yapısı](#klasör-yapısı)
- [Kurulum](#kurulum)
- [API uç noktaları](#api-uç-noktaları)
- [Ekran görüntüleri](#ekran-görüntüleri)
- [Bu projede öğrendiklerim](#bu-projede-öğrendiklerim)

---

## Proje hakkında

CarBook, Onion Architecture ve CQRS'i gerçek bir senaryo üzerinde uygulamak için üzerinde çalıştığım bir araç kiralama projesi. Bu sürümde mimariyi (Onion Architecture, CQRS, MediatR, Repository) koruyup projeyi elden geçirdim: güvenlik açıklarını kapattım, şablondan kalan sabit içerikleri veritabanına bağladım ve uygulamanın baştan sona hatasız dolaşılabilmesi için eksik kalan yerleri tamamladım.

Kodun içinde bol yorum satırı var. Bunlar projeyi geliştirirken aldığım notlar: bir şeyin neden öyle yapıldığını, nerede hata bulduğumu ve nasıl düzelttiğimi yazdım.

## Özellikler

### Ziyaretçi tarafı
- **Lokasyona göre araç arama:** Ana sayfadaki formdan alış lokasyonu seçilince o lokasyonda müsait olan araçlar günlük fiyatlarıyla listeleniyor.
- **Araç detayı:** Teknik bilgiler, araca tanımlı özellikler, açıklama ve müşteri değerlendirmeleri. Değerlendirme sayısı, ortalama puan ve puan dağılımı o aracın gerçek değerlendirmelerinden hesaplanıyor.
- **Fiyat listesi:** Her aracın günlük, haftalık ve aylık kiralama ücreti tek tabloda.
- **Rezervasyon formu:** Araç, alış ve bırakış lokasyonu seçilerek rezervasyon oluşturuluyor.
- **Blog:** Yazı listesi, yazı detayı, yazar bilgisi, etiketler, yorumlar ve yorum ekleme. Kategoriler yanlarında yazı sayısıyla listeleniyor; kategoriye tıklanınca liste süzülüyor.
- **Kayıt ve giriş:** Şifreler PBKDF2 ile hash'lenerek saklanıyor. Hatalı girişte ve kullanılmakta olan kullanıcı adıyla kayıtta kullanıcıya mesaj gösteriliyor.
- Hakkımızda, hizmetler, referanslar, iletişim bilgileri ve sosyal medya linkleri veritabanından geliyor.

### Yönetim paneli
- **Rol bazlı yetkilendirme:** Panel sayfaları ve API'deki bütün ekleme, güncelleme, silme uçları yalnızca `Admin` rolüne açık. Kontrol sadece arayüzde değil API tarafında da yapılıyor.
- **İstatistikler:** Araç, marka, lokasyon, blog ve yazar sayıları; ortalama günlük, haftalık ve aylık kiralama ücretleri; en çok araca sahip marka, en çok yorum alan yazı, yakıt ve vites türüne göre araç sayıları.
- Araç, marka, özellik, fiyat, lokasyon, blog, yazar, kategori, yorum, referans, hizmet, banner, hakkımızda, footer ve sosyal medya yönetimi (CRUD)
- Araçlara özellik atama ve özelliği açıp kapatma
- **SignalR:** Araç sayısını canlı gösteren örnek bir sayfa.

## Kullanılan teknolojiler

### Backend
| Teknoloji | Kullanım amacı |
|---|---|
| ASP.NET Core 8 Web API | REST API |
| Entity Framework Core 7 (SQL Server) | Veri erişimi, Code First, migration'lar |
| MediatR | CQRS: command, query ve handler'lar |
| FluentValidation | İstek doğrulama |
| JWT Bearer | Kimlik doğrulama ve rol bazlı yetkilendirme |
| SignalR | Canlı veri |
| Swagger | API dokümantasyonu |

### Arayüz
| Teknoloji | Kullanım amacı |
|---|---|
| ASP.NET Core 8 MVC | Site ve yönetim paneli |
| ViewComponent | Sayfa parçalarının kendi verisini çekmesi |
| IHttpClientFactory + DelegatingHandler | API istekleri ve token'ın isteklere otomatik eklenmesi |
| Cookie Authentication | API'den alınan JWT'nin oturumda saklanması |
| Bootstrap, jQuery, Chart.js | Arayüz bileşenleri |

## Mimari

```
            ┌──────────────────────────┐
            │  CarBook.WebUI (MVC)     │  Controller, ViewComponent, View
            └────────────┬─────────────┘
                         │ HTTP + JWT
            ┌────────────▼─────────────┐
            │  CarBook.WebApi          │  Controller'lar, middleware, SignalR hub
            └────────────┬─────────────┘
                         │ MediatR (Send) / handler
            ┌────────────▼─────────────┐
            │  CarBook.Application     │  Command / Query / Handler, arayüzler, validator
            └────────────┬─────────────┘
                         │ IRepository
            ┌────────────▼─────────────┐
            │  CarBook.Persistence     │  EF Core, DbContext, repository'ler, migration'lar
            └────────────┬─────────────┘
            ┌────────────▼─────────────┐
            │  CarBook.Domain          │  Entity'ler (hiçbir katmana bağımlı değil)
            └──────────────────────────┘
```

Projede CQRS iki farklı şekilde uygulanıyor ve ikisini yan yana görmek öğretici oldu:

- **Elle yazılmış CQRS** (About, Banner, Brand, Car, Category, Contact): Handler'lar düz sınıflar, controller her birini ayrı ayrı enjekte ediyor ve hepsi `Program.cs` içinde tek tek kaydediliyor.
- **MediatR ile CQRS** (geri kalan her şey): Controller yalnızca `IMediator` alıyor ve `mediator.Send(...)` çağırıyor; handler'lar assembly taranarak otomatik kaydediliyor.

Bir isteğin yolculuğu (örnek: lokasyona göre araç listesi):

1. Ziyaretçi ana sayfadaki formdan lokasyon seçer; `RentACarListController`, API'ye `GET /api/RentACars?locationID=1&available=true` isteği atar.
2. API'deki controller isteği MediatR'a iletir: `mediator.Send(new GetRentACarQuery { ... })`.
3. `GetRentACarQueryHandler`, repository üzerinden o lokasyondaki araçları marka ve fiyat bilgileriyle birlikte çeker.
4. Entity'ler sonuç sınıfına çevrilir; günlük fiyat, fiyat tipinin adına göre seçilir.
5. Arayüz dönen JSON'u DTO'ya çevirip listeyi gösterir.

## Klasör yapısı

```
├── Core
│   ├── CarBook.Domain          # Entity'ler: Car, Brand, Pricing, Reservation, Blog, AppUser...
│   └── CarBook.Application     # Features/CQRS ve Features/Mediator (Commands, Queries, Handlers, Results),
│                               # Interfaces, Validators, Tools (JWT, şifre hash'leme), Constants, Exceptions
├── Infrastructure
│   └── CarBook.Persistence     # CarBookContext, Migrations, Repositories
├── Presentation
│   └── CarBook.WebApi          # Program.cs, Controllers, Middlewares, Hubs
├── Frontends
│   ├── CarBook.WebUI           # Controllers, Areas/Admin, ViewComponents, Views, Handlers
│   └── CarBook.Dto             # Arayüzün kullandığı DTO sınıfları
└── docs/screenshots            # Ekran görüntüleri
```

## Kurulum

### Gereksinimler
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- SQL Server veya SQL Server LocalDB (Visual Studio ile geliyor)

### 1. Veritabanı bağlantısı

`Infrastructure/CarBook.Persistence/Context/CarBookContext.cs` içindeki bağlantı cümlesi LocalDB'ye göre ayarlı. Farklı bir sunucu kullanıyorsanız orayı düzenleyin.

### 2. JWT anahtarı

Anahtar güvenlik için repoda değil, **User Secrets** içinde tutuluyor. Proje klasöründe:

```bash
dotnet user-secrets set "JwtSettings:Key" "en-az-32-karakterlik-uzun-ve-rastgele-bir-anahtar" --project Presentation/CarBook.WebApi
```

Anahtar tanımlı değilse API açılırken bunu belirten bir hata verir.

### 3. Tabloların oluşturulması

```bash
dotnet ef database update --project Infrastructure/CarBook.Persistence --startup-project Presentation/CarBook.WebApi
```

Veritabanı boş oluşur. Uygulamanın çalışması için birkaç kaydın elle girilmesi gerekiyor:

- **Roller:** `AppRoles` tablosuna sırasıyla `Admin`, `Member`, `Visitor`, `Manager` kayıtlarını ekleyin (id'ler 1-4 olmalı; `RolesType` enum'ı bu değerleri kullanıyor).
- **Yönetici hesabı:** Siteden kayıt olan kullanıcı `Member` rolüyle açılır. Yönetim paneline girebilmek için `AppUsers` tablosunda kendi kaydınızın `AppRoleId` değerini 1 yapın.
- **Fiyat tipleri:** `Pricings` tablosundaki adlar `Günlük`, `Haftalık` ve `Aylık` olmalı; sorgular fiyat tipini bu adlarla eşleştiriyor.

Geri kalan içerik (markalar, araçlar, lokasyonlar, blog yazıları) yönetim panelinden girilir.

### 4. Çalıştırma

API ve arayüz birlikte çalışmalı; ikisini de `https` profiliyle başlatın (Visual Studio'da "Multiple startup projects").

```bash
dotnet run --project Presentation/CarBook.WebApi --launch-profile https
dotnet run --project Frontends/CarBook.WebUI --launch-profile https
```

- Site: `https://localhost:7154`
- API dokümantasyonu (Swagger): `https://localhost:7060/swagger`


## API uç noktaları

Bazı örnekler (tam liste Swagger arayüzünde):

| Metot | Adres | Açıklama | Yetki |
|---|---|---|---|
| POST | `/api/Login` | Giriş yapar, JWT döner | Herkes |
| POST | `/api/Registers` | Yeni üye kaydı | Herkes |
| GET | `/api/Cars/GetCarWithBrand` | Araçlar, marka ve günlük fiyatla | Herkes |
| GET | `/api/RentACars?locationID=1&available=true` | Lokasyondaki müsait araçlar | Herkes |
| GET | `/api/CarPricings/GetCarPricingWithTimePeriodList` | Günlük, haftalık, aylık fiyat listesi | Herkes |
| POST | `/api/Reservations` | Rezervasyon oluşturur | Herkes |
| GET | `/api/Blogs/GetAllBlogsWithAuthorList` | Yazılar, yazar ve yorum sayısıyla | Herkes |
| GET | `/api/Statistics/GetCarCount` | İstatistik (toplam araç) | Herkes |
| POST | `/api/Cars` | Araç ekler | Admin |
| DELETE | `/api/Cars/{id}` | Araç siler | Admin |
| GET | `/api/Contacts` | Gelen iletişim mesajları | Admin |

## Ekran görüntüleri

<img width="947" alt="Ana sayfa" src="docs/screenshots/ss0.png" />
<img width="947" alt="Öne çıkan araçlar" src="docs/screenshots/ss1.png" />
<img width="947" alt="Araç listesi" src="docs/screenshots/ss2.png" />
<img width="947" alt="Araç detayı" src="docs/screenshots/ss3.png" />
<img width="947" alt="Araç değerlendirmeleri" src="docs/screenshots/ss4.png" />
<img width="947" alt="Fiyat listesi" src="docs/screenshots/ss5.png" />
<img width="947" alt="Rezervasyon formu" src="docs/screenshots/ss6.png" />
<img width="947" alt="Blog listesi" src="docs/screenshots/ss7.png" />
<img width="947" alt="Blog detayı" src="docs/screenshots/ss8.png" />
<img width="947" alt="Yönetim paneli: istatistikler" src="docs/screenshots/ss9.png" />
<img width="947" alt="Yönetim paneli: araçlar" src="docs/screenshots/ss10.png" />

## Bu projede öğrendiklerim

- **Yetkilendirmenin backend'de yapılması:** Admin sayfalarını arayüzde gizlemek yetmiyor; API'deki yazma uçları da açıktı. Hepsini `[Authorize(Roles = "Admin")]` ile korudum. Arayüzdeki bütün isteklerin token taşıması gerektiği için her controller'a tek tek yazmak yerine bir `DelegatingHandler` ile token'ı tek noktadan ekledim.
- **Şifrelerin saklanması:** Şifreler düz metin duruyordu. PBKDF2 ile hash'lemeye geçtim; eski kayıtlar ilk başarılı girişte kendiliğinden hash'e çevriliyor.
- **Gizli bilgilerin yönetimi:** JWT anahtarını koddan çıkarıp User Secrets'a, gizli olmayan ayarları `appsettings.json`'a taşıdım.
- **Hataların doğru HTTP koduyla dönmesi:** Olmayan bir kayıt istendiğinde handler'lar `NullReferenceException` ile 500 dönüyordu. Repository'de anlamlı bir hata fırlatıp bir middleware ile bunu 404'e, iş kuralı ihlallerini 400'e çevirdim.
- **Sabit değerlere bağımlılık:** Fiyat tipleri sorgularda id ile (`PricingID == 2`) ve ham SQL içindeki `PIVOT` ile aranıyordu; başka bir veritabanında yanlış sonuç veriyordu. Sorguyu LINQ ile yeniden yazıp fiyat tiplerini adlarına göre eşleştirdim.
- **`Include` ve ilişkili veri:** Listelerde yorum sayısı ve günlük fiyat gibi alanların sabit yazıldığını fark ettim. İhtiyaç duyulan ilişkileri `Include` / `ThenInclude` ile açıkça isteyip gerçek değerleri döndürdüm.
- **TempData'nın tek kullanımlık olması:** Lokasyon bilgisi sayfalar arasında yalnızca `TempData` ile taşınıyordu; sayfa yenilenince değer kayboluyor ve hata çıkıyordu. Değeri adres üzerinden taşıdım.
- **FluentValidation kaydı:** Validator'lar yanlış assembly tarandığı için hiç çalışmıyordu; `Assembly.GetExecutingAssembly()` çağrısının hangi projeyi döndürdüğüne dikkat etmek gerektiğini öğrendim.

Eksik bıraktıklarım: API adresi arayüz tarafında sabit yazılı, bağlantı cümlesi hâlâ kodun içinde, rezervasyon kaydında tarih bilgisi tutulmuyor ve yönetim panelinin ana sayfasındaki grafikler örnek veriyle çiziliyor.



[LinkedIn](https://www.linkedin.com/in/ersel-gemici) · [GitHub](https://github.com/erselgemici)

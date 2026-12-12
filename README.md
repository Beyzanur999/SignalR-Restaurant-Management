# SignalR Restaurant Management

ASP.NET Core ile hazırlanmış, ayrı bir REST API ve MVC yönetim arayüzü bulunan restoran yönetimi demosu. Kategori, ürün, rezervasyon ve içerik kayıtları SQL Server üzerinde tutulur. Kategori ve ürün sayıları SignalR üzerinden arayüze aktarılır.

**Kapsam:** Yerel geliştirme ve portföy incelemesi için bir eğitim uygulamasıdır. Kimlik doğrulama ve rol yönetimi bulunmaz. Tam bir sipariş/ödeme sistemi veya üretime hazır bir uygulama olarak sunulmaz.

## Uygulamada bulunanlar

| Bölüm | Mevcut davranış |
| --- | --- |
| Kategori ve ürün | Listeleme, ekleme, güncelleme, silme; ürün-kategori ilişkisi |
| Rezervasyon ve içerik | Rezervasyon, hakkında, iletişim, indirim, özellik, sosyal medya ve referans kayıtları için CRUD ekranları |
| Canlı istatistik | Kategori ve ürün sayılarının SignalR üzerinden üç saniyede bir yenilenmesi |
| Diğer özetler | Mevcut sipariş, kasa ve masa kayıtları için API okuma uçları |
| Günlük sipariş toplamı | Sunucunun yerel tarihindeki `OrderDate` kayıtlarının `TotalPrice` toplamı; ödeme veya gerçek ciro hesabı değildir |

Ayrıca CRUD işlemleri API tarafında bulunmaktadır.

Sipariş oluşturma/ödeme akışı, müşteri hesapları, para transferi, stok hareketleri ve rol tabanlı erişim bu sürümün kapsamında değildir. Veritabanında bu alanlara ait bazı modeller bulunması, uçtan uca akışlarının tamamlandığı anlamına gelmez.

## Teknolojiler ve yapı

- C#, ASP.NET Core MVC / Web API, SignalR
- Entity Framework Core ve SQL Server
- DTO dönüşümleri, Swagger/OpenAPI
- Razor, JavaScript, Bootstrap ve hazır dashboard varlıkları

| Proje | Sorumluluk |
| --- | --- |
| `SignalR.EntityLayer` | Veritabanı varlıkları |
| `SignalR.DtoLayer` | API veri aktarım nesneleri |
| `SignalR.DataAccessLayer` | EF Core bağlamı, repository sınıfları ve migration dosyaları |
| `SignalR.BusinessLayer` | Servis arayüzleri ve manager sınıfları |
| `SignalRApi` | HTTP uçları, DI kayıtları ve SignalR hub |
| `SignalRWebUI` | API'yi kullanan MVC controller'ları ve Razor ekranları |

Özgün kaynakta bulunan `.NET 8` hedefi bu düzenlemede korunmuştur. Aralık 2026 itibarıyla bu sürüm destek dışıdır; yayımlanmış bir servise dönüştürmeden önce [Microsoft destek politikasına](https://dotnet.microsoft.com/platform/support/policy/dotnet-core) uygun bir .NET sürümüne ve güncel bağımlılıklara geçilmelidir.

## Yerel kurulum

Gerekenler: .NET 8 SDK, SQL Server veya Windows üzerinde SQL Server LocalDB. Aşağıdaki komutlar çözüm dosyasının bulunduğu klasörde çalıştırılır.

### 1. Bağımlılıklar

```powershell
dotnet restore SignalRProject.sln
dotnet tool restore
dotnet build SignalRProject.sln --configuration Release
```

### 2. Veritabanı

Varsayılan geliştirme bağlantısı Windows LocalDB üzerinde `SignalRRestaurantDemo` veritabanını kullanır. Farklı bir SQL Server örneği için bağlantıyı API'yi çalıştıracağın terminalde ortam değişkeniyle değiştir:

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=localhost;Database=SignalRRestaurantDemo;Trusted_Connection=True;TrustServerCertificate=True"
dotnet ef database update --project SignalR.DataAccessLayer --startup-project SignalRApi
```

LocalDB varsayılanını kullanıyorsan yalnızca `dotnet ef database update` komutunu yukarıdaki proje parametreleriyle çalıştırman yeterlidir. Migration'lar repoda bulunur; mevcut migration'ları silip yeniden oluşturma. Veritabanı başlangıçta örnek işletme verisi içermez. Önce kategori, ardından ürün ekleyebilirsin.

Gerçek kullanıcı adı, parola veya işletme verisini kaynak dosyalarına ekleme. SQL Server oturum açma bilgileri gerekiyorsa bunları kendi ortamında yapılandır.

### 3. API ve arayüzü çalıştır

İki ayrı terminal aç:

```powershell
# Terminal 1
dotnet run --project SignalRApi --launch-profile http
```

```powershell
# Terminal 2
dotnet run --project SignalRWebUI --launch-profile http
```

| Adres | Amaç |
| --- | --- |
| `http://localhost:5286/swagger` | API uçlarını inceleme |
| `http://localhost:5286/health` | API işleminin açık olduğunu kontrol etme; SQL bağlantısını sınamaz |
| `http://localhost:5277/Category/Index` | Kategori yönetimi |
| `http://localhost:5277/Product/Index` | Ürün yönetimi |
| `http://localhost:5277/Statistic/Index` | Canlı kategori/ürün sayaçları |

Varsayılanlar yalnızca yerel bilgisayara bağlanır. API ve arayüz portlarını değiştirirsen `ApiBaseUrl` ve `Cors:AllowedOrigins` ayarlarını da eşleştir. Arayüz için API adresini örneğin `$env:ApiBaseUrl = "http://localhost:5286/"` ile değiştirebilirsin. HTTPS profillerini kullanacaksan geliştirme sertifikasını ve arayüzün API adresini birlikte yapılandır.

## Kontrol senaryoları

Yerel SQL Server hazır olduğunda [SMOKE_TESTS.md](SMOKE_TESTS.md) içindeki senaryoları uygula. Derlemenin başarılı olması veritabanı bağlantısının, migration'ların veya tüm kullanıcı akışlarının doğrulandığı anlamına gelmez. Gerçekleştirilen kontroller ve kalan sınırlar [VALIDATION.md](VALIDATION.md) dosyasında kayıtlıdır.

## Bilinen sınırlar

- API ve yönetim ekranlarında giriş/rol kontrolü yoktur; yerel eğitim demosu olarak kullanılmalıdır.
- Hata yönetimi ve iş kuralı doğrulaması tüm CRUD modüllerinde aynı düzeyde değildir.
- CRUD erişimi çoğunlukla senkrondur; yük testi veya yüksek hacim iddiası yoktur.
- `TodayTotalPrice` sunucunun yerel gününü kullanır. Çoklu saat dilimi ve işletme günü kuralları uygulanmamıştır.
- Canlı sayaçlar istemcinin periyodik hub çağrılarıyla yenilenir; tüm veritabanı değişikliklerine bağlı merkezi bir olay sistemi bulunmaz.
- Kasa ve masa özetleri mevcut kayıtları okur. Sipariş oluşturma ekranı veya otomatik örnek sipariş verisi yoktur.
- Ürün ekleme işlemi REST API üzerinden çalışmaktadır.
  Web arayüzündeki ürün ekleme formu geliştirme aşamasındadır.
- Proje eğitim ve portföy amaçlı geliştirilmiştir.
  Tüm modüllerin geliştirilmesi tamamlanmamıştır.

## Kaynak düzenlemesi

Portföy hazırlığında makineye bağlı SQL/API adresleri yapılandırmaya taşındı, EF bağlamı DI üzerinden paylaşılır hale getirildi, ürün açıklaması güncellemesi ve boş veri istatistikleri düzeltildi. Sabit örnek rakamlar gösteren dashboard kartları kaldırıldı; yalnızca gerçekten bağlı olan iki sayaç gösterilir. Ayrıntılar [PREPARATION_NOTES.md](PREPARATION_NOTES.md) dosyasındadır.

Arayüz üçüncü taraf Bootstrap/dashboard varlıkları içerir. Bu varlıkların lisans ve atıf dosyaları korunmuştur; arayüzün tamamının sıfırdan tasarlandığı iddia edilmez. Bu düzenlemede proje geneli için yeni bir lisans atanmadı.

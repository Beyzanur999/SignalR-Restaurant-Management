# Doğrulama durumu

Kontrol tarihi: 12 Aralık 2026. Ortam: Linux, .NET SDK 8.0.428. Bu rapor portföy hazırlığında gerçekten çalıştırılan kontrolleri ve çalıştırılamayan alanları ayırır.

## Derleme

Kaynak yapısı, proje referansları ve MSBuild dosyaları incelendi; özel build komutu / `Exec` / `UsingTask` saptanmadı. NuGet bağımlılıkları geri yüklendi ve altı projeli çözüm Release yapılandırmasında yeniden derlendi.

```sh
dotnet build SignalRProject.sln --configuration Release --nologo --verbosity minimal --disable-build-servers -m:1 /p:BuildInParallel=false /p:RestoreDisableParallel=true -t:Rebuild
```

Sonuç: **başarılı; 0 hata, 286 uyarı.** Bu ortamda varsayılan paralel derleme açıklayıcı bir hata vermeden sonlandığından tek iş parçacıklı build seçeneği kullanıldı. Normal yerel kurulumda README'deki standart komutla başlanabilir.

| Uyarı | Sayı | Anlamı |
| --- | ---: | --- |
| `CS8618` | 279 | DTO/entity nesnelerindeki nullable olmayan alanların başlangıç değerleri |
| `CS8981` | 4 | Özgün `initialize` migration adının tamamının küçük harf olması |
| `CS8603` | 1 | Repository'de olası null dönüş |
| `CS8601` | 2 | Ürün açıklaması için olası null ataması |

İlk bağımlılık kontrolünde AutoMapper 14 için NuGet güvenlik uyarısı vardı. Bu bağımlılık ve kullanılmayan profilleri kaldırıldı; kullanılan yedi dönüşüm açık DTO alan atamalarıyla değiştirildi. Son yeniden derlemede NuGet uyarısı görülmedi. Bu sonuç uygulamanın kapsamlı bir güvenlik denetiminden geçtiği anlamına gelmez.

## HTTP başlangıç kontrolleri

API ve MVC işlemleri `Development` ortamında ayrı yerel portlarda başlatıldı. SQL kullanan uçlara istek gönderilmedi. Dokuz kontrol başarılı oldu:

| Kontrol | Gözlenen sonuç |
| --- | --- |
| API başlangıcı | İşlem çalıştı ve HTTP yanıtı verdi |
| MVC başlangıcı | Ana sayfa HTTP 200 verdi |
| API `/health` | HTTP 200 ve `{"status":"ok"}`; yalnızca işlemin açık olduğunu gösterir |
| OpenAPI belgesi | HTTP 200; 36 belgelenmiş URL yolu |
| SignalR negotiate | HTTP 200; bağlantı belirteci ve taşıma seçenekleri döndü |
| İzinli CORS origin | `http://localhost:5277` için preflight izin başlığı döndü |
| İzin verilmeyen CORS origin | Dış örnek origin için `Access-Control-Allow-Origin` başlığı dönmedi |
| İstatistik ekranı | Razor çıktısı HTTP 200; iki sayaç ve yapılandırılmış hub adresi mevcut |
| Yerel SignalR JavaScript dosyası | HTTP 200; dosya uygulama tarafından sunuldu |

Bunlar HTTP başlangıç kontrolleridir. Tarayıcıda JavaScript çalıştırılarak yapılan görsel veya uçtan uca kullanım testi değildir. SignalR negotiate sonucunun başarılı olması, SQL'e bağlı sayaç metodlarının doğru veri ürettiğini tek başına kanıtlamaz.

## Bu ortamda doğrulanamayanlar

SQL Server bulunmadığından migration uygulaması, CRUD işlemleri, SQL sorgu sonuçları, günlük sipariş toplamı ve veritabanına bağlı SignalR sayaçları uçtan uca sınanmadı. Otomatik unit/integration test paketi eklenmedi. [SMOKE_TESTS.md](SMOKE_TESTS.md) yerel SQL Server üzerinde uygulanacak senaryoları içerir.

Kimlik doğrulama, rol yönetimi, yük testi, ödeme akışı ve üretim ortamına dağıtım bu doğrulamanın kapsamı değildir. Mevcut .NET 8 hedefinin destek durumu ve diğer bilinen sınırlar README'de açıklanmıştır.

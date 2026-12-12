# Portföy hazırlığında yapılan değişiklikler

Özgün altı projeli yapı, entity/DTO isimleri, CRUD modülleri ve migration geçmişi korundu. Bu dosya yeni düzenlemeleri özgün uygulamanın kapsamından ayırır.

- Makineye bağlı SQL bağlantısı koddan çıkarıldı. API yapılandırmasına yerel geliştirme örneği ve ortam değişkeni desteği eklendi.
- Repository sınıfları aynı DI kapsamındaki `SignalRContext` nesnesini kullanır; elle oluşturulan bağlamlar kaldırıldı.
- MVC arayüzündeki API çağrıları yapılandırılabilir bir named `HttpClient` üzerinden yapılır. SignalR adresi de aynı API ayarından üretilir.
- Geliştirme CORS listesi gerçek yerel arayüz origin'leriyle sınırlandı. HTTP launch profillerinin yanlış HTTPS URL'leri düzeltildi.
- Ürün güncellemesinde eksik olan açıklama alanı kopyalanır; edit formu ürün durumunu korur. Ürün GET/DELETE/UPDATE için bulunamayan kayıt kontrolü eklendi.
- İletişim bilgisi güncellemesinde eksik olan `ContactID` değeri aktarılır.
- NuGet denetiminin [GHSA-6vhm-j9h7-f9gh](https://github.com/advisories/GHSA-6vhm-j9h7-f9gh) uyarısı verdiği AutoMapper 14 bağımlılığı kaldırıldı. Kullanılan yedi basit liste dönüşümü aynı DTO alanlarını açıkça kopyalayacak şekilde yazıldı; kullanılmayan profiller kaldırıldı. Ücretli hizmet veya yeni lisans yapılandırması eklenmedi.
- Boş ürün listesi için fiyat ortalaması `0`, minimum/maksimum ürün adı boş değer döndürür. Eşit fiyatlarda ID ile deterministik seçim yapılır.
- `TodayTotalPrice` sabit `0` yerine sunucunun yerel tarihindeki sipariş toplamını okur; ödeme/ciro anlamı yüklenmez.
- Dashboard şablonundaki sabit örnek istatistik kartları kaldırıldı. Gerçekte bağlı kategori/ürün sayaçları, bağlantı durumu ve hata mesajı gösterilir.
- Paket içinde eksik olan SignalR JavaScript lisans metni, [ASP.NET Core v8.0.7 kaynak etiketi](https://github.com/dotnet/aspnetcore/blob/v8.0.7/LICENSE.txt) üzerinden eklendi; mevcut diğer üçüncü taraf lisansları korundu.
- README, yerel EF araç manifesti, `.gitignore`, kontrol senaryoları ve kapsam notları eklendi.

Kimlik doğrulama sistemi, ödeme işlemi, yüksek hacim desteği veya geçmiş geliştirme commit'leri eklenmedi. Bu çalışma mevcut eğitim uygulamasını daha okunabilir ve tekrar kurulabilir hale getirmeye yöneliktir.

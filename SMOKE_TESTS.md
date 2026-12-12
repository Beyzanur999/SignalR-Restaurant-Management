# Yerel doğrulama senaryoları

Bu liste çalıştırılmış test raporu değildir. Gerçekleştirilen sonuçlar `VALIDATION.md` içinde ayrıdır. SQL testlerini yalnızca bu demo için oluşturduğun geliştirme veritabanında uygula.

1. `dotnet build SignalRProject.sln --configuration Release` ile altı projenin derlendiğini kontrol et.
2. Migration'ları yerel SQL Server'a uygula; API ve WebUI'yi README'deki ayrı terminallerde başlat.
3. `GET /health` yanıtında `status: ok` gör. Bu adım veritabanını doğrulamaz.
4. Boş veritabanında `GET /api/Product/ProductPriceAvg` ve `GET /api/Product/ProductAvgPriceByHamburger` sonuçlarının `0` olduğunu kontrol et. `ProductMaxPrice` / `ProductMinPrice` boş bir sonuç döndürmeli, hata üretmemeli.
5. Arayüzden geçici bir kategori ekle. Bu kategoriye bir ürün ekle; adı, fiyatı, görsel adresi ve açıklaması ile listelendiğini kontrol et.
6. Yalnızca ürün açıklamasını değiştir. Yeniden açıldığında yeni açıklama ve önceki ürün durumu korunmalı.
7. `GET /api/Product/2147483647` ile var olmayan bir ürünün `404` verdiğini kontrol et. Var olan bir ürün ID'sini bu kontrol için kullanma.
8. Canlı istatistik ekranını açık tutarken ikinci sekmede yeni kategori/ürün oluştur. Sayaçların yenilendiğini kontrol et; arayüzde başka modüller için sahte sayılar bulunmamalı.
9. Bir kategoride ürün bulunmuyorken ve ürün fiyatları aynıyken minimum/maksimum fiyat uçlarının davranışını kontrol et.
10. Günlük toplam uç noktasını değerlendirirken yalnızca demo veritabanındaki bilinen `OrderDate`/`TotalPrice` kayıtlarını kullan. Dün ve yarın tarihli kayıtlar bugünün toplamına katılmamalı. Sipariş ekleme kullanıcı akışı bu sürümde bulunmaz.
11. İşin sonunda yalnızca bu kontrol için oluşturduğun ürün ve kategori kayıtlarını arayüzden temizle; önce ürünü, sonra kategoriyi sil.

İletişim modülü için ek kontrol: Var olan bir iletişim kaydını düzenle; aynı `ContactID` ile güncellendiğini ve ikinci bir kayıt oluşmadığını doğrula.

Ek kontrol: `Origin: http://localhost:5277` başlığı ile API CORS preflight isteğinin izinli, farklı bir dış origin'in izinsiz olduğunu doğrula. Bu kontrol uygulamaya kimlik doğrulama eklemez.

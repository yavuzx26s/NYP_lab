# Akıllı Ev Cihaz Yönetim Sistemi

## 1. Hafta Yapılanlar
Uygulamanın ilk aşamasında sistemin temel veri yapısı ve konsol menüsü oluşturuldu
Veri Yapısı (`Cihaz` & `CihazTuru`): Cihaz türlerini (`Lamba`, `Klima`, `GuvenlikSistemi`) temsil etmek için `CihazTuru` enum'u ve her cihazın `Kimlik`, `Ad`, `Tur` ve `AcikMi` bilgilerini tutan `Cihaz` sınıfı oluşturuldu.
Başlangıç Durumu: `Constructor` aracılığıyla oluşturulan tüm yeni cihazların varsayılan olarak kapalı (`AcikMi = false`) başlaması sağlandı.
Cihaz Kontrolü: Cihazları açıp kapatmak için `Ac()` ve `Kapat()`, mevcut durumlarını ekrana yazdırmak için `BilgileriGoster()` metotları eklendi.
Liste ve Menü Yönetimi:** Cihazlar `Main` metodu içerisinde `List<Cihaz>` yapısında saklandı; kullanıcıya cihazları listeleme, yeni cihaz ekleme, cihaz açma ve kapatma seçenekleri sunan konsol menüsü hazırlandı.
Hata Kontrolleri: Aynı kimliğe (`Kimlik`) sahip mükerrer cihaz eklenmesi engellendi ve sistemde bulunmayan bir kimlik üzerinden işlem yapılmak istendiğinde kullanıcıya uyarı mesajı gösterildi.


## 2. Hafta Tasarım ve Mimari Değişiklikleri

### 1. Hafta 1'deki `Cihaz` sınıfı Hafta 2'de nasıl değişti?
Hafta 1'de doğrudan nesne üretilebilen somut (concrete) bir sınıf olan `Cihaz`, Hafta 2'de tüm alt cihazların ortak özelliklerini (`Kimlik`, `Ad`, `AcikMi`) ve ortak metotlarını (`Ac()`, `Kapat()`) barındıran soyut (`abstract`) bir temel sınıfa dönüştürüldü. Ayrıca cihaz türlerini ayırt etmek için kullanılan `CihazTuru` enum'u ve `Tur` özelliği, artık her tür kendi sınıfıyla temsil edildiği için kaldırıldı.

### 2. Neden `Lamba`, `Klima` ve `GuvenlikSistemi` ayrı sınıflara ayrıldı?
Her cihaz türünün kendine özgü nitelikleri ve davranışları olduğu için kalıtım (inheritance) kullanıldı. `Lamba` sınıfı `Parlaklik` (1–100), `Klima` sınıfı ise `HedefSicaklik` (16–30 °C) gibi kendine has özelliklere ve doğrulama kurallarına sahipken; `GuvenlikSistemi` bu özelliklere ihtiyaç duymaz. Sınıflara ayırmak kod tekrarını önler, sorumlulukları ayrıştırır ve ileride sisteme yeni cihaz türleri eklenmesini kolaylaştırır.

### 3. `IAyarlanabilir` neden yalnızca `Lamba` ve `Klima` sınıflarında kullanıldı?
`Lamba` (parlaklık ayarı) ve `Klima` (sıcaklık ayarı) dışarıdan sayısal bir değerle ayarlanabilen cihazlardır ancak `GuvenlikSistemi` değiştirilebilir sayısal bir ayarı yoktur. Interface Segregation (Arayüz Ayrımı) prensibi gereği, bir sınıfın ihtiyaç duymadığı metotları uygulamaya zorlanmaması için `IAyarlanabilir` arayüzü yalnızca ayarlanabilir cihazlara verildi.

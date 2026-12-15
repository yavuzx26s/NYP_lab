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


## 3. Hafta: Bildirim Sistemi ve Mimari Ayrıştırma

### 1. `CihazYoneticisi` neden oluşturuldu?
Kullanıcı arayüzü (konsol menüsü) ile cihaz yönetimini birbirinden ayırmak ve kodun okunabilirliğini, test edilebilirliğini ve bakımını kolaylaştırmak amacıyla `CihazYoneticisi` sınıfı oluşturuldu.

### 2. `CihazYoneticisi` neden doğrudan `KonsolBildirimServisi`'ne bağlı değildir?
Sistemin gelecekte farklı bildirim yöntemleriyle genişletilebilmesi için somut sınıfa (`KonsolBildirimServisi`) değil, soyut bir arayüze (`IBildirimServisi`) bağımlılık kuruldu. Bu sayede bildirim mekanizması değiştirildiğinde `CihazYoneticisi` sınıfında hiçbir kod değişikliği yapılmasına gerek kalmaz.

### 3. Bildirim servisi neden constructor üzerinden verilmektedir?
Dependency Injection uygulamak için `IBildirimServisi` dışarıdan `CihazYoneticisi` kurucu metoduna parametre olarak verilir. Böylece `CihazYoneticisi` kendi bağımlılığını `new` anahtar kelimesiyle içeride üretmek zorunda kalmaz. Hangi servis verilirse onunla esnek bir şekilde çalışır.

### Kullanılan SOLID Prensipleri ve Amaçları
* Single Responsibility Principle: Her sınıf tek bir işe odaklanır. `Program` yalnızca kullanıcı menüsünü yönetir; `CihazYoneticisi` cihaz listesi ve operasyonlarını yürütür; `Lamba`, `Klima` ve `GuvenlikSistemi` yalnızca kendi durum ve ayarlarını yönetir; `KonsolBildirimServisi` ise yalnızca bildirim çıktısından sorumludur.
* Open/Closed Principle : Sistem yeni gelişmelere açık, mevcut kod değişikliklerine kapalıdır. İleride `SmsBildirimServisi` gibi yeni bir sınıf eklendiğinde `IBildirimServisi` arayüzünü uygulaması yeterlidir.
* Liskov Substitution Principle : `Cihaz` temel sınıfından türeyen `Lamba`, `Klima` ve `GuvenlikSistemi` nesneleri, programın akışını bozmadan `List<Cihaz>` içerisinde kullanılabilir.
* Interface Segregation Principle : Cihazların ihtiyaç duymadığı metotları uygulamasını önlemek amacıyla arayüzler ayrıştırılmıştır. Yalnızca ayarlanabilir cihazlar (`Lamba` ve `Klima`) `IAyarlanabilir` arayüzünü uygularken, `GuvenlikSistemi` bu arayüzü almaya zorlanmamıştır.
* Dependency Inversion Principle : Üst seviye iş mantığı sınıfı olan `CihazYoneticisi`, alt seviye somut `KonsolBildirimServisi` sınıfına değil, soyut `IBildirimServisi` arayüzüne bağımlı hale getirilmiştir.

## 4. Hafta: Otomasyon Senaryoları ve Dosya Kayıt Sistemi

### 1. Otomasyon Senaryoları (`ISenaryo`)
* Tek tek cihaz kontrolü yerine toplu durum değişiklikleri yapabilmek için `ISenaryo` arayüzü oluşturuldu.
* **Evden Çıkış Senaryosu (`EvdenCikisSenaryosu`):** Çalıştırıldığında açık olan tüm lambaları ve klimaları kapatır, kapalı olan güvenlik sistemini aktif hale getirir.
* **Gece Senaryosu (`GeceSenaryosu`):** Lambaları kapatır, klimayı açarak hedef sıcaklığını 22 °C'ye ayarlar ve güvenlik sistemini aktif tutar.
* `CihazYoneticisi` ve `Program` sınıfları senaryoları somut sınıf tiplerine bağımlı olmadan doğrudan `ISenaryo` arayüzü üzerinden çalıştırır.

### 2. İşlem Geçmişi ve Dosya Kaydı (`DosyaKayitServisi`)
* Dosya okuma/yazma sorumluluğunu cihaz sınıflarından ayırmak için `IKayitServisi` arayüzü ve bunu uygulayan `DosyaKayitServisi` oluşturuldu.
* Cihaz ekleme, açma, kapatma, ayarlama ve senaryo çalıştırma işlemleri tarih-saat damgasıyla `islem_gecmisi.txt` dosyasının sonuna eklenir (`Append`). Program yeniden başlatıldığında önceki kayıtlar korunur ve dosya henüz oluşmamışsa program hata vermeden kullanıcıyı bilgilendirir.


## Projenin Amacı
Nesne Yönelimli Programlama (OOP) ve SOLID prensipleri kullanılarak geliştirilen bu konsol uygulaması; ev içerisindeki akıllı cihazların merkezi olarak yönetilmesini, bildirim mekanizmalarının soyutlanmasını, otomasyon senaryolarının çalıştırılmasını ve yapılan kritik işlemlerin kalıcı olarak dosyaya kaydedilmesini amaçlar.

## Temel Özellikler
* **Cihaz Yönetimi:** Lamba, Klima ve Güvenlik Sistemi ekleme, listeleme, açma ve kapatma.
* **Cihaz Ayarları ve Doğrulama:** Açık durumdaki lambalar için parlaklık (1–100) ve klimalar için hedef sıcaklık (16–30 °C) ayarı; sınır dışı veya kapalı cihaz müdahalelerinde mevcut durumun korunması.
* **Bildirim Sistemi:** Yapılan işlemlerin arayüz tabanlı servis (`KonsolBildirimServisi`) üzerinden anlık bildirilmesi.
* **Otomasyon Senaryoları:** Tek komutla birden fazla cihazı kontrol eden `Evden Çıkış` ve `Gece` senaryoları.
* **Kalıcı İşlem Geçmişi:** Gerçekleştirilen tüm kritik işlemlerin `islem_gecmisi.txt` dosyasına kaydedilmesi ve menü üzerinden görüntülenmesi.

## Kullanılan OOP Kavramları
* **Abstraction:** Ortak cihaz özelliklerini ve temel davranışları barındıran `abstract class Cihaz` yapısı ile `IBildirimServisi`, `IKayitServisi`, `IAyarlanabilir` ve `ISenaryo` arayüzleri.
* **Inheritance:** `Lamba`, `Klima` ve `GuvenlikSistemi` sınıflarının `Cihaz` temel sınıfından türetilmesi.
* **Encapsulation:** `Parlaklik` ve `HedefSicaklik` özelliklerinin geçersiz değer atamalarına karşı `get/set` bloklarıyla korunması; `_cihazlar` ve servis referanslarının `private readonly` ile güvenceye alınması.
* **Polymorphism:** `BilgileriGoster()` metodunun alt sınıflarda `override` edilmesi; farklı cihazların `List<Cihaz>` altında, farklı senaryoların ise `ISenaryo` arayüzü üzerinden tek tip yönetilmesi.

## Kullanılan SOLID Prensipleri
* **Single Responsibility ):** `Program` menü etkileşiminden, `CihazYoneticisi` iş kurallarından, cihaz sınıfları kendi durumlarından, `KonsolBildirimServisi` bildirimlerden ve `DosyaKayitServisi` dosya işlemlerinden sorumludur.
* **Open/Closed :** Yeni bir bildirim kanalı veya yeni bir otomasyon senaryosu eklendiğinde mevcut yönetici sınıflarında değişiklik yapılmadan sisteme entegre edilebilir.
* **Liskov Substitution :** `Cihaz` sınıfından türeyen tüm alt sınıflar, temel sınıfın beklentilerini bozmadan birbirlerinin yerine kullanılabilir.
* **Interface Segregation :** Ayarlanabilir olmayan `GuvenlikSistemi` sınıfı `IAyarlanabilir` arayüzünü uygulamaya zorlanmamış, arayüzler yeteneklere göre ayrıştırılmıştır.
* **Dependency Inversion :** `CihazYoneticisi` somut servis sınıflarına değil, constructor üzerinden enjekte edilen `IBildirimServisi` ve `IKayitServisi` soyutlamalarına bağımlıdır.

## Nasıl Çalıştırılır?
1. Bilgisayarınızda **.NET SDK** kurulu olduğundan emin olun.
2. Proje klasöründe terminali açın ve projeyi derleyip çalıştırın:
   ```bash
   dotnet run



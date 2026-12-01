using System;
using System.Collections.Generic;
public interface IAyarlanabilir
{
    void Ayarla(int deger);
}

public abstract class Cihaz
{
    public int Kimlik { get; set; }
    public string Ad { get; set; }
    public bool AcikMi { get; private set; }

    public Cihaz(int kimlik, string ad)
    {
        Kimlik = kimlik;
        Ad = ad;
        AcikMi = false;
    }

    public void Ac()
    {
        if (AcikMi)
        {
            Console.WriteLine($"'{Ad}' zaten açık durumda.");
        }
        else
        {
            AcikMi = true;
            Console.WriteLine($"'{Ad}' açıldı.");
        }
    }

    public void Kapat()
    {
        if (!AcikMi)
        {
            Console.WriteLine($"'{Ad}' zaten kapalı durumda.");
        }
        else
        {
            AcikMi = false;
            Console.WriteLine($"'{Ad}' kapatıldı.");
        }
    }

    public virtual void BilgileriGoster()
    {
        string durum = AcikMi ? "Açık" : "Kapalı";
        Console.Write($"ID: {Kimlik} | Ad: {Ad} | Durum: {durum}");
    }
}

public class Lamba : Cihaz, IAyarlanabilir
{
    private int _parlaklik;

    public int Parlaklik
    {
        get { return _parlaklik; }
        set
        {
            if (value >= 1 && value <= 100)
            {
                _parlaklik = value;
            }
            else
            {
                Console.WriteLine("Parlaklık yalnızca 1 ile 100 arasında bir değer olabilir! Mevcut değer korundu.");
            }
        }
    }

    public Lamba(int kimlik, string ad) : base(kimlik, ad)
    {
        _parlaklik = 50;
    }

    public void Ayarla(int deger)
    {
        int eskiDeger = _parlaklik;
        Parlaklik = deger;
        if (_parlaklik != eskiDeger || deger == eskiDeger && (deger >= 1 && deger <= 100))
        {
            Console.WriteLine($"'{Ad}' parlaklığı {Parlaklik} olarak ayarlandı");
        }
    }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine($" | Tür: Lamba | Parlaklık: %{Parlaklik}");
    }
}

public class Klima : Cihaz, IAyarlanabilir
{
    private int _hedefSicaklik;

    public int HedefSicaklik
    {
        get { return _hedefSicaklik; }
        set
        {
            if (value >= 16 && value <= 30)
            {
                _hedefSicaklik = value;
            }
            else
            {
                Console.WriteLine("Hedef sıcaklık yalnızca 16 ile 30 °C arasında olabilir Mevcut değer korundu.");
            }
        }
    }

    public Klima(int kimlik, string ad) : base(kimlik, ad)
    {
        _hedefSicaklik = 24;
    }

    public void Ayarla(int deger)
    {
        int eskiDeger = _hedefSicaklik;
        HedefSicaklik = deger;
        if (_hedefSicaklik != eskiDeger || deger == eskiDeger && (deger >= 16 && deger <= 30))
        {
            Console.WriteLine($"'{Ad}' hedef sıcaklığı {HedefSicaklik} °C olarak ayarlandı.");
        }
    }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine($" | Tür: Klima | Hedef Sıcaklık: {HedefSicaklik} °C");
    }
}

public class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad)
    {
    }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine(" | Tür: Güvenlik Sistemi");
    }
}
class Program
{
    static void Main(string[] args)
    {
        List<Cihaz> cihazlar = new List<Cihaz>();
        cihazlar.Add(new Lamba(1, "Salon Lambası"));
        cihazlar.Add(new Klima(2, "Yatak Odası Kliması"));
        cihazlar.Add(new GuvenlikSistemi(3, "Kamera Sistemi"));

        bool devam = true;

        while (devam)
        {
            Console.WriteLine("--- AKILLI EV CİHAZ YÖNETİMİ ---");
            Console.WriteLine("1. Cihazları Listele");
            Console.WriteLine("2. Yeni Cihaz Ekle");
            Console.WriteLine("3. Cihaz Aç");
            Console.WriteLine("4. Cihaz Kapat");
            Console.WriteLine("5. Cihaz Ayarla");
            Console.WriteLine("6. Çıkış");
            Console.Write("Seçiminiz: ");

            string secim = Console.ReadLine();
            Console.WriteLine();

            switch (secim)
            {
                case "1":
                    CihazlariListele(cihazlar);
                    break;
                case "2":
                    YeniCihazEkle(cihazlar);
                    break;
                case "3":
                    CihazDurumDegistir(cihazlar, true);
                    break;
                case "4":
                    CihazDurumDegistir(cihazlar, false);
                    break;
                case "5":
                    CihazAyarla(cihazlar);
                    break;
                case "0":
                    devam = false;
                    Console.WriteLine("Sistemden çıkılıyor...");
                    break;
                default:
                    Console.WriteLine("Geçersiz bir seçim yaptınız.");
                    break;
            }
        }
    }

    static void CihazlariListele(List<Cihaz> cihazlar)
    {
        if (cihazlar.Count == 0)
        {
            Console.WriteLine("Sistemde kayıtlı cihaz bulunmamaktadır.");
            return;
        }

        Console.WriteLine("--- Kayıtlı Cihazlar ---");
        for (int i = 0; i < cihazlar.Count; i++)
        {
            cihazlar[i].BilgileriGoster();
        }
    }

    static void YeniCihazEkle(List<Cihaz> cihazlar)
    {
        Console.Write("Cihaz Kimliği (ID): ");
        int kimlik;
        if (!int.TryParse(Console.ReadLine(), out kimlik))
        {
            Console.WriteLine("Hata: Kimlik sayısal bir değer olmalıdır.");
            return;
        }

        for (int i = 0; i < cihazlar.Count; i++)
        {
            if (cihazlar[i].Kimlik == kimlik)
            {
                Console.WriteLine($"Hata: {kimlik} kimliğine sahip bir cihaz zaten mevcut!");
                return;
            }
        }

        Console.Write("Cihaz Adı: ");
        string ad = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(ad))
        {
            Console.WriteLine("Hata: Cihaz adı boş bırakılamaz.");
            return;
        }

        Console.Write("Cihaz Türü Seçiniz (1: Lamba, 2: Klima, 3: GuvenlikSistemi): ");
        string turSecim = Console.ReadLine();

        if (turSecim == "1")
        {
            cihazlar.Add(new Lamba(kimlik, ad));
        }
        else if (turSecim == "2")
        {
            cihazlar.Add(new Klima(kimlik, ad));
        }
        else if (turSecim == "3")
        {
            cihazlar.Add(new GuvenlikSistemi(kimlik, ad));
        }
        else
        {
            Console.WriteLine("Hata: Geçersiz cihaz türü seçtiniz.");
            return;
        }

        Console.WriteLine($"'{ad}' sisteme başarıyla eklendi (Başlangıç durumu: Kapalı).");
    }

    static void CihazDurumDegistir(List<Cihaz> cihazlar, bool acilsinMi)
    {
        Console.Write("İşlem yapmak istediğiniz cihazın Kimliği (ID): ");
        int kimlik;
        if (!int.TryParse(Console.ReadLine(), out kimlik))
        {
            Console.WriteLine("Geçersiz kimlik formatı.");
            return;
        }

        Cihaz bulunanCihaz = null;
        for (int i = 0; i < cihazlar.Count; i++)
        {
            if (cihazlar[i].Kimlik == kimlik)
            {
                bulunanCihaz = cihazlar[i];
                break;
            }
        }

        if (bulunanCihaz == null)
        {
            Console.WriteLine($"{kimlik} kimliğine sahip bir cihaz bulunamadı!");
            return;
        }

        if (acilsinMi)
            bulunanCihaz.Ac();
        else
            bulunanCihaz.Kapat();
    }

    static void CihazAyarla(List<Cihaz> cihazlar)
    {
        Console.Write("Ayarlamak istediğiniz cihazın Kimliği : ");
        int kimlik;
        if (!int.TryParse(Console.ReadLine(), out kimlik))
        {
            Console.WriteLine("Geçersiz kimlik formatı.");
            return;
        }

        Cihaz bulunanCihaz = null;
        for (int i = 0; i < cihazlar.Count; i++)
        {
            if (cihazlar[i].Kimlik == kimlik)
            {
                bulunanCihaz = cihazlar[i];
                break;
            }
        }

        if (bulunanCihaz == null)
        {
            Console.WriteLine($"{kimlik} kimliğine sahip bir cihaz bulunamadı");
            return;
        }

        if (!(bulunanCihaz is IAyarlanabilir ayarlanabilirCihaz))
        {
            Console.WriteLine($"'{bulunanCihaz.Ad}' ayarlanabilir bir cihaz değildir");
            return;
        }

        if (!bulunanCihaz.AcikMi)
        {
            Console.WriteLine($"'{bulunanCihaz.Ad}' kapalı durumda! Ayar yapabilmek için önce cihazı açmalısınız.");
            return;
        }

        if (bulunanCihaz is Lamba)
        {
            Console.Write("Yeni parlaklık değerini giriniz (1-100): ");
        }
        else if (bulunanCihaz is Klima)
        {
            Console.Write("Yeni hedef sıcaklık değerini giriniz (16-30 °C): ");
        }

        int yeniDeger;
        if (!int.TryParse(Console.ReadLine(), out yeniDeger))
        {
            Console.WriteLine("Sayısal bir değer girmelisiniz.");
            return;
        }

        ayarlanabilirCihaz.Ayarla(yeniDeger);
    }
}

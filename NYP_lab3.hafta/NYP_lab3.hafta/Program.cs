using System;
using System.Collections.Generic;

public interface IBildirimServisi
{
    void BildirimGonder(string mesaj);
}

public class KonsolBildirimServisi : IBildirimServisi
{
    public void BildirimGonder(string mesaj)
    {
        Console.WriteLine($"[BİLDİRİM] {mesaj}");
    }
}

public interface IAyarlanabilir
{
    bool Ayarla(int deger);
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

    public bool Ac()
    {
        if (AcikMi)
        {
            Console.WriteLine($"'{Ad}' zaten açık durumda.");
            return false;
        }

        AcikMi = true;
        return true;
    }

    public bool Kapat()
    {
        if (!AcikMi)
        {
            Console.WriteLine($"'{Ad}' zaten kapalı durumda.");
            return false;
        }

        AcikMi = false;
        return true;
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
                Console.WriteLine("Hata: Parlaklık 1 ile 100 arasında bir değer olabilir!");
            }
        }
    }

    public Lamba(int kimlik, string ad) : base(kimlik, ad)
    {
        _parlaklik = 50;
    }

    public bool Ayarla(int deger)
    {
        if (deger < 1 || deger > 100)
        {
            Console.WriteLine("Hata: Parlaklık 1 ile 100 arasında bir değer olabilir!");
            return false;
        }

        Parlaklik = deger;
        return true;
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
                Console.WriteLine("Hata: Hedef sıcaklık 16 ile 30 °C arasında olabilir!");
            }
        }
    }

    public Klima(int kimlik, string ad) : base(kimlik, ad)
    {
        _hedefSicaklik = 24;
    }

    public bool Ayarla(int deger)
    {
        if (deger < 16 || deger > 30)
        {
            Console.WriteLine("Hata: Hedef sıcaklık 16 ile 30 °C arasında olabilir!");
            return false;
        }

        HedefSicaklik = deger;
        return true;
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

public class CihazYoneticisi
{
    private readonly List<Cihaz> _cihazlar;
    private readonly IBildirimServisi _bildirimServisi;

    public CihazYoneticisi(IBildirimServisi bildirimServisi)
    {
        _bildirimServisi = bildirimServisi;
        _cihazlar = new List<Cihaz>();
    }

    public Cihaz CihazBul(int kimlik)
    {
        for (int i = 0; i < _cihazlar.Count; i++)
        {
            if (_cihazlar[i].Kimlik == kimlik)
            {
                return _cihazlar[i];
            }
        }
        return null;
    }

    public void CihazEkle(Cihaz yeniCihaz, bool bildirimGonderilsinMi = true)
    {
        if (CihazBul(yeniCihaz.Kimlik) != null)
        {
            Console.WriteLine($"Hata: {yeniCihaz.Kimlik} kimliğine sahip bir cihaz zaten mevcut!");
            return;
        }

        _cihazlar.Add(yeniCihaz);

        if (bildirimGonderilsinMi)
        {
            _bildirimServisi.BildirimGonder($"{yeniCihaz.Ad} sisteme eklendi.");
        }
    }

    public void CihazlariListele()
    {
        if (_cihazlar.Count == 0)
        {
            Console.WriteLine("Sistemde kayıtlı cihaz bulunmamaktadır.");
            return;
        }

        Console.WriteLine("Kayıtlı Cihazlar");
        for (int i = 0; i < _cihazlar.Count; i++)
        {
            _cihazlar[i].BilgileriGoster();
        }
    }

    public void CihazAc(int kimlik)
    {
        Cihaz bulunanCihaz = CihazBul(kimlik);
        if (bulunanCihaz == null)
        {
            Console.WriteLine($"Hata: {kimlik} kimliğine sahip bir cihaz bulunamadı!");
            return;
        }

        if (bulunanCihaz.Ac())
        {
            _bildirimServisi.BildirimGonder($"{bulunanCihaz.Ad} acildi.");
        }
    }

    public void CihazKapat(int kimlik)
    {
        Cihaz bulunanCihaz = CihazBul(kimlik);
        if (bulunanCihaz == null)
        {
            Console.WriteLine($"Hata: {kimlik} kimliğine sahip cihaz bulunamadı");
            return;
        }

        if (bulunanCihaz.Kapat())
        {
            _bildirimServisi.BildirimGonder($"{bulunanCihaz.Ad} kapatildi");
        }
    }

    public void CihazAyarla(int kimlik, int yeniDeger)
    {
        Cihaz bulunanCihaz = CihazBul(kimlik);
        if (bulunanCihaz == null)
        {
            Console.WriteLine($"Hata: {kimlik} kimliğine sahip cihaz bulunamadı.");
            return;
        }

        if (!(bulunanCihaz is IAyarlanabilir ayarlanabilirCihaz))
        {
            Console.WriteLine($"Hata: '{bulunanCihaz.Ad}' ayarlanabilir bir cihaz değildir.");
            return;
        }

        if (!bulunanCihaz.AcikMi)
        {
            Console.WriteLine($"Hata: '{bulunanCihaz.Ad}' kapalı durumda Ayar yapabilmek için açmalısınız.");
            return;
        }

        if (ayarlanabilirCihaz.Ayarla(yeniDeger))
        {
            if (bulunanCihaz is Lamba)
            {
                _bildirimServisi.BildirimGonder($"{bulunanCihaz.Ad} parlakligi %{yeniDeger} olarak ayarlandi.");
            }
            else if (bulunanCihaz is Klima)
            {
                _bildirimServisi.BildirimGonder($"{bulunanCihaz.Ad} {yeniDeger} dereceye ayarlandi.");
            }
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
        CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi);

        yonetici.CihazEkle(new Lamba(1, "Salon Lambasi"), false);
        yonetici.CihazEkle(new Klima(2, "Salon Klimasi"), false);
        yonetici.CihazEkle(new GuvenlikSistemi(3, "Guvenlik Sistemi"), false);

        bool devam = true;

        while (devam)
        {
            Console.WriteLine("--- AKILLI EV CİHAZ YÖNETİMİ ---");
            Console.WriteLine("1. Cihazları Listele");
            Console.WriteLine("2. Yeni Cihaz Ekle");
            Console.WriteLine("3. Cihaz Aç");
            Console.WriteLine("4. Cihaz Kapat");
            Console.WriteLine("5. Cihaz Ayarla");
            Console.WriteLine("0. Çıkış");
            Console.Write("Seçiminiz: ");

            string secim = Console.ReadLine();
            Console.WriteLine();

            switch (secim)
            {
                case "1":
                    yonetici.CihazlariListele();
                    break;

                case "2":
                    YeniCihazEkleMenusu(yonetici);
                    break;

                case "3":
                    Console.Write("Açmak istediğiniz cihazın Kimliği (ID): ");
                    if (int.TryParse(Console.ReadLine(), out int acilacakId))
                        yonetici.CihazAc(acilacakId);
                    else
                        Console.WriteLine("Hata: Geçersiz kimlik formatı.");
                    break;

                case "4":
                    Console.Write("Kapatmak istediğiniz cihazın Kimliği (ID): ");
                    if (int.TryParse(Console.ReadLine(), out int kapatilacakId))
                        yonetici.CihazKapat(kapatilacakId);
                    else
                        Console.WriteLine("Hata: Geçersiz kimlik formatı.");
                    break;

                case "5":
                    CihazAyarlaMenusu(yonetici);
                    break;

                case "0":
                    devam = false;
                    Console.WriteLine("Sistemden çıkılıyor...");
                    break;

                default:
                    Console.WriteLine("Hata: Geçersiz bir seçim yaptınız.");
                    break;
            }
        }
    }

    static void YeniCihazEkleMenusu(CihazYoneticisi yonetici)
    {
        Console.Write("Cihaz Kimliği (ID): ");
        if (!int.TryParse(Console.ReadLine(), out int kimlik))
        {
            Console.WriteLine("Hata: Kimlik sayısal bir değer olmalıdır.");
            return;
        }

        if (yonetici.CihazBul(kimlik) != null)
        {
            Console.WriteLine($"Hata: {kimlik} kimliğine sahip bir cihaz zaten mevcut!");
            return;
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
            yonetici.CihazEkle(new Lamba(kimlik, ad));
        else if (turSecim == "2")
            yonetici.CihazEkle(new Klima(kimlik, ad));
        else if (turSecim == "3")
            yonetici.CihazEkle(new GuvenlikSistemi(kimlik, ad));
        else
            Console.WriteLine("Hata: Geçersiz cihaz türü seçtiniz.");
    }

    static void CihazAyarlaMenusu(CihazYoneticisi yonetici)
    {
        Console.Write("Ayarlamak istediğiniz cihazın Kimliği (ID): ");
        if (!int.TryParse(Console.ReadLine(), out int kimlik))
        {
            Console.WriteLine("Hata: Geçersiz kimlik formatı.");
            return;
        }

        Cihaz cihaz = yonetici.CihazBul(kimlik);
        if (cihaz == null)
        {
            Console.WriteLine($"Hata: {kimlik} kimliğine sahip cihaz bulunamadı");
            return;
        }

        if (!(cihaz is IAyarlanabilir))
        {
            Console.WriteLine($"Hata: '{cihaz.Ad}' ayarlanabilir bir cihaz değildir");
            return;
        }

        if (!cihaz.AcikMi)
        {
            Console.WriteLine($"Hata: '{cihaz.Ad}' kapalı durumda! Ayar yapabilmek için önce açmalısınız.");
            return;
        }

        if (cihaz is Lamba)
            Console.Write("Yeni parlaklık değerini giriniz (1-100): ");
        else if (cihaz is Klima)
            Console.Write("Yeni hedef sıcaklık değerini giriniz (16-30 °C): ");

        if (!int.TryParse(Console.ReadLine(), out int yeniDeger))
        {
            Console.WriteLine("Hata: Sayısal bir değer girmelisiniz.");
            return;
        }

        yonetici.CihazAyarla(kimlik, yeniDeger);
    }
}
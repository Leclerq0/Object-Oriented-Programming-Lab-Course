using System;
using System.Collections.Generic;

namespace EvCihazlariYonetimi
{
    enum CihazTuru
    {
        Lamba = 1,
        Klima = 2,
        GuvenlikSistemi = 3
    }

    interface ICihaz
    {
        void Ac();
        void Kapat();
        void BilgileriGoster();
    }

    interface IAyarlanabilir
    {
        void Ayarla(int deger);
    }

    interface IBildirimServisi
    {
        void BildirimGonder(string mesaj);
    }

    class KonsolBildirimServisi : IBildirimServisi
    {
        public void BildirimGonder(string mesaj)
        {
            Console.WriteLine($"[BİLDİRİM] {mesaj}");
        }
    }

    abstract class Cihaz : ICihaz
    {
        public int Kimlik { get; set; }
        public string Ad { get; set; }
        public CihazTuru Tur { get; set; }
        public bool AcikMi { get; set; }

        protected Cihaz(int kimlik, string ad, CihazTuru tur)
        {
            Kimlik = kimlik;
            Ad = ad;
            Tur = tur;
            AcikMi = false;
        }

        public void Ac()
        {
            if (AcikMi)
            {
                Console.WriteLine(Ad + " zaten açık.");
            }
            else
            {
                AcikMi = true;
                Console.WriteLine(Ad + " açıldı.");
            }
        }

        public void Kapat()
        {
            if (!AcikMi)
            {
                Console.WriteLine(Ad + " zaten kapalı.");
            }
            else
            {
                AcikMi = false;
                Console.WriteLine(Ad + " kapatıldı.");
            }
        }

        public virtual void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: {Tur} | Durum: {durum}");
        }
    }

    class Lamba : Cihaz, IAyarlanabilir
    {
        public int Parlaklik { get; private set; }

        public Lamba(int kimlik, string ad) : base(kimlik, ad, CihazTuru.Lamba)
        {
            Parlaklik = 50;
        }

        public void Ayarla(int deger)
        {
            if (!AcikMi)
            {
                Console.WriteLine("Hata: Kapalı bir lamba ayarlanamaz.");
                return;
            }

            if (deger < 1 || deger > 100)
            {
                Console.WriteLine($"Hata: Parlaklık 1-100 arasında olmalıdır. Mevcut parlaklık (%{Parlaklik}) korundu.");
                return;
            }

            Parlaklik = deger;
            Console.WriteLine($"{Ad} parlaklığı %{Parlaklik} olarak ayarlandı.");
        }

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: {Tur} | Durum: {durum} | Parlaklık: %{Parlaklik}");
        }
    }

    class Klima : Cihaz, IAyarlanabilir
    {
        public int HedefSicaklik { get; private set; }

        public Klima(int kimlik, string ad) : base(kimlik, ad, CihazTuru.Klima)
        {
            HedefSicaklik = 24;
        }

        public void Ayarla(int deger)
        {
            if (!AcikMi)
            {
                Console.WriteLine("Hata: Kapalı bir klima ayarlanamaz.");
                return;
            }

            if (deger < 16 || deger > 30)
            {
                Console.WriteLine($"Hata: Hedef sıcaklık 16-30 C arasında olmalıdır. Mevcut sıcaklık ({HedefSicaklik} C) korundu.");
                return;
            }

            HedefSicaklik = deger;
            Console.WriteLine($"{Ad} hedef sıcaklığı {HedefSicaklik} C olarak ayarlandı.");
        }

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: {Tur} | Durum: {durum} | Hedef Sıcaklık: {HedefSicaklik} C");
        }
    }

    class GuvenlikSistemi : Cihaz
    {
        public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad, CihazTuru.GuvenlikSistemi)
        {
        }

        public override void BilgileriGoster()
        {
            base.BilgileriGoster();
        }
    }

    class CihazYoneticisi
    {
        private readonly List<Cihaz> _cihazlar;
        private readonly IBildirimServisi _bildirimServisi;

        public CihazYoneticisi(IBildirimServisi bildirimServisi)
        {
            _bildirimServisi = bildirimServisi;
            _cihazlar = new List<Cihaz>
            {
                new Lamba(1, "Lamba"),
                new Klima(2, "Klima"),
                new GuvenlikSistemi(3, "Güvenlik Sistemi")
            };
        }

        public Cihaz CihazBul(int kimlik)
        {
            foreach (Cihaz cihaz in _cihazlar)
            {
                if (cihaz.Kimlik == kimlik)
                {
                    return cihaz;
                }
            }
            return null;
        }

        public void CihazlariListele()
        {
            if (_cihazlar.Count == 0)
            {
                Console.WriteLine("Sistemde kayıtlı cihaz yok.");
                return;
            }

            foreach (Cihaz cihaz in _cihazlar)
            {
                cihaz.BilgileriGoster();
            }
        }

        public void CihazEkle(Cihaz yeniCihaz)
        {
            if (CihazBul(yeniCihaz.Kimlik) != null)
            {
                Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz zaten var.");
                return;
            }

            _cihazlar.Add(yeniCihaz);
            Console.WriteLine("Cihaz başarıyla eklendi.");
            _bildirimServisi.BildirimGonder($"{yeniCihaz.Ad} sisteme eklendi.");
        }

        public void CihazAc(int kimlik)
        {
            Cihaz cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı.");
                return;
            }

            bool oncekiDurum = cihaz.AcikMi;
            cihaz.Ac();

            if (!oncekiDurum && cihaz.AcikMi)
            {
                _bildirimServisi.BildirimGonder($"{cihaz.Ad} açıldı.");
            }
        }

        public void CihazKapat(int kimlik)
        {
            Cihaz cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı.");
                return;
            }

            bool oncekiDurum = cihaz.AcikMi;
            cihaz.Kapat();

            if (oncekiDurum && !cihaz.AcikMi)
            {
                _bildirimServisi.BildirimGonder($"{cihaz.Ad} kapatıldı.");
            }
        }

        public void CihazAyarla(int kimlik, int yeniDeger)
        {
            Cihaz cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı.");
                return;
            }

            IAyarlanabilir ayarlanabilirCihaz = cihaz as IAyarlanabilir;
            if (ayarlanabilirCihaz == null)
            {
                Console.WriteLine("Hata: Bu cihaz ayarlanabilir değildir.");
                return;
            }

            if (!cihaz.AcikMi)
            {
                Console.WriteLine("Hata: Kapalı bir cihaz ayarlanamaz. Önce cihazı açınız.");
                return;
            }

            ayarlanabilirCihaz.Ayarla(yeniDeger);

            if (cihaz is Lamba lamba && yeniDeger >= 1 && yeniDeger <= 100)
            {
                _bildirimServisi.BildirimGonder($"{lamba.Ad} parlaklığı %{lamba.Parlaklik} olarak ayarlandı.");
            }
            else if (cihaz is Klima klima && yeniDeger >= 16 && yeniDeger <= 30)
            {
                _bildirimServisi.BildirimGonder($"{klima.Ad} {klima.HedefSicaklik} dereceye ayarlandı.");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
            CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi);

            bool devam = true;

            while (devam)
            {
                Console.WriteLine("\n  * AKILLI EV CİHAZ YÖNETİMİ *");
                Console.WriteLine("1. Cihazları Listele");
                Console.WriteLine("2. Yeni Cihaz Ekle");
                Console.WriteLine("3. Cihaz Aç");
                Console.WriteLine("4. Cihaz Kapat");
                Console.WriteLine("5. Cihaz Ayarla");
                Console.WriteLine("6. Çıkış");
                Console.Write("Seçiminiz : ");
                string secim = Console.ReadLine();

                Console.WriteLine();

                switch (secim)
                {
                    case "1":
                        yonetici.CihazlariListele();
                        break;

                    case "2":
                        Console.Write("Cihaz Kimliği (sayı) : ");
                        int yeniKimlik;
                        if (!int.TryParse(Console.ReadLine(), out yeniKimlik))
                        {
                            Console.WriteLine("Hata: Geçerli bir sayı giriniz.");
                            break;
                        }

                        if (yonetici.CihazBul(yeniKimlik) != null)
                        {
                            Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz zaten var.");
                            break;
                        }

                        Console.Write("Cihaz Adı : ");
                        string yeniAd = Console.ReadLine();

                        Console.WriteLine("Cihaz Türü Seçiniz:");
                        Console.WriteLine("1. Lamba");
                        Console.WriteLine("2. Klima");
                        Console.WriteLine("3. GuvenlikSistemi");
                        Console.Write("Tür seçiminiz : ");
                        string turSecim = Console.ReadLine();

                        Cihaz yeniCihaz = null;
                        if (turSecim == "1")
                        {
                            yeniCihaz = new Lamba(yeniKimlik, yeniAd);
                        }
                        else if (turSecim == "2")
                        {
                            yeniCihaz = new Klima(yeniKimlik, yeniAd);
                        }
                        else if (turSecim == "3")
                        {
                            yeniCihaz = new GuvenlikSistemi(yeniKimlik, yeniAd);
                        }
                        else
                        {
                            Console.WriteLine("Hata: Geçersiz cihaz türü seçtiniz.");
                            break;
                        }

                        yonetici.CihazEkle(yeniCihaz);
                        break;

                    case "3":
                        Console.Write("Açmak istediğiniz cihazın kimliği: ");
                        int acilacakKimlik;
                        if (!int.TryParse(Console.ReadLine(), out acilacakKimlik))
                        {
                            Console.WriteLine("Hata: Geçerli bir sayı giriniz.");
                            break;
                        }

                        yonetici.CihazAc(acilacakKimlik);
                        break;

                    case "4":
                        Console.Write("Kapatmak istediğiniz cihazın kimliği : ");
                        int kapatilacakKimlik;
                        if (!int.TryParse(Console.ReadLine(), out kapatilacakKimlik))
                        {
                            Console.WriteLine("Hata: Geçerli bir sayı giriniz.");
                            break;
                        }

                        yonetici.CihazKapat(kapatilacakKimlik);
                        break;

                    case "5":
                        Console.Write("Ayarlamak istediğiniz cihazın kimliği : ");
                        int ayarlanacakKimlik;
                        if (!int.TryParse(Console.ReadLine(), out ayarlanacakKimlik))
                        {
                            Console.WriteLine("Hata: Geçerli bir sayı giriniz.");
                            break;
                        }

                        Cihaz ayarlanacakCihaz = yonetici.CihazBul(ayarlanacakKimlik);
                        if (ayarlanacakCihaz == null)
                        {
                            Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı.");
                            break;
                        }

                        if (!(ayarlanacakCihaz is IAyarlanabilir))
                        {
                            Console.WriteLine("Hata: Bu cihaz ayarlanabilir değildir.");
                            break;
                        }

                        if (!ayarlanacakCihaz.AcikMi)
                        {
                            Console.WriteLine("Hata: Kapalı bir cihaz ayarlanamaz. Önce cihazı açınız.");
                            break;
                        }

                        if (ayarlanacakCihaz is Lamba)
                        {
                            Console.Write("Yeni parlaklık değeri (1-100): ");
                        }
                        else if (ayarlanacakCihaz is Klima)
                        {
                            Console.Write("Yeni hedef sıcaklık değeri (16-30 C): ");
                        }

                        int yeniDeger;
                        if (!int.TryParse(Console.ReadLine(), out yeniDeger))
                        {
                            Console.WriteLine("Hata: Geçerli bir sayı giriniz. Mevcut değer korundu.");
                            break;
                        }

                        yonetici.CihazAyarla(ayarlanacakKimlik, yeniDeger);
                        break;

                    case "6":
                        devam = false;
                        Console.WriteLine("Programdan çıkılıyor...");
                        break;

                    default:
                        Console.WriteLine("Hata: Geçersiz seçim, lütfen 1-6 arası bir değer giriniz.");
                        break;
                }
            }
        }
    }
}

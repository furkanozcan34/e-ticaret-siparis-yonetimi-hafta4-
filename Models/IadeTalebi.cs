using System;

namespace ETicaretSiparisYonetimi.Models
{
    public enum IadeDurumu
    {
        Beklemede = 0,
        Onaylandi = 1,
        Reddedildi = 2
    }

    public class IadeTalebi
    {
        public int SiparisId { get; }
        public int UrunId { get; }
        public int Adet { get; }
        public decimal IadeTutari { get; }
        public string Neden { get; }
        public IadeDurumu Durum { get; private set; }
        public DateTime TalepTarihi { get; }

        public IadeTalebi(int siparisId, int urunId, int adet, decimal birimFiyat, string neden)
        {
            if (siparisId <= 0)
                throw new ArgumentException("Geçerli bir sipariş ID girilmelidir.", nameof(siparisId));
            if (urunId <= 0)
                throw new ArgumentException("Geçerli bir ürün ID girilmelidir.", nameof(urunId));
            if (adet <= 0)
                throw new ArgumentException("İade adedi sıfırdan büyük olmalıdır.", nameof(adet));
            if (birimFiyat <= 0)
                throw new ArgumentException("Birim fiyat sıfırdan büyük olmalıdır.", nameof(birimFiyat));
            if (string.IsNullOrWhiteSpace(neden))
                throw new ArgumentException("İade nedeni boş bırakılamaz.", nameof(neden));

            SiparisId = siparisId;
            UrunId = urunId;
            Adet = adet;
            IadeTutari = adet * birimFiyat;
            Neden = neden.Trim();
            Durum = IadeDurumu.Beklemede;
            TalepTarihi = DateTime.UtcNow;
        }

        public void Onayla()
        {
            if (Durum != IadeDurumu.Beklemede)
                throw new InvalidOperationException("Yalnızca bekleyen iade talepleri onaylanabilir.");

            Durum = IadeDurumu.Onaylandi;
        }

        public void Reddet(string gerekce)
        {
            if (Durum != IadeDurumu.Beklemede)
                throw new InvalidOperationException("Yalnızca bekleyen iade talepleri reddedilebilir.");
            if (string.IsNullOrWhiteSpace(gerekce))
                throw new ArgumentException("Red gerekçesi boş bırakılamaz.", nameof(gerekce));

            Durum = IadeDurumu.Reddedildi;
        }
    }
}

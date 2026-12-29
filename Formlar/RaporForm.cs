using System;
using System.Data;
using ETicaretSiparisYonetimi.Data;
using ETicaretSiparisYonetimi.Models;

namespace ETicaretSiparisYonetimi.Forms
{
    public class RaporForm
    {
        private readonly VeriTabani _veriTabani;
        private IadeTalebi _aktifTalep;

        public int Width { get; set; } = 640;

        public RaporForm(VeriTabani veriTabani)
        {
            _veriTabani = veriTabani ?? throw new ArgumentNullException(nameof(veriTabani));
        }

        public void YeniIadeTalebiHazirla(int siparisId, int urunId, int adet, decimal birimFiyat, string neden)
        {
            _aktifTalep = new IadeTalebi(siparisId, urunId, adet, birimFiyat, neden);
        }

        public void AktifIadeyiOnaylaVeKaydet()
        {
            if (_aktifTalep == null)
                throw new InvalidOperationException("Önce bir iade talebi oluşturulmalıdır.");

            _veriTabani.IadeOnaylaVeStokGeriAl(_aktifTalep);
        }

        public DataTable GunlukRaporuGetir(DateTime tarih)
        {
            return _veriTabani.GunlukOzetGetir(tarih);
        }
    }
}

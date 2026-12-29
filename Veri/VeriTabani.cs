using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ETicaretSiparisYonetimi.Models;

namespace ETicaretSiparisYonetimi.Data
{
    public class VeriTabani
    {
        private readonly string _baglantiCumlesi;

        public VeriTabani(string baglantiCumlesi)
        {
            if (string.IsNullOrWhiteSpace(baglantiCumlesi))
                throw new ArgumentException("Bağlantı cümlesi boş olamaz.", nameof(baglantiCumlesi));

            _baglantiCumlesi = baglantiCumlesi;
        }

        public void IadeOnaylaVeStokGeriAl(IadeTalebi talep)
        {
            if (talep == null)
                throw new ArgumentNullException(nameof(talep));

            talep.Onayla();

            using (var baglanti = new SqlConnection(_baglantiCumlesi))
            {
                baglanti.Open();
                using (var islem = baglanti.BeginTransaction())
                {
                    try
                    {
                        const string stokGuncelleSql = @"
                            UPDATE Urunler
                            SET Stok = Stok + @Adet
                            WHERE UrunId = @UrunId;";

                        using (var cmdStok = new SqlCommand(stokGuncelleSql, baglanti, islem))
                        {
                            cmdStok.Parameters.Add("@Adet", SqlDbType.Int).Value = talep.Adet;
                            cmdStok.Parameters.Add("@UrunId", SqlDbType.Int).Value = talep.UrunId;
                            int etkilenen = cmdStok.ExecuteNonQuery();
                            if (etkilenen == 0)
                                throw new InvalidOperationException("İlgili ürün bulunamadı.");
                        }

                        const string iadeKaydetSql = @"
                            INSERT INTO IadeTalepleri (SiparisId, UrunId, Adet, IadeTutari, Neden, Durum, TalepTarihi)
                            VALUES (@SiparisId, @UrunId, @Adet, @IadeTutari, @Neden, @Durum, @TalepTarihi);";

                        using (var cmdIade = new SqlCommand(iadeKaydetSql, baglanti, islem))
                        {
                            cmdIade.Parameters.Add("@SiparisId", SqlDbType.Int).Value = talep.SiparisId;
                            cmdIade.Parameters.Add("@UrunId", SqlDbType.Int).Value = talep.UrunId;
                            cmdIade.Parameters.Add("@Adet", SqlDbType.Int).Value = talep.Adet;
                            cmdIade.Parameters.Add("@IadeTutari", SqlDbType.Decimal).Value = talep.IadeTutari;
                            cmdIade.Parameters.Add("@Neden", SqlDbType.NVarChar, 300).Value = talep.Neden;
                            cmdIade.Parameters.Add("@Durum", SqlDbType.Int).Value = (int)talep.Durum;
                            cmdIade.Parameters.Add("@TalepTarihi", SqlDbType.DateTime).Value = talep.TalepTarihi;
                            cmdIade.ExecuteNonQuery();
                        }

                        islem.Commit();
                    }
                    catch
                    {
                        islem.Rollback();
                        throw;
                    }
                }
            }
        }

        public DataTable GunlukOzetGetir(DateTime tarih)
        {
            const string sql = @"
                SELECT Durum, COUNT(*) AS Adet, ISNULL(SUM(ToplamTutar), 0) AS ToplamCiro
                FROM Siparisler
                WHERE CAST(OlusturmaTarihi AS DATE) = @Tarih
                GROUP BY Durum;";

            using (var baglanti = new SqlConnection(_baglantiCumlesi))
            using (var komut = new SqlCommand(sql, baglanti))
            {
                komut.Parameters.Add("@Tarih", SqlDbType.Date).Value = tarih.Date;
                using (var adaptor = new SqlDataAdapter(komut))
                {
                    var tablo = new DataTable();
                    adaptor.Fill(tablo);
                    return tablo;
                }
            }
        }
    }
}

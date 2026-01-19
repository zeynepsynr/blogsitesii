using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace zeynepwebsite
{
    public partial class AramaSonuc : System.Web.UI.Page
    {
        blogsitesiEntities db = new blogsitesiEntities();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) // Sayfa ilk açıldığında çalışsın
            {
                // 1. Linkten gelen kelimeyi yakala
                // Default.aspx'ten gönderdiğimiz ?kelime=... kısmını alıyoruz
                string kelime = Request.QueryString["kelime"];

                // BOŞLUK KONTROLÜ: Eğer boşsa hata vermesin
                if (string.IsNullOrEmpty(kelime))
                {
                    lblBulunamadi.Visible = true;
                    return;
                }
                // 2. Kelimeyi komple küçük harfe çevir (Büyük/Küçük derdini bitirir)
                string kucukKelime = kelime.ToLower();

                // 2. Kullanıcıya "Şunu aradınız: Elma" diye göster
                lblAranan.Text = kelime;

                // 3. ARAMA SORGUSU
                // Başlığında (Contains) VEYA İçeriğinde bu kelime geçenleri getir.
                var sonuclar = (from yazi in db.Yazilar
                                join kullanici in db.Kullanicilar on yazi.YazarID equals kullanici.KullaniciID
                                select new
                                {
                                    // HTML tarafında ne kullandıysak (Eval), burada o ismi veriyoruz:

                                    YaziID = yazi.YaziID,
                                    Baslik = yazi.Baslik,
                                    Icerik = yazi.Icerik,

                                    // Ekran görüntüsünde sütun adı 'YayinTarihi' olduğu için:
                                    YayinTarihi = yazi.YayinTarihi,

                                    // Ekran görüntüsünde yazar adı 'AdSoyad' olduğu için:
                                    // Ama biz HTML'de Eval("Yazar") dedik, o yüzden ismini 'Yazar' yapıyoruz.
                                    Yazar = kullanici.AdSoyad
                                })
                                 .Where(x => x.Baslik.ToLower().Contains(kucukKelime) ||
                                             x.Icerik.ToLower().Contains(kucukKelime) ||
                                             x.Yazar.ToLower().Contains(kucukKelime)
                                 ).ToList();

                // 4. Sonuç var mı?
                if (sonuclar.Count > 0)
                {
                    // Varsa Repeater'a doldur
                    rpSonuc.DataSource = sonuclar;
                    rpSonuc.DataBind();
                }
                else
                {
                    // Yoksa "Bulunamadı" mesajını görünür yap
                    lblBulunamadi.Visible = true;
                }

            }
        }
    }
}
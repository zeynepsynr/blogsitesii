using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace zeynepwebsite
{
    public partial class YazarYazilari : System.Web.UI.Page
    {
        blogsitesiEntities db = new blogsitesiEntities();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // 1. Linkten gelen ID'yi al (Yazarlar.aspx sayfasından geliyor)
                // Örn: YazarYazilari.aspx?id=5
                string idStr = Request.QueryString["id"];

                // Eğer ID gelmediyse ana sayfaya at (Hata olmasın)
                if (string.IsNullOrEmpty(idStr))
                {
                    Response.Redirect("Default.aspx");
                }

                int yazarID = Convert.ToInt32(idStr);


                // 2. Yazarın Adını Bulup Başlığa Yazalım
                var secilenYazar = db.Kullanicilar.Find(yazarID);
                if (secilenYazar != null)
                {
                    lblYazarAdi.Text = secilenYazar.AdSoyad;
                }

                // 3. Sadece Bu Yazara Ait Yazıları Getir (FİLTRELEME)
                var yazilar = (from yazi in db.Yazilar
                               join kullanici in db.Kullanicilar on yazi.YazarID equals kullanici.KullaniciID
                               where yazi.YazarID == yazarID // <-- İŞTE KRİTİK NOKTA BURASI
                               select new
                               {
                                   YaziID = yazi.YaziID,
                                   Baslik = yazi.Baslik,
                                   Icerik = yazi.Icerik,
                                   YayinTarihi = yazi.YayinTarihi, // Senin veritabanı ismin
                                   Yazar = kullanici.AdSoyad       // Senin veritabanı ismin
                               }).ToList();

                // 4. Listeyi Doldur
                if (yazilar.Count > 0)
                {
                    rpYazarYazilari.DataSource = yazilar;
                    rpYazarYazilari.DataBind();
                }
                else
                {
                    lblUyari.Visible = true; // "Hiç yazı yok" uyarısı
                }

            }
        }
    }
}
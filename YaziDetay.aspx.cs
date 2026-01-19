using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace zeynepwebsite
{
    public partial class YaziDetay : System.Web.UI.Page
    {
        blogsitesiEntities db = new blogsitesiEntities();
        protected void Page_Load(object sender, EventArgs e)
        {
            // Sayfa ilk açıldığında çalıştır (PostBack değilse)
            if (!IsPostBack)
            {
                // Linkten ID geldi mi? (YaziDetay.aspx?id=5)
                if (Request.QueryString["id"] != null)
                {
                    // 1. ID'yi al
                    int id = Convert.ToInt32(Request.QueryString["id"]);

                    // 2. Yazıyı veritabanından bul
                    var yazi = db.Yazilar.Find(id);

                    if (yazi != null)
                    {
                        // --- VERİLERİ EKRANA YAZDIR ---
                        lblBaslik.Text = yazi.Baslik;
                        lblIcerik.Text = yazi.Icerik; // İçerik uzun metin olarak gelecek
                        lblTarih.Text = Convert.ToDateTime(yazi.YayinTarihi).ToString("dd MMMM yyyy");

                        // OKUNMA SAYISINI ARTIRMA İŞLEMİ
                        // Mevcut sayıyı 1 artırıyoruz
                        yazi.OkunmaSayisi = yazi.OkunmaSayisi + 1;

                        // Güncel sayıyı ekrana yaz
                        lblOkunma.Text = yazi.OkunmaSayisi.ToString();

                        // Değişikliği (Okunma sayısını) veritabanına kaydet
                        db.SaveChanges();


                        // --- YAZAR ADINI BULMA ---
                        // Yazi tablosunda sadece YazarID var (Örn: 1). Bize isim lazım.
                        // Kullanicilar tablosundan bu ID'ye sahip kişiyi buluyoruz.
                        var yazar = db.Kullanicilar.Find(yazi.YazarID);
                        if (yazar != null)
                        {
                            lblYazar.Text = yazar.AdSoyad;
                        }
                        // --- YORUMLARI LİSTELEME ---
                        // Sadece BU yazıya ait olan (Where x.YaziID == id) yorumları getir
                        var yorumlar = (from x in db.Yorumlar
                                        where x.YaziID == id
                                        orderby x.YorumID descending // En yeni yorum en üstte olsun
                                        select x).ToList();

                        Repeater1.DataSource = yorumlar;
                        Repeater1.DataBind();

                        // Eğer hiç yorum yoksa "Henüz yorum yok" panelini aç, varsa kapat
                        if (yorumlar.Count == 0)
                        {
                            pnlYorumYok.Visible = true;
                        }
                        else
                        {
                            pnlYorumYok.Visible = false;
                        }
                    }
                    else
                    {
                        // ID var ama veritabanında böyle bir yazı yoksa
                        Response.Redirect("Default.aspx");
                    }
                }
                else
                {
                    // ID hiç gönderilmediyse ana sayfaya at
                    Response.Redirect("Default.aspx");
                }
            }

        }
        protected void btnYorumYap_Click(object sender, EventArgs e)
        {
            // 1. Linkten Yazı ID'sini alıyoruz (Hangi yazıya yorum yapılıyor?)
            // Eğer ID yoksa işlem yapma
            if (Request.QueryString["id"] == null) return;

            int yaziID = Convert.ToInt32(Request.QueryString["id"]);

            // 2. Yeni Yorum Nesnesi Oluştur
            Yorumlar y = new Yorumlar();

            y.AdSoyad = txtAdSoyad.Text;    // Kutudan adı al
            y.YorumIcerik = txtYorum.Text;  // Kutudan yorumu al
            y.YaziID = yaziID;              // Hangi yazıya yapıldığını ekle
            y.YorumTarihi = DateTime.Now;   // Şu anki tarih

            // Varsayılan olarak yorum onaylı olsun (Yazar panelinde onaysız yapmak istersen false yaparsın)
            y.Onay = true;

            // 3. Veritabanına Ekle ve Kaydet
            db.Yorumlar.Add(y);
            db.SaveChanges();

            // 4. Sayfayı Yenile (Yorum listeye düşsün diye)
            // Aynı sayfaya yönlendiriyoruz
            Response.Redirect("YaziDetay.aspx?id=" + yaziID);
        }


    }

    
}
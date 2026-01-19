using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace zeynepwebsite
{
    public partial class Iletisim : System.Web.UI.Page
    {
        blogsitesiEntities db = new blogsitesiEntities();
        protected void Page_Load(object sender, EventArgs e)
        {
            

        }
        protected void btnGonder_Click(object sender, EventArgs e)
        {
            // 1. Yeni Mesaj Nesnesi Oluştur
            Mesajlar m = new Mesajlar();

            // 2. Kutulardaki verileri doldur
            m.GonderenAdSoyad = txtAdSoyad.Text;
            m.GonderenEmail = txtMail.Text;
            m.Konu = txtKonu.Text;
            m.MesajIcerik = txtMesaj.Text;
            m.Tarih = DateTime.Now;

            m.OkunduMu = false; // Yeni mesaj henüz okunmadı
            // m.AliciID kısmını boş bırakıyoruz çünkü bu Genel Site Mesajı.

            // 3. Veritabanına Ekle
            db.Mesajlar.Add(m);
            db.SaveChanges();

            // 4. Kullanıcıya bilgi ver ve kutuları temizle
            lblSonuc.Text = "Mesajınız başarıyla gönderildi! Teşekkürler.";
            lblSonuc.ForeColor = System.Drawing.Color.Green;

            // Kutuları temizleyelim
            txtAdSoyad.Text = "";
            txtMail.Text = "";
            txtKonu.Text = "";
            txtMesaj.Text = "";
        }
    }
}
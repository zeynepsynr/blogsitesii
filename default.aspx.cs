using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace zeynepwebsite
{
    public partial class _default : System.Web.UI.Page
    {
        sqlsinif bgl = new sqlsinif();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // 2. Bağlantıyı aç
                SqlConnection baglanti = bgl.BaglantiGetir();

                // 3. SQL Sorgusu: Yazıları ve o yazıyı yazan yazarın adını getir.
                // INNER JOIN: İki tabloyu ortak alan (YazarID = KullaniciID) üzerinden birleştirir.
                SqlCommand komut = new SqlCommand("SELECT Y.YaziID, Y.Baslik, Y.Icerik, Y.YayinTarihi, K.AdSoyad FROM Yazilar Y INNER JOIN Kullanicilar K ON Y.YazarID = K.KullaniciID", baglanti);

                SqlDataReader dr = komut.ExecuteReader();

                // 4. Veriyi Repeater'a yükle
                Repeater1.DataSource = dr;
                Repeater1.DataBind();

                // 5. Bağlantıyı kapat
                baglanti.Close();
            }

        }
        protected void btnAra_Click(object sender, EventArgs e)
        {
            // Kutudaki yazıyı alıp AramaSonuc sayfasına yolla
            Response.Redirect("AramaSonuc.aspx?kelime=" + txtArama.Text);
        }
    }
}
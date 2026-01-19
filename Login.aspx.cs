using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace zeynepwebsite
{
    public partial class Login : System.Web.UI.Page
    {
        sqlsinif bgl = new sqlsinif();
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void btnGiris_Click(object sender, EventArgs e)
        {
            // Bağlantıyı aç
            SqlConnection baglanti = bgl.BaglantiGetir();

            // SQL Sorgusu: Bu mail ve şifreye sahip bir kullanıcı var mı?
            SqlCommand komut = new SqlCommand("SELECT * FROM Kullanicilar WHERE Email=@p1 AND Sifre=@p2", baglanti);
            komut.Parameters.AddWithValue("@p1", txtMail.Text);
            komut.Parameters.AddWithValue("@p2", txtSifre.Text);

            SqlDataReader dr = komut.ExecuteReader();

            if (dr.Read()) // Eğer veritabanından bir kayıt dönerse (Giriş Başarılı)
            {
                // --- KRİTİK NOKTA: SESSION OLUŞTURMA ---
                // Kullanıcının bilgilerini sunucu hafızasına alıyoruz.
                Session["KullaniciID"] = dr["KullaniciID"].ToString();
                Session["AdSoyad"] = dr["AdSoyad"].ToString();
                Session["Rol"] = dr["Rol"].ToString();

                // Rolüne göre yönlendirme yapalım
                if (Session["Rol"].ToString() == "Yazar")
                {
                    // Yazar ise Yazar Paneline (Henüz yapmadık ama anasayfaya gitsin şimdilik)
                    Response.Redirect("Default.aspx");
                }
                else
                {
                    // Okur ise Anasayfaya
                    Response.Redirect("Default.aspx");
                }
            }
            else
            {
                // Giriş Başarısız
                lblHata.Text = "Hatalı E-Mail veya Şifre girdiniz!";
            }

            baglanti.Close();
        }
    }
}
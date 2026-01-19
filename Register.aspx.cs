using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace zeynepwebsite
{
    public partial class Register : System.Web.UI.Page
    {
        sqlsinif bgl = new sqlsinif();  
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnKayit_Click(object sender, EventArgs e)
        {
            if (txtAd.Text == "" || txtMail.Text == "" || txtSifre.Text == "")
            {
                lblSonuc.Text = "Lütfen tüm alanları doldurun!";
                lblSonuc.ForeColor = System.Drawing.Color.Red;
                return;
            }

            try
            {
                // 3. Veritabanına Ekleme İşlemi
                SqlConnection baglanti = bgl.BaglantiGetir();

                // SQL Sorgusu: Parametreli kullanarak güvenliği sağlıyoruz
                SqlCommand komut = new SqlCommand("INSERT INTO Kullanicilar (AdSoyad, Email, Sifre, Rol) VALUES (@p1, @p2, @p3, @p4)", baglanti);

                komut.Parameters.AddWithValue("@p1", txtAd.Text);
                komut.Parameters.AddWithValue("@p2", txtMail.Text);
                komut.Parameters.AddWithValue("@p3", txtSifre.Text);

                // DropDownList'ten seçilen değeri alıyoruz (Okur veya Yazar)
                komut.Parameters.AddWithValue("@p4", ddlRol.SelectedValue);

                komut.ExecuteNonQuery(); // İşlemi gerçekleştir
                baglanti.Close();

                // Başarılı olursa
                lblSonuc.Text = "Kayıt Başarılı! Giriş sayfasına yönlendiriliyorsunuz...";
                lblSonuc.ForeColor = System.Drawing.Color.Green;

                // 2 saniye sonra giriş sayfasına gitmesi için (Javascript hilesi)
                Response.AddHeader("REFRESH", "2;URL=Login.aspx");
            }
            catch (Exception)
            {
                // Eğer aynı mail adresiyle kayıt olunmaya çalışılırsa veritabanı hata verir
                lblSonuc.Text = "Bu mail adresi zaten kayıtlı veya bir hata oluştu.";
                lblSonuc.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}
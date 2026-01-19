using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace zeynepwebsite
{
    public partial class Logout : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // 1. Session'ı Temizle (İçindeki verileri sil)
            Session.RemoveAll();

            // 2. Oturumu Tamamen İptal Et (Sunucudaki kimliği yak)
            Session.Abandon();

            // 3. Kullanıcıyı Giriş Sayfasına (veya Ana Sayfaya) Gönder
            Response.Redirect("Login.aspx");

        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace zeynepwebsite
{
    public partial class Site1 : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["KullaniciID"] == null)
            {
                // --- GİRİŞ YAPMAMIŞ (MİSAFİR) ---
                pnlMisafir.Visible = true; // Giriş/Kayıt butonlarını göster
                pnlYazar.Visible = false;  // Yazar menüsünü gizle
                pnlOkur.Visible = false;   // Okur menüsünü gizle
            }
            else
            {
                // --- GİRİŞ YAPMIŞ ---
                pnlMisafir.Visible = false; // Giriş butonlarını gizle

                // Peki kim giriş yapmış? Rolüne bakıyoruz.
                if (Session["Rol"].ToString() == "Yazar")
                {
                    pnlYazar.Visible = true; // Yazar menüsünü aç
                    pnlOkur.Visible = false;
                }
                else if (Session["Rol"].ToString() == "Okur")
                {
                    pnlYazar.Visible = false;
                    pnlOkur.Visible = true; // Okur menüsünü aç
                }

            }
        }
    }
}
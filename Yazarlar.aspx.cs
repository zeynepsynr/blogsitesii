using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace zeynepwebsite
{
    
    public partial class Yazarlar : System.Web.UI.Page
    {
        blogsitesiEntities db = new blogsitesiEntities();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                blogsitesiEntities db = new blogsitesiEntities();

                // Tüm kullanıcıları çekiyoruz
                // Eğer sadece yazarları çekmek istersen:
                var yazarlar = db.Kullanicilar.Where(x => x.Rol == "Yazar").ToList();


                rpYazarlar.DataSource = yazarlar;
                rpYazarlar.DataBind();

            }
        }
    }
}
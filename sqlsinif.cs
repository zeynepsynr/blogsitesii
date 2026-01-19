using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace zeynepwebsite
{
    public class sqlsinif
    {
        public SqlConnection BaglantiGetir()
        {
            // Web.config dosyasından 'BlogBaglanti' ismini okuyoruz
            string baglantiCumlesi = ConfigurationManager.ConnectionStrings["BlogBaglanti"].ConnectionString;

            SqlConnection baglanti = new SqlConnection(baglantiCumlesi);

            // Bağlantıyı açıp gönderiyoruz
            baglanti.Open();
            return baglanti;
        }
    }
}
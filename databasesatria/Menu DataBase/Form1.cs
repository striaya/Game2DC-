using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Menu_DataBase
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo { FileName = @"C:\Visual Comunity\Database satria\databasesatria\databasesatria\bin\Debug\databasesatria.exe" });
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo { FileName = @"C:\Visual Comunity\Database satria\databasesatria\Home Data Base\bin\Debug\Home Data Base.exe" });
            this.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string nomorWhatsApp = "6285716700904";
            string pesan = "Halo, Saya Tertarik Dengan Website Anda";

            string urlPesan = System.Net.WebUtility.UrlEncode(pesan);
            string waUrl = $"https://whatsapp.com/dl/{nomorWhatsApp}?text={urlPesan}";

            Process.Start(new ProcessStartInfo
            {
                FileName = waUrl,
                UseShellExecute = true
            });
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string instagramurl = "https://www.instagram.com/striayoselino?igsh=MThuNHV3MXF2ZGcwNA==";

            Process.Start(new ProcessStartInfo
            {
                FileName = instagramurl,
                UseShellExecute = true
            });
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo { FileName = @"C:\Visual Comunity\Database satria\databasesatria\tokodatabase\bin\Debug\tokodatabase.exe" });
            this.Close();
       
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo { FileName = @"C:\Visual Comunity\Database satria\databasesatria\game 2d ksatriyau\bin\Debug\game 2d ksatriyau.exe" });
            this.Close();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            
        }
    }
}

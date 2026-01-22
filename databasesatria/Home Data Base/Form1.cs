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

namespace Home_Data_Base
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://www.smkn64-jkt.sch.id/",
                UseShellExecute = true
            });
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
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

        private void button1_Click(object sender, EventArgs e)
        {
            string instagramurl = "https://www.instagram.com/striayoselino?igsh=MThuNHV3MXF2ZGcwNA==";

            Process.Start(new ProcessStartInfo
            {
                FileName = instagramurl,
                UseShellExecute = true
            });
        }

        private void exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void login_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo { FileName = @"C:\Visual Comunity\Database satria\databasesatria\LoginDataBase\bin\Debug\LoginDataBase.exe" });
            this.Close();
        }
    }
}

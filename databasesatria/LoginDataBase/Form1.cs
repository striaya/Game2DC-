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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace LoginDataBase
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            passwords.UseSystemPasswordChar = true;

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonlogin_Click(object sender, EventArgs e)
        {
            string username = usernames.Text;
            string password = passwords.Text;

            if (usernames.Text == "ksatriyau" && passwords.Text == "striayoselino")
            {
                Process.Start(new ProcessStartInfo { FileName = @"C:\Visual Comunity\Database satria\databasesatria\Menu DataBase\bin\Debug\Menu DataBase.exe" });
                this.Close();
            } else
            {
                MessageBox.Show("Username atau Password yang anda masukan tidak sesuai!", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                passwords.Clear();
                passwords.Focus();

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            usernames.Text = "";
            passwords.Text = "";
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start(new ProcessStartInfo { FileName = @"C:\Visual Comunity\Database satria\databasesatria\Home Data Base\bin\Debug\Home Data Base.exe" });
            this.Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void usernames_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                passwords.Focus();
            }
        }

        private void usernames_TextChanged(object sender, EventArgs e)
        {

        }

        private void passwords_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                buttonlogin.PerformClick();
            }
        }
    }
}

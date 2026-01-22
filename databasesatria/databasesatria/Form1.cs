using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Diagnostics;

namespace databasesatria
{
    public partial class Form1 : Form
    {

        public string idterpilih;
        SqlConnection koneksi = new SqlConnection(databasesatria.Properties.Resources.String1.ToString());
        public SqlCommand cmd;

        public Form1()
        {
            InitializeComponent();
            tampilkandata();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void tampilkandata()
        {
            SqlDataAdapter DA = new SqlDataAdapter("SELECT * FROM yslino", koneksi);
            DataSet DS = new DataSet();
            DA.Fill(DS);
            DGlaporan.DataSource = DS.Tables[0];
        }

        private void refresh()
        {
            koneksi.Close();
            tampilkandata();
            carilaporan.Clear();
            namalengkap.Clear();
            nik.Clear();
            tanggallahir.Clear();
            jeniskelamin.Clear();
            alamat.Clear();
            notelepon.Clear();
            email.Clear();
        }

        private void tambah()
        {
            koneksi.Open();
            cmd = new SqlCommand("INSERT INTO yslino VALUES('" + namalengkap.Text + "','" + nik.Text + "','" + tanggallahir.Text + "','" + jeniskelamin.Text + "','" + alamat.Text + "','" + notelepon.Text + "','" + email.Text + "')", koneksi);      
            cmd.ExecuteNonQuery();
            MessageBox.Show("Tambah Data Laporan Berhasil", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ganti()
        {
            koneksi.Open();
            cmd = new SqlCommand("UPDATE yslino SET nama='" + namalengkap.Text + "', nik='" + nik.Text + "', tanggallahir='" + tanggallahir.Text + "', jeniskelamin='" +jeniskelamin.Text + "', alamat='" +alamat.Text + "', nohp='" +notelepon.Text + "', email='" +email.Text +"' WHERE id='" +idterpilih+ "' ", koneksi);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Ganti Data Laporan Berhasil", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void hapus()
        {
            koneksi.Open();
            cmd = new SqlCommand("DELETE FROM yslino WHERE id='" + idterpilih + "' ", koneksi);
            cmd.ExecuteNonQuery();  
            MessageBox.Show("Hapus Data Laporan Berhasil", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void cari()
        {
            SqlDataAdapter DA  = new SqlDataAdapter("SELECT * FROM yslino WHERE nama LIKE '%" + carilaporan.Text + "%' ",koneksi);  
            DataSet DS = new DataSet();
            DA.Fill(DS);
            DGlaporan.DataSource = DS.Tables[0];
        }

        private void carilaporan_TextChanged(object sender, EventArgs e)
        {
            cari();
        }

        private void DGlaporan_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int row = DGlaporan.CurrentCell.RowIndex;
            idterpilih = DGlaporan.Rows[row].Cells[0].Value.ToString();
            namalengkap.Text = DGlaporan.Rows[row].Cells[1].Value.ToString();
            nik.Text = DGlaporan.Rows[row].Cells[2].Value.ToString();
            tanggallahir.Text = DGlaporan.Rows[row].Cells[3].Value.ToString();
            jeniskelamin.Text = DGlaporan.Rows[row].Cells[4].Value.ToString();
            alamat.Text = DGlaporan.Rows[row].Cells[5].Value.ToString();
            notelepon.Text = DGlaporan.Rows[row].Cells[6].Value.ToString();
            email.Text = DGlaporan.Rows[row].Cells[7].Value.ToString();
        }

        private void Tambah_Click(object sender, EventArgs e)
        {
            tambah();
            refresh();
        }

        private void Ganti_Click(object sender, EventArgs e)
        {
            ganti();
            refresh();
        }

        private void Hapus_Click(object sender, EventArgs e)
        {
            hapus();
            refresh();
        }

        private void namalengkap_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void namalengkap_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                nik.Focus();
            }
        }

        private void nik_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                tanggallahir.Focus();
            }
        }

        private void tanggallahir_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                jeniskelamin.Focus();
            }
        }

        private void jeniskelamin_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                alamat.Focus();
            }
        }

        private void alamat_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                notelepon.Focus();
            }
        }

        private void notelepon_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                email.Focus();
            }
        }

        private void email_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                Tambah.PerformClick(); 
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo { FileName = @"C:\Visual Comunity\Database satria\databasesatria\Menu DataBase\bin\Debug\Menu DataBase.exe" });
            this.Close();
        }
    }
}

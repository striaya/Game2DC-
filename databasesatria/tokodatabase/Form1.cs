using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace tokodatabase
{
    public partial class Form1 : Form
    {

        public string idterpilih;
        SqlConnection koneksi = new SqlConnection(tokodatabase.Properties.Resources.String1.ToString());
        public SqlCommand cmd;
        public Form1()
        {
            InitializeComponent();
            tampilkandata();
        }

        private void tampilkandata()
        {
            SqlDataAdapter DA = new SqlDataAdapter("SELECT * FROM ecommers", koneksi);
            DataSet DS = new DataSet();
            DA.Fill(DS);
            DGlaporan.DataSource = DS.Tables[0];
        }

        private void refresh()
        {
            koneksi.Close();
            tampilkandata();
            produk.Text = "";
            stok.Text = "";
            harga.Text = "";
            pelanggan.Text = "";
            pesanan.Text = "";
            pembayaran.Text = "";
        }

        private void tambah()
        {
            koneksi.Open();
            cmd = new SqlCommand("INSERT INTO ecommers VALUES('" + produk.Text + "','" + stok.Text + "','" + harga.Text + "','" + pelanggan.Text + "','" + pesanan.Text + "','" + pembayaran.Text + "')", koneksi);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Tambah Data Sistem Toko Berhasil", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ganti()
        {
            koneksi.Open();
            cmd = new SqlCommand("UPDATE ecommers SET produk='" + produk.Text + "', stok='" + stok.Text + "', harga='" + harga.Text + "', pelanggan='" + pelanggan.Text + "', pesanan='" + pesanan.Text + "', pembayaran='" + pembayaran.Text + "' WHERE id='" + idterpilih + "' ", koneksi);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Ganti Data Sistem Toko Berhasil", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void hapus()
        {
            koneksi.Open();
            cmd = new SqlCommand("DELETE FROM ecommers WHERE id='" + idterpilih + "' ", koneksi);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Hapus Data Sistem Toko Berhasil", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void cari()
        {
            SqlDataAdapter DA = new SqlDataAdapter("SELECT * FROM ecommers WHERE produk LIKE '%" + carilaporan.Text + "%' ", koneksi);
            DataSet DS = new DataSet();
            DA.Fill(DS);
            DGlaporan.DataSource = DS.Tables[0];
        }

        private void Cari_Click(object sender, EventArgs e)
        {
            cari();
        }

        private void DGlaporan_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int row = DGlaporan.CurrentCell.RowIndex;
            idterpilih = DGlaporan.Rows[row].Cells[0].Value.ToString();
            produk.Text = DGlaporan.Rows[row].Cells[1].Value.ToString();
            stok.Text = DGlaporan.Rows[row].Cells[2].Value.ToString();
            harga.Text = DGlaporan.Rows[row].Cells[3].Value.ToString();
            pelanggan.Text = DGlaporan.Rows[row].Cells[4].Value.ToString();
            pesanan.Text = DGlaporan.Rows[row].Cells[5].Value.ToString();
            pembayaran.Text = DGlaporan.Rows[row].Cells[6].Value.ToString();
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

        private void produk_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                stok.Focus();
            }
        }

        private void stok_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                harga.Focus();
            }
        }

        private void harga_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                pelanggan.Focus();
            }
        }

        private void pelanggan_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                pesanan.Focus();
            }
        }

        private void pesanan_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                pembayaran.Focus();
            }
        }

        private void pembayaran_KeyDown(object sender, KeyEventArgs e)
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

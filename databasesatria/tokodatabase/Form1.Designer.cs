namespace tokodatabase
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label9 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.namaproduk = new System.Windows.Forms.Label();
            this.pelanggan = new System.Windows.Forms.TextBox();
            this.harga = new System.Windows.Forms.TextBox();
            this.stok = new System.Windows.Forms.TextBox();
            this.pesanan = new System.Windows.Forms.TextBox();
            this.pembayaran = new System.Windows.Forms.TextBox();
            this.produk = new System.Windows.Forms.TextBox();
            this.Cetak = new System.Windows.Forms.Button();
            this.Hapus = new System.Windows.Forms.Button();
            this.Tambah = new System.Windows.Forms.Button();
            this.Ganti = new System.Windows.Forms.Button();
            this.Cari = new System.Windows.Forms.Button();
            this.carilaporan = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.DGlaporan = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGlaporan)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.OrangeRed;
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Location = new System.Drawing.Point(1, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(158, 453);
            this.panel1.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Transparent;
            this.button1.BackgroundImage = global::tokodatabase.Properties.Resources._588a6507d06f6719692a2d15;
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Lavender;
            this.button1.Location = new System.Drawing.Point(0, 419);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(158, 31);
            this.button1.TabIndex = 47;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.White;
            this.pictureBox1.BackgroundImage = global::tokodatabase.Properties.Resources.jasa_pembuatan_toko_online_1;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.Location = new System.Drawing.Point(3, 6);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(152, 133);
            this.pictureBox1.TabIndex = 47;
            this.pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.panel2.Controls.Add(this.label9);
            this.panel2.Location = new System.Drawing.Point(159, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(643, 50);
            this.panel2.TabIndex = 1;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Courier New", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(165, 12);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(334, 27);
            this.label9.TabIndex = 26;
            this.label9.Text = "Sistem Toko / E-Commers";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Javanese Text", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(175, 207);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(117, 36);
            this.label6.TabIndex = 37;
            this.label6.Text = "Pembayaran:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Javanese Text", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(175, 181);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(86, 36);
            this.label5.TabIndex = 36;
            this.label5.Text = "Pesanan:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Javanese Text", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(175, 155);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(102, 36);
            this.label8.TabIndex = 35;
            this.label8.Text = "Pelanggan:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Javanese Text", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(175, 129);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(68, 36);
            this.label4.TabIndex = 34;
            this.label4.Text = "Harga:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Javanese Text", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(175, 103);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 36);
            this.label3.TabIndex = 33;
            this.label3.Text = "Stok:";
            // 
            // namaproduk
            // 
            this.namaproduk.AutoSize = true;
            this.namaproduk.Font = new System.Drawing.Font("Javanese Text", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.namaproduk.Location = new System.Drawing.Point(175, 79);
            this.namaproduk.Name = "namaproduk";
            this.namaproduk.Size = new System.Drawing.Size(78, 36);
            this.namaproduk.TabIndex = 32;
            this.namaproduk.Text = "Produk:";
            // 
            // pelanggan
            // 
            this.pelanggan.Location = new System.Drawing.Point(329, 161);
            this.pelanggan.Name = "pelanggan";
            this.pelanggan.Size = new System.Drawing.Size(146, 20);
            this.pelanggan.TabIndex = 31;
            this.pelanggan.KeyDown += new System.Windows.Forms.KeyEventHandler(this.pelanggan_KeyDown);
            // 
            // harga
            // 
            this.harga.Location = new System.Drawing.Point(329, 135);
            this.harga.Name = "harga";
            this.harga.Size = new System.Drawing.Size(146, 20);
            this.harga.TabIndex = 30;
            this.harga.KeyDown += new System.Windows.Forms.KeyEventHandler(this.harga_KeyDown);
            // 
            // stok
            // 
            this.stok.Location = new System.Drawing.Point(329, 109);
            this.stok.Name = "stok";
            this.stok.Size = new System.Drawing.Size(232, 20);
            this.stok.TabIndex = 29;
            this.stok.KeyDown += new System.Windows.Forms.KeyEventHandler(this.stok_KeyDown);
            // 
            // pesanan
            // 
            this.pesanan.Location = new System.Drawing.Point(329, 187);
            this.pesanan.Name = "pesanan";
            this.pesanan.Size = new System.Drawing.Size(318, 20);
            this.pesanan.TabIndex = 28;
            this.pesanan.KeyDown += new System.Windows.Forms.KeyEventHandler(this.pesanan_KeyDown);
            // 
            // pembayaran
            // 
            this.pembayaran.Location = new System.Drawing.Point(329, 213);
            this.pembayaran.Name = "pembayaran";
            this.pembayaran.Size = new System.Drawing.Size(232, 20);
            this.pembayaran.TabIndex = 27;
            this.pembayaran.KeyDown += new System.Windows.Forms.KeyEventHandler(this.pembayaran_KeyDown);
            // 
            // produk
            // 
            this.produk.Location = new System.Drawing.Point(329, 85);
            this.produk.Name = "produk";
            this.produk.Size = new System.Drawing.Size(318, 20);
            this.produk.TabIndex = 25;
            this.produk.KeyDown += new System.Windows.Forms.KeyEventHandler(this.produk_KeyDown);
            // 
            // Cetak
            // 
            this.Cetak.BackColor = System.Drawing.Color.Black;
            this.Cetak.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Cetak.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Cetak.ForeColor = System.Drawing.Color.Lavender;
            this.Cetak.Location = new System.Drawing.Point(609, 249);
            this.Cetak.Name = "Cetak";
            this.Cetak.Size = new System.Drawing.Size(119, 31);
            this.Cetak.TabIndex = 45;
            this.Cetak.Text = "Cetak";
            this.Cetak.UseVisualStyleBackColor = false;
            // 
            // Hapus
            // 
            this.Hapus.BackColor = System.Drawing.Color.DarkRed;
            this.Hapus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Hapus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Hapus.ForeColor = System.Drawing.Color.White;
            this.Hapus.Location = new System.Drawing.Point(523, 249);
            this.Hapus.Name = "Hapus";
            this.Hapus.Size = new System.Drawing.Size(80, 31);
            this.Hapus.TabIndex = 44;
            this.Hapus.Text = "Hapus";
            this.Hapus.UseVisualStyleBackColor = false;
            this.Hapus.Click += new System.EventHandler(this.Hapus_Click);
            // 
            // Tambah
            // 
            this.Tambah.BackColor = System.Drawing.Color.Black;
            this.Tambah.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Tambah.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Tambah.ForeColor = System.Drawing.Color.White;
            this.Tambah.Location = new System.Drawing.Point(351, 249);
            this.Tambah.Name = "Tambah";
            this.Tambah.Size = new System.Drawing.Size(80, 31);
            this.Tambah.TabIndex = 43;
            this.Tambah.Text = "Tambah";
            this.Tambah.UseVisualStyleBackColor = false;
            this.Tambah.Click += new System.EventHandler(this.Tambah_Click);
            // 
            // Ganti
            // 
            this.Ganti.BackColor = System.Drawing.Color.Black;
            this.Ganti.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Ganti.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Ganti.ForeColor = System.Drawing.Color.White;
            this.Ganti.Location = new System.Drawing.Point(437, 249);
            this.Ganti.Name = "Ganti";
            this.Ganti.Size = new System.Drawing.Size(80, 31);
            this.Ganti.TabIndex = 42;
            this.Ganti.Text = "Ganti";
            this.Ganti.UseVisualStyleBackColor = false;
            this.Ganti.Click += new System.EventHandler(this.Ganti_Click);
            // 
            // Cari
            // 
            this.Cari.BackColor = System.Drawing.Color.White;
            this.Cari.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Cari.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Cari.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.Cari.Location = new System.Drawing.Point(653, 283);
            this.Cari.Name = "Cari";
            this.Cari.Size = new System.Drawing.Size(75, 23);
            this.Cari.TabIndex = 41;
            this.Cari.Text = "Cari";
            this.Cari.UseVisualStyleBackColor = false;
            this.Cari.Click += new System.EventHandler(this.Cari_Click);
            // 
            // carilaporan
            // 
            this.carilaporan.Location = new System.Drawing.Point(351, 286);
            this.carilaporan.Name = "carilaporan";
            this.carilaporan.Size = new System.Drawing.Size(296, 20);
            this.carilaporan.TabIndex = 40;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Javanese Text", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(186, 271);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(168, 54);
            this.label1.TabIndex = 39;
            this.label1.Text = "Cari Laporan";
            // 
            // DGlaporan
            // 
            this.DGlaporan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGlaporan.Location = new System.Drawing.Point(181, 312);
            this.DGlaporan.Name = "DGlaporan";
            this.DGlaporan.Size = new System.Drawing.Size(607, 116);
            this.DGlaporan.TabIndex = 46;
            this.DGlaporan.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGlaporan_CellContentClick);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(3, 365);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(146, 51);
            this.label2.TabIndex = 47;
            this.label2.Text = "Mengisi data dengan\r\nbenar, tidak boleh\r\nkosong ";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Silver;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.DGlaporan);
            this.Controls.Add(this.Cetak);
            this.Controls.Add(this.Hapus);
            this.Controls.Add(this.Tambah);
            this.Controls.Add(this.Ganti);
            this.Controls.Add(this.Cari);
            this.Controls.Add(this.carilaporan);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.namaproduk);
            this.Controls.Add(this.pelanggan);
            this.Controls.Add(this.harga);
            this.Controls.Add(this.stok);
            this.Controls.Add(this.pesanan);
            this.Controls.Add(this.pembayaran);
            this.Controls.Add(this.produk);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistem Toko";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGlaporan)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label namaproduk;
        private System.Windows.Forms.TextBox pelanggan;
        private System.Windows.Forms.TextBox harga;
        private System.Windows.Forms.TextBox stok;
        private System.Windows.Forms.TextBox pesanan;
        private System.Windows.Forms.TextBox pembayaran;
        private System.Windows.Forms.TextBox produk;
        private System.Windows.Forms.Button Cetak;
        private System.Windows.Forms.Button Hapus;
        private System.Windows.Forms.Button Tambah;
        private System.Windows.Forms.Button Ganti;
        private System.Windows.Forms.Button Cari;
        private System.Windows.Forms.TextBox carilaporan;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView DGlaporan;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label2;
    }
}


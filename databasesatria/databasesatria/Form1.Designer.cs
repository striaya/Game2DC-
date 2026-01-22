namespace databasesatria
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
            this.label1 = new System.Windows.Forms.Label();
            this.carilaporan = new System.Windows.Forms.TextBox();
            this.Cari = new System.Windows.Forms.Button();
            this.DGlaporan = new System.Windows.Forms.DataGridView();
            this.Ganti = new System.Windows.Forms.Button();
            this.Tambah = new System.Windows.Forms.Button();
            this.Hapus = new System.Windows.Forms.Button();
            this.Cetak = new System.Windows.Forms.Button();
            this.namalengkap = new System.Windows.Forms.TextBox();
            this.email = new System.Windows.Forms.TextBox();
            this.notelepon = new System.Windows.Forms.TextBox();
            this.alamat = new System.Windows.Forms.TextBox();
            this.nik = new System.Windows.Forms.TextBox();
            this.tanggallahir = new System.Windows.Forms.TextBox();
            this.jeniskelamin = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.DGlaporan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Javanese Text", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(90, 281);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(168, 54);
            this.label1.TabIndex = 0;
            this.label1.Text = "Cari Laporan";
            // 
            // carilaporan
            // 
            this.carilaporan.Location = new System.Drawing.Point(255, 296);
            this.carilaporan.Name = "carilaporan";
            this.carilaporan.Size = new System.Drawing.Size(296, 20);
            this.carilaporan.TabIndex = 1;
            this.carilaporan.TextChanged += new System.EventHandler(this.carilaporan_TextChanged);
            // 
            // Cari
            // 
            this.Cari.BackColor = System.Drawing.Color.White;
            this.Cari.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Cari.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Cari.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.Cari.Location = new System.Drawing.Point(557, 293);
            this.Cari.Name = "Cari";
            this.Cari.Size = new System.Drawing.Size(75, 23);
            this.Cari.TabIndex = 2;
            this.Cari.Text = "Cari";
            this.Cari.UseVisualStyleBackColor = false;
            // 
            // DGlaporan
            // 
            this.DGlaporan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGlaporan.Location = new System.Drawing.Point(23, 322);
            this.DGlaporan.Name = "DGlaporan";
            this.DGlaporan.Size = new System.Drawing.Size(752, 116);
            this.DGlaporan.TabIndex = 3;
            this.DGlaporan.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGlaporan_CellContentClick);
            // 
            // Ganti
            // 
            this.Ganti.BackColor = System.Drawing.Color.Black;
            this.Ganti.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Ganti.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Ganti.ForeColor = System.Drawing.Color.White;
            this.Ganti.Location = new System.Drawing.Point(341, 259);
            this.Ganti.Name = "Ganti";
            this.Ganti.Size = new System.Drawing.Size(80, 31);
            this.Ganti.TabIndex = 4;
            this.Ganti.Text = "Ganti";
            this.Ganti.UseVisualStyleBackColor = false;
            this.Ganti.Click += new System.EventHandler(this.Ganti_Click);
            // 
            // Tambah
            // 
            this.Tambah.BackColor = System.Drawing.Color.Black;
            this.Tambah.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Tambah.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Tambah.ForeColor = System.Drawing.Color.White;
            this.Tambah.Location = new System.Drawing.Point(255, 259);
            this.Tambah.Name = "Tambah";
            this.Tambah.Size = new System.Drawing.Size(80, 31);
            this.Tambah.TabIndex = 5;
            this.Tambah.Text = "Tambah";
            this.Tambah.UseVisualStyleBackColor = false;
            this.Tambah.Click += new System.EventHandler(this.Tambah_Click);
            // 
            // Hapus
            // 
            this.Hapus.BackColor = System.Drawing.Color.DarkRed;
            this.Hapus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Hapus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Hapus.ForeColor = System.Drawing.Color.White;
            this.Hapus.Location = new System.Drawing.Point(427, 259);
            this.Hapus.Name = "Hapus";
            this.Hapus.Size = new System.Drawing.Size(80, 31);
            this.Hapus.TabIndex = 6;
            this.Hapus.Text = "Hapus";
            this.Hapus.UseVisualStyleBackColor = false;
            this.Hapus.Click += new System.EventHandler(this.Hapus_Click);
            // 
            // Cetak
            // 
            this.Cetak.BackColor = System.Drawing.Color.Black;
            this.Cetak.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Cetak.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Cetak.ForeColor = System.Drawing.Color.Lavender;
            this.Cetak.Location = new System.Drawing.Point(513, 259);
            this.Cetak.Name = "Cetak";
            this.Cetak.Size = new System.Drawing.Size(119, 31);
            this.Cetak.TabIndex = 7;
            this.Cetak.Text = "Cetak";
            this.Cetak.UseVisualStyleBackColor = false;
            // 
            // namalengkap
            // 
            this.namalengkap.Location = new System.Drawing.Point(189, 67);
            this.namalengkap.Name = "namalengkap";
            this.namalengkap.Size = new System.Drawing.Size(318, 20);
            this.namalengkap.TabIndex = 8;
            this.namalengkap.TextChanged += new System.EventHandler(this.namalengkap_TextChanged);
            this.namalengkap.KeyDown += new System.Windows.Forms.KeyEventHandler(this.namalengkap_KeyDown);
            // 
            // email
            // 
            this.email.Location = new System.Drawing.Point(189, 221);
            this.email.Name = "email";
            this.email.Size = new System.Drawing.Size(318, 20);
            this.email.TabIndex = 9;
            this.email.KeyDown += new System.Windows.Forms.KeyEventHandler(this.email_KeyDown);
            // 
            // notelepon
            // 
            this.notelepon.Location = new System.Drawing.Point(189, 195);
            this.notelepon.Name = "notelepon";
            this.notelepon.Size = new System.Drawing.Size(232, 20);
            this.notelepon.TabIndex = 10;
            this.notelepon.TextChanged += new System.EventHandler(this.textBox4_TextChanged);
            this.notelepon.KeyDown += new System.Windows.Forms.KeyEventHandler(this.notelepon_KeyDown);
            // 
            // alamat
            // 
            this.alamat.Location = new System.Drawing.Point(189, 169);
            this.alamat.Name = "alamat";
            this.alamat.Size = new System.Drawing.Size(318, 20);
            this.alamat.TabIndex = 11;
            this.alamat.KeyDown += new System.Windows.Forms.KeyEventHandler(this.alamat_KeyDown);
            // 
            // nik
            // 
            this.nik.Location = new System.Drawing.Point(189, 91);
            this.nik.Name = "nik";
            this.nik.Size = new System.Drawing.Size(232, 20);
            this.nik.TabIndex = 12;
            this.nik.KeyDown += new System.Windows.Forms.KeyEventHandler(this.nik_KeyDown);
            // 
            // tanggallahir
            // 
            this.tanggallahir.Location = new System.Drawing.Point(189, 117);
            this.tanggallahir.Name = "tanggallahir";
            this.tanggallahir.Size = new System.Drawing.Size(146, 20);
            this.tanggallahir.TabIndex = 13;
            this.tanggallahir.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tanggallahir_KeyDown);
            // 
            // jeniskelamin
            // 
            this.jeniskelamin.Location = new System.Drawing.Point(189, 143);
            this.jeniskelamin.Name = "jeniskelamin";
            this.jeniskelamin.Size = new System.Drawing.Size(146, 20);
            this.jeniskelamin.TabIndex = 14;
            this.jeniskelamin.KeyDown += new System.Windows.Forms.KeyEventHandler(this.jeniskelamin_KeyDown);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Javanese Text", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(35, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(139, 36);
            this.label2.TabIndex = 15;
            this.label2.Text = "Nama Lengkap:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Javanese Text", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(35, 85);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(54, 36);
            this.label3.TabIndex = 16;
            this.label3.Text = "NIK:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Javanese Text", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(35, 111);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(132, 36);
            this.label4.TabIndex = 17;
            this.label4.Text = "Tanggal Lahir:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Javanese Text", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(35, 137);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(134, 36);
            this.label8.TabIndex = 21;
            this.label8.Text = "Jenis Kelamin:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Javanese Text", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(35, 163);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(78, 36);
            this.label5.TabIndex = 22;
            this.label5.Text = "Alamat:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Javanese Text", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(35, 189);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(121, 36);
            this.label6.TabIndex = 23;
            this.label6.Text = "No Telepone:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Javanese Text", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(35, 215);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(62, 36);
            this.label7.TabIndex = 24;
            this.label7.Text = "Email";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Courier New", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(36, 22);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(250, 27);
            this.label9.TabIndex = 25;
            this.label9.Text = "LAPORAN PEKERJAAN";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImage = global::databasesatria.Properties.Resources.png_transparent_person_in_necktie_and_jacket_art_computer_icons_avatar_business_agent_icon_service_people_logo_thumbnail_removebg_preview;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.Location = new System.Drawing.Point(533, 53);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(255, 198);
            this.pictureBox1.TabIndex = 26;
            this.pictureBox1.TabStop = false;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Transparent;
            this.button1.BackgroundImage = global::databasesatria.Properties.Resources._588a6507d06f6719692a2d15;
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Lavender;
            this.button1.Location = new System.Drawing.Point(630, -1);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(158, 31);
            this.button1.TabIndex = 48;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.jeniskelamin);
            this.Controls.Add(this.tanggallahir);
            this.Controls.Add(this.nik);
            this.Controls.Add(this.alamat);
            this.Controls.Add(this.notelepon);
            this.Controls.Add(this.email);
            this.Controls.Add(this.namalengkap);
            this.Controls.Add(this.Cetak);
            this.Controls.Add(this.Hapus);
            this.Controls.Add(this.Tambah);
            this.Controls.Add(this.Ganti);
            this.Controls.Add(this.DGlaporan);
            this.Controls.Add(this.Cari);
            this.Controls.Add(this.carilaporan);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Laporan Pekerjaan";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DGlaporan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox carilaporan;
        private System.Windows.Forms.Button Cari;
        private System.Windows.Forms.DataGridView DGlaporan;
        private System.Windows.Forms.Button Ganti;
        private System.Windows.Forms.Button Tambah;
        private System.Windows.Forms.Button Hapus;
        private System.Windows.Forms.Button Cetak;
        private System.Windows.Forms.TextBox namalengkap;
        private System.Windows.Forms.TextBox email;
        private System.Windows.Forms.TextBox notelepon;
        private System.Windows.Forms.TextBox alamat;
        private System.Windows.Forms.TextBox nik;
        private System.Windows.Forms.TextBox tanggallahir;
        private System.Windows.Forms.TextBox jeniskelamin;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button button1;
    }
}


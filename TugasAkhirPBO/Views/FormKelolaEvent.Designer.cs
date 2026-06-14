namespace TugasAkhirPBO.Views
{
    partial class FormKelolaEvent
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
            txtNama = new TextBox();
            cmbKategori = new ComboBox();
            dtpTanggal = new DateTimePicker();
            numHarga = new NumericUpDown();
            numKuota = new NumericUpDown();
            pbPoster = new PictureBox();
            btnPilihGambar = new Button();
            btnSimpan = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtLokasi = new TextBox();
            txtDeskripsi = new TextBox();
            label6 = new Label();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)numHarga).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numKuota).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbPoster).BeginInit();
            SuspendLayout();
            // 
            // txtNama
            // 
            txtNama.Location = new Point(51, 88);
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(199, 23);
            txtNama.TabIndex = 0;
            // 
            // cmbKategori
            // 
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Location = new Point(50, 144);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(200, 23);
            cmbKategori.TabIndex = 1;
            // 
            // dtpTanggal
            // 
            dtpTanggal.Location = new Point(50, 211);
            dtpTanggal.Name = "dtpTanggal";
            dtpTanggal.Size = new Size(200, 23);
            dtpTanggal.TabIndex = 2;
            // 
            // numHarga
            // 
            numHarga.Location = new Point(401, 88);
            numHarga.Name = "numHarga";
            numHarga.Size = new Size(228, 23);
            numHarga.TabIndex = 3;
            // 
            // numKuota
            // 
            numKuota.Location = new Point(401, 145);
            numKuota.Name = "numKuota";
            numKuota.Size = new Size(228, 23);
            numKuota.TabIndex = 4;
            // 
            // pbPoster
            // 
            pbPoster.Location = new Point(401, 184);
            pbPoster.Name = "pbPoster";
            pbPoster.Size = new Size(100, 50);
            pbPoster.TabIndex = 5;
            pbPoster.TabStop = false;
            // 
            // btnPilihGambar
            // 
            btnPilihGambar.Location = new Point(401, 247);
            btnPilihGambar.Name = "btnPilihGambar";
            btnPilihGambar.Size = new Size(139, 23);
            btnPilihGambar.TabIndex = 6;
            btnPilihGambar.Text = "Pilih Gambar";
            btnPilihGambar.UseVisualStyleBackColor = true;
            btnPilihGambar.Click += btnPilihGambar_Click;
            // 
            // btnSimpan
            // 
            btnSimpan.Location = new Point(265, 395);
            btnSimpan.Name = "btnSimpan";
            btnSimpan.Size = new Size(174, 23);
            btnSimpan.TabIndex = 7;
            btnSimpan.Text = "Simpan Event";
            btnSimpan.UseVisualStyleBackColor = true;
            btnSimpan.Click += btnSimpan_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(51, 70);
            label1.Name = "label1";
            label1.Size = new Size(71, 15);
            label1.TabIndex = 8;
            label1.Text = "Nama Event";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(50, 126);
            label2.Name = "label2";
            label2.Size = new Size(68, 15);
            label2.TabIndex = 9;
            label2.Text = "Tema Event";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(50, 193);
            label3.Name = "label3";
            label3.Size = new Size(74, 15);
            label3.TabIndex = 10;
            label3.Text = "Jadwal event";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(401, 70);
            label4.Name = "label4";
            label4.Size = new Size(68, 15);
            label4.TabIndex = 11;
            label4.Text = "Harga Tiket";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(401, 126);
            label5.Name = "label5";
            label5.Size = new Size(38, 15);
            label5.TabIndex = 12;
            label5.Text = "Kuota";
            // 
            // txtLokasi
            // 
            txtLokasi.Location = new Point(50, 265);
            txtLokasi.Name = "txtLokasi";
            txtLokasi.Size = new Size(200, 23);
            txtLokasi.TabIndex = 13;
            // 
            // txtDeskripsi
            // 
            txtDeskripsi.Location = new Point(50, 318);
            txtDeskripsi.Multiline = true;
            txtDeskripsi.Name = "txtDeskripsi";
            txtDeskripsi.Size = new Size(200, 23);
            txtDeskripsi.TabIndex = 14;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(50, 247);
            label6.Name = "label6";
            label6.Size = new Size(37, 15);
            label6.TabIndex = 15;
            label6.Text = "lokasi";
            label6.Click += label6_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(51, 300);
            label7.Name = "label7";
            label7.Size = new Size(54, 15);
            label7.TabIndex = 16;
            label7.Text = "Deskripsi";
            // 
            // FormKelolaEvent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(txtDeskripsi);
            Controls.Add(txtLokasi);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnSimpan);
            Controls.Add(btnPilihGambar);
            Controls.Add(pbPoster);
            Controls.Add(numKuota);
            Controls.Add(numHarga);
            Controls.Add(dtpTanggal);
            Controls.Add(cmbKategori);
            Controls.Add(txtNama);
            Name = "FormKelolaEvent";
            Text = "FormKelolaEvent";
            ((System.ComponentModel.ISupportInitialize)numHarga).EndInit();
            ((System.ComponentModel.ISupportInitialize)numKuota).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbPoster).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNama;
        private ComboBox cmbKategori;
        private DateTimePicker dtpTanggal;
        private NumericUpDown numHarga;
        private NumericUpDown numKuota;
        private PictureBox pbPoster;
        private Button btnPilihGambar;
        private Button btnSimpan;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtLokasi;
        private TextBox txtDeskripsi;
        private Label label6;
        private Label label7;
    }
}
namespace TugasAkhirPBO.Views
{
    partial class FormPayment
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
            lblPaymentTitle = new Label();
            lblTotalHarga = new Label();
            lblBankInfo = new Label();
            picBukti = new PictureBox();
            btnPilihBukti = new Button();
            btnKonfirmasi = new Button();
            btnBatal = new Button();
            ofdPayment = new OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)picBukti).BeginInit();
            SuspendLayout();
            // 
            // lblPaymentTitle
            // 
            lblPaymentTitle.AutoSize = true;
            lblPaymentTitle.Location = new Point(337, 9);
            lblPaymentTitle.Name = "lblPaymentTitle";
            lblPaymentTitle.Size = new Size(173, 15);
            lblPaymentTitle.TabIndex = 0;
            lblPaymentTitle.Text = "Selesaikan Pembayaran Anda!!!!";
            // 
            // lblTotalHarga
            // 
            lblTotalHarga.AutoSize = true;
            lblTotalHarga.Location = new Point(298, 72);
            lblTotalHarga.Name = "lblTotalHarga";
            lblTotalHarga.Size = new Size(62, 15);
            lblTotalHarga.TabIndex = 1;
            lblTotalHarga.Text = "Total: Rp 0";
            // 
            // lblBankInfo
            // 
            lblBankInfo.AutoSize = true;
            lblBankInfo.Location = new Point(298, 107);
            lblBankInfo.Name = "lblBankInfo";
            lblBankInfo.Size = new Size(226, 15);
            lblBankInfo.TabIndex = 2;
            lblBankInfo.Text = "Transfer ke BCA: 123456789 a/n EventHub";
            // 
            // picBukti
            // 
            picBukti.BorderStyle = BorderStyle.FixedSingle;
            picBukti.Location = new Point(298, 139);
            picBukti.Name = "picBukti";
            picBukti.Size = new Size(240, 85);
            picBukti.SizeMode = PictureBoxSizeMode.Zoom;
            picBukti.TabIndex = 3;
            picBukti.TabStop = false;
            // 
            // btnPilihBukti
            // 
            btnPilihBukti.Location = new Point(337, 255);
            btnPilihBukti.Name = "btnPilihBukti";
            btnPilihBukti.Size = new Size(160, 23);
            btnPilihBukti.TabIndex = 4;
            btnPilihBukti.Text = "Pilih Bukti Transfer";
            btnPilihBukti.UseVisualStyleBackColor = true;
            btnPilihBukti.Click += btnPilihBukti_Click;
            // 
            // btnKonfirmasi
            // 
            btnKonfirmasi.Location = new Point(337, 300);
            btnKonfirmasi.Name = "btnKonfirmasi";
            btnKonfirmasi.Size = new Size(160, 23);
            btnKonfirmasi.TabIndex = 5;
            btnKonfirmasi.Text = "Konfirmasi Pembayaran";
            btnKonfirmasi.UseVisualStyleBackColor = true;
            btnKonfirmasi.Click += btnKonfirmasi_Click;
            // 
            // btnBatal
            // 
            btnBatal.Location = new Point(337, 342);
            btnBatal.Name = "btnBatal";
            btnBatal.Size = new Size(160, 23);
            btnBatal.TabIndex = 6;
            btnBatal.Text = "Batal";
            btnBatal.UseVisualStyleBackColor = true;
            btnBatal.Click += btnBatal_Click;
            // 
            // ofdPayment
            // 
            ofdPayment.FileName = "openFileDialog1";
            // 
            // FormPayment
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBatal);
            Controls.Add(btnKonfirmasi);
            Controls.Add(btnPilihBukti);
            Controls.Add(picBukti);
            Controls.Add(lblBankInfo);
            Controls.Add(lblTotalHarga);
            Controls.Add(lblPaymentTitle);
            Name = "FormPayment";
            Text = "FormPayment";
            ((System.ComponentModel.ISupportInitialize)picBukti).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPaymentTitle;
        private Label lblTotalHarga;
        private Label lblBankInfo;
        private PictureBox picBukti;
        private Button btnPilihBukti;
        private Button btnKonfirmasi;
        private Button btnBatal;
        private OpenFileDialog ofdPayment;
    }
}
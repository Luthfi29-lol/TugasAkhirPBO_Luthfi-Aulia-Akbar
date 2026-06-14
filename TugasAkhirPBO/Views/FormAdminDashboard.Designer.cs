namespace TugasAkhirPBO.Views
{
    partial class FormAdminDashboard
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
            lblTotalEvent = new Label();
            lblTotalUser = new Label();
            lblTiketTerjual = new Label();
            dgvAdminPayments = new DataGridView();
            btnSetuju = new Button();
            btnTolak = new Button();
            btnTambahEvent = new Button();
            btnBack = new Button();
            dgvAdminEvents = new DataGridView();
            label1 = new Label();
            btnHapusEvent = new Button();
            btnEditEvent = new Button();
            btnLihatGrafik = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvAdminPayments).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAdminEvents).BeginInit();
            SuspendLayout();
            // 
            // lblTotalEvent
            // 
            lblTotalEvent.AutoSize = true;
            lblTotalEvent.Location = new Point(43, 9);
            lblTotalEvent.Name = "lblTotalEvent";
            lblTotalEvent.Size = new Size(77, 15);
            lblTotalEvent.TabIndex = 0;
            lblTotalEvent.Text = "Total Event: 0";
            // 
            // lblTotalUser
            // 
            lblTotalUser.AutoSize = true;
            lblTotalUser.Location = new Point(160, 9);
            lblTotalUser.Name = "lblTotalUser";
            lblTotalUser.Size = new Size(71, 15);
            lblTotalUser.TabIndex = 1;
            lblTotalUser.Text = "Total User: 0";
            // 
            // lblTiketTerjual
            // 
            lblTiketTerjual.AutoSize = true;
            lblTiketTerjual.Location = new Point(277, 9);
            lblTiketTerjual.Name = "lblTiketTerjual";
            lblTiketTerjual.Size = new Size(83, 15);
            lblTiketTerjual.TabIndex = 2;
            lblTiketTerjual.Text = "Tiket Terjual: 0";
            // 
            // dgvAdminPayments
            // 
            dgvAdminPayments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAdminPayments.Location = new Point(80, 60);
            dgvAdminPayments.Name = "dgvAdminPayments";
            dgvAdminPayments.RowTemplate.Height = 25;
            dgvAdminPayments.Size = new Size(685, 125);
            dgvAdminPayments.TabIndex = 3;
            // 
            // btnSetuju
            // 
            btnSetuju.Location = new Point(609, 31);
            btnSetuju.Name = "btnSetuju";
            btnSetuju.Size = new Size(75, 23);
            btnSetuju.TabIndex = 4;
            btnSetuju.Text = "Terima Pembayaran";
            btnSetuju.TextAlign = ContentAlignment.TopCenter;
            btnSetuju.UseVisualStyleBackColor = true;
            btnSetuju.Click += btnSetuju_Click_1;
            // 
            // btnTolak
            // 
            btnTolak.Location = new Point(690, 31);
            btnTolak.Name = "btnTolak";
            btnTolak.Size = new Size(75, 23);
            btnTolak.TabIndex = 5;
            btnTolak.Text = "Tolak Pembayaran";
            btnTolak.UseVisualStyleBackColor = true;
            btnTolak.Click += btnTolak_Click_1;
            // 
            // btnTambahEvent
            // 
            btnTambahEvent.Location = new Point(629, 191);
            btnTambahEvent.Name = "btnTambahEvent";
            btnTambahEvent.Size = new Size(124, 23);
            btnTambahEvent.TabIndex = 6;
            btnTambahEvent.Text = "Tambah Event Baru";
            btnTambahEvent.TextAlign = ContentAlignment.TopCenter;
            btnTambahEvent.UseVisualStyleBackColor = true;
            btnTambahEvent.Click += btnTambahEvent_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(609, 424);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(144, 23);
            btnBack.TabIndex = 7;
            btnBack.Text = "Kembali ke Dashboard Utama";
            btnBack.TextAlign = ContentAlignment.TopCenter;
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // dgvAdminEvents
            // 
            dgvAdminEvents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAdminEvents.Location = new Point(68, 268);
            dgvAdminEvents.Name = "dgvAdminEvents";
            dgvAdminEvents.RowTemplate.Height = 25;
            dgvAdminEvents.Size = new Size(685, 150);
            dgvAdminEvents.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(68, 250);
            label1.Name = "label1";
            label1.Size = new Size(106, 15);
            label1.TabIndex = 9;
            label1.Text = "Kelola Daftar Event";
            // 
            // btnHapusEvent
            // 
            btnHapusEvent.Location = new Point(690, 239);
            btnHapusEvent.Name = "btnHapusEvent";
            btnHapusEvent.Size = new Size(75, 23);
            btnHapusEvent.TabIndex = 10;
            btnHapusEvent.Text = "Hapus Event";
            btnHapusEvent.UseVisualStyleBackColor = true;
            btnHapusEvent.Click += btnHapusEvent_Click;
            // 
            // btnEditEvent
            // 
            btnEditEvent.Location = new Point(609, 239);
            btnEditEvent.Name = "btnEditEvent";
            btnEditEvent.Size = new Size(75, 23);
            btnEditEvent.TabIndex = 11;
            btnEditEvent.Text = "Edit Event";
            btnEditEvent.UseVisualStyleBackColor = true;
            btnEditEvent.Click += btnEditEvent_Click;
            // 
            // btnLihatGrafik
            // 
            btnLihatGrafik.Location = new Point(376, 5);
            btnLihatGrafik.Name = "btnLihatGrafik";
            btnLihatGrafik.Size = new Size(156, 23);
            btnLihatGrafik.TabIndex = 12;
            btnLihatGrafik.Text = "Lihat Grafik Penjualan";
            btnLihatGrafik.UseVisualStyleBackColor = true;
            btnLihatGrafik.Click += btnLihatGrafik_Click;
            // 
            // FormAdminDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLihatGrafik);
            Controls.Add(btnEditEvent);
            Controls.Add(btnHapusEvent);
            Controls.Add(label1);
            Controls.Add(dgvAdminEvents);
            Controls.Add(btnBack);
            Controls.Add(btnTambahEvent);
            Controls.Add(btnTolak);
            Controls.Add(btnSetuju);
            Controls.Add(dgvAdminPayments);
            Controls.Add(lblTiketTerjual);
            Controls.Add(lblTotalUser);
            Controls.Add(lblTotalEvent);
            Name = "FormAdminDashboard";
            Text = "FormAdminDashboard";
            Load += FormAdminDashboard_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAdminPayments).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAdminEvents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTotalEvent;
        private Label lblTotalUser;
        private Label lblTiketTerjual;
        private DataGridView dgvAdminPayments;
        private Button btnSetuju;
        private Button btnTolak;
        private Button btnTambahEvent;
        private Button btnBack;
        private DataGridView dgvAdminEvents;
        private Label label1;
        private Button btnHapusEvent;
        private Button btnEditEvent;
        private Button btnLihatGrafik;
    }
}
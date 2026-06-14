namespace TugasAkhirPBO.Views
{
    partial class nudQuantity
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
            picPosterDetail = new PictureBox();
            lblEventName = new Label();
            lblCategoryLocation = new Label();
            lblDate = new Label();
            lblQuota = new Label();
            txtDescription = new TextBox();
            lblPrice = new Label();
            btnBookTicket = new Button();
            btnBack = new Button();
            lblQuantityTitle = new Label();
            jumlahtiket = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)picPosterDetail).BeginInit();
            ((System.ComponentModel.ISupportInitialize)jumlahtiket).BeginInit();
            SuspendLayout();
            // 
            // picPosterDetail
            // 
            picPosterDetail.Location = new Point(12, 3);
            picPosterDetail.Name = "picPosterDetail";
            picPosterDetail.Size = new Size(215, 435);
            picPosterDetail.SizeMode = PictureBoxSizeMode.Zoom;
            picPosterDetail.TabIndex = 0;
            picPosterDetail.TabStop = false;
            // 
            // lblEventName
            // 
            lblEventName.AutoSize = true;
            lblEventName.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblEventName.Location = new Point(417, 51);
            lblEventName.Name = "lblEventName";
            lblEventName.Size = new Size(171, 37);
            lblEventName.TabIndex = 1;
            lblEventName.Text = "Nama Event";
            // 
            // lblCategoryLocation
            // 
            lblCategoryLocation.AutoSize = true;
            lblCategoryLocation.Location = new Point(430, 121);
            lblCategoryLocation.Name = "lblCategoryLocation";
            lblCategoryLocation.Size = new Size(95, 15);
            lblCategoryLocation.TabIndex = 2;
            lblCategoryLocation.Text = "Kategori - Lokasi";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(430, 155);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(81, 15);
            lblDate.TabIndex = 3;
            lblDate.Text = "Tanggal Event";
            // 
            // lblQuota
            // 
            lblQuota.AutoSize = true;
            lblQuota.Location = new Point(430, 192);
            lblQuota.Name = "lblQuota";
            lblQuota.Size = new Size(73, 15);
            lblQuota.TabIndex = 4;
            lblQuota.Text = "Sisa Kuota: 0";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(248, 219);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ReadOnly = true;
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(527, 114);
            txtDescription.TabIndex = 5;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            lblPrice.Location = new Point(430, 354);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(62, 32);
            lblPrice.TabIndex = 6;
            lblPrice.Text = "Rp 0";
            // 
            // btnBookTicket
            // 
            btnBookTicket.Location = new Point(417, 403);
            btnBookTicket.Name = "btnBookTicket";
            btnBookTicket.Size = new Size(99, 35);
            btnBookTicket.TabIndex = 7;
            btnBookTicket.Text = "Pesan Tiket";
            btnBookTicket.UseVisualStyleBackColor = true;
            btnBookTicket.Click += btnBookTicket_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(634, 409);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(75, 23);
            btnBack.TabIndex = 8;
            btnBack.Text = "Kembali";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // lblQuantityTitle
            // 
            lblQuantityTitle.AutoSize = true;
            lblQuantityTitle.Location = new Point(609, 145);
            lblQuantityTitle.Name = "lblQuantityTitle";
            lblQuantityTitle.Size = new Size(77, 15);
            lblQuantityTitle.TabIndex = 9;
            lblQuantityTitle.Text = "Jumlah Tiket:";
            // 
            // jumlahtiket
            // 
            jumlahtiket.Location = new Point(609, 163);
            jumlahtiket.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            jumlahtiket.Name = "jumlahtiket";
            jumlahtiket.Size = new Size(120, 23);
            jumlahtiket.TabIndex = 10;
            jumlahtiket.Value = new decimal(new int[] { 1, 0, 0, 0 });
            jumlahtiket.ValueChanged += jumlahtiket_ValueChanged;
            // 
            // nudQuantity
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(jumlahtiket);
            Controls.Add(lblQuantityTitle);
            Controls.Add(btnBack);
            Controls.Add(btnBookTicket);
            Controls.Add(lblPrice);
            Controls.Add(txtDescription);
            Controls.Add(lblQuota);
            Controls.Add(lblDate);
            Controls.Add(lblCategoryLocation);
            Controls.Add(lblEventName);
            Controls.Add(picPosterDetail);
            Name = "nudQuantity";
            Text = "FormDetailEvent";
            ((System.ComponentModel.ISupportInitialize)picPosterDetail).EndInit();
            ((System.ComponentModel.ISupportInitialize)jumlahtiket).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picPosterDetail;
        private Label lblEventName;
        private Label lblCategoryLocation;
        private Label lblDate;
        private Label lblQuota;
        private TextBox txtDescription;
        private Label lblPrice;
        private Button btnBookTicket;
        private Button btnBack;
        private Label lblQuantityTitle;
        private NumericUpDown jumlahtiket;
    }
}
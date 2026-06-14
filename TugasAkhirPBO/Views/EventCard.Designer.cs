namespace TugasAkhirPBO.Views
{
    partial class EventCard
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            picPoster = new PictureBox();
            lblEventName = new Label();
            lblDate = new Label();
            lblPrice = new Label();
            btnDetail = new Button();
            ((System.ComponentModel.ISupportInitialize)picPoster).BeginInit();
            SuspendLayout();
            // 
            // picPoster
            // 
            picPoster.Location = new Point(3, 3);
            picPoster.Name = "picPoster";
            picPoster.Size = new Size(100, 50);
            picPoster.SizeMode = PictureBoxSizeMode.StretchImage;
            picPoster.TabIndex = 0;
            picPoster.TabStop = false;
            // 
            // lblEventName
            // 
            lblEventName.AutoSize = true;
            lblEventName.Location = new Point(3, 67);
            lblEventName.Name = "lblEventName";
            lblEventName.Size = new Size(71, 15);
            lblEventName.TabIndex = 1;
            lblEventName.Text = "Nama Event";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(3, 91);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(81, 15);
            lblDate.TabIndex = 2;
            lblDate.Text = "Tanggal Event";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(3, 122);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(30, 15);
            lblPrice.TabIndex = 3;
            lblPrice.Text = "Rp 0";
            // 
            // btnDetail
            // 
            btnDetail.Location = new Point(212, 160);
            btnDetail.Name = "btnDetail";
            btnDetail.Size = new Size(75, 23);
            btnDetail.TabIndex = 4;
            btnDetail.Text = "Lihat Detail";
            btnDetail.UseVisualStyleBackColor = true;
            btnDetail.Click += btnDetail_Click;
            // 
            // EventCard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(btnDetail);
            Controls.Add(lblPrice);
            Controls.Add(lblDate);
            Controls.Add(lblEventName);
            Controls.Add(picPoster);
            Margin = new Padding(10);
            Name = "EventCard";
            Size = new Size(288, 184);
            ((System.ComponentModel.ISupportInitialize)picPoster).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picPoster;
        private Label lblEventName;
        private Label lblDate;
        private Label lblPrice;
        private Button btnDetail;
    }
}

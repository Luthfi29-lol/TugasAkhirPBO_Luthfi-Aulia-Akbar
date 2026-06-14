namespace TugasAkhirPBO.Views
{
    partial class FormTiketku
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
            dgvTiket = new DataGridView();
            btnBack = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvTiket).BeginInit();
            SuspendLayout();
            // 
            // dgvTiket
            // 
            dgvTiket.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTiket.Location = new Point(12, 42);
            dgvTiket.Name = "dgvTiket";
            dgvTiket.RowTemplate.Height = 25;
            dgvTiket.Size = new Size(776, 309);
            dgvTiket.TabIndex = 0;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(377, 376);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(75, 23);
            btnBack.TabIndex = 1;
            btnBack.Text = "Kembali";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(359, 24);
            label1.Name = "label1";
            label1.Size = new Size(104, 15);
            label1.TabIndex = 2;
            label1.Text = "Riwayat Tiket Saya";
            // 
            // FormTiketku
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(btnBack);
            Controls.Add(dgvTiket);
            Name = "FormTiketku";
            Text = "FormTiketku";
            Load += FormTiketku_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTiket).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvTiket;
        private Button btnBack;
        private Label label1;
    }
}
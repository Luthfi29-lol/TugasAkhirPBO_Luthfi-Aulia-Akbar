namespace TugasAkhirPBO.Views
{
    partial class FormDashboard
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
            lblWelcome = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnLogout = new Button();
            flpEvents = new FlowLayoutPanel();
            btnTiketku = new Button();
            btnAdminDashboard = new Button();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new Point(12, 9);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(124, 15);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Halo, Selamat Datang!";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(297, 81);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(100, 23);
            txtSearch.TabIndex = 1;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(310, 52);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 23);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Cari Event";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(670, 9);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(75, 23);
            btnLogout.TabIndex = 3;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // flpEvents
            // 
            flpEvents.AutoScroll = true;
            flpEvents.Location = new Point(12, 132);
            flpEvents.Name = "flpEvents";
            flpEvents.Size = new Size(771, 426);
            flpEvents.TabIndex = 4;
            // 
            // btnTiketku
            // 
            btnTiketku.Location = new Point(589, 9);
            btnTiketku.Name = "btnTiketku";
            btnTiketku.Size = new Size(75, 23);
            btnTiketku.TabIndex = 5;
            btnTiketku.Text = "Tiket Saya";
            btnTiketku.UseVisualStyleBackColor = true;
            btnTiketku.Click += btnTiketku_Click;
            // 
            // btnAdminDashboard
            // 
            btnAdminDashboard.Location = new Point(508, 9);
            btnAdminDashboard.Name = "btnAdminDashboard";
            btnAdminDashboard.Size = new Size(75, 23);
            btnAdminDashboard.TabIndex = 6;
            btnAdminDashboard.Text = "Dashboard Admin";
            btnAdminDashboard.UseVisualStyleBackColor = true;
            btnAdminDashboard.Click += btnAdminDashboard_Click;
            // 
            // FormDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 561);
            Controls.Add(btnAdminDashboard);
            Controls.Add(btnTiketku);
            Controls.Add(flpEvents);
            Controls.Add(btnLogout);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblWelcome);
            Name = "FormDashboard";
            Text = "FormDashboard";
            Load += FormDashboard_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWelcome;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnLogout;
        private FlowLayoutPanel flpEvents;
        private Button btnTiketku;
        private Button btnAdminDashboard;
    }
}
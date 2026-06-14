using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TugasAkhirPBO.Models;
using TugasAkhirPBO.Services;

namespace TugasAkhirPBO.Views
{
    public partial class FormDashboard : Form
    {
        private ApiService apiService;

        public FormDashboard()
        {
            InitializeComponent();
            apiService = new ApiService();
        }

        
        private async void FormDashboard_Load(object sender, EventArgs e)
        {
            
            lblWelcome.Text = "Memuat daftar event...";

           
            flpEvents.Controls.Clear();

            // Panggil API
            List<Event> daftarEvent = await apiService.GetEventsAsync();

            // Tampilkan tombol hanya jika yang login adalah admin
            if (TugasAkhirPBO.Services.ApiService.Role == "admin")
            {
                btnAdminDashboard.Visible = true;
            }
            else
            {
                btnAdminDashboard.Visible = false;
            }
            
            if (daftarEvent != null && daftarEvent.Count > 0)
            {
                
                foreach (Event ev in daftarEvent)
                {
                    
                    EventCard kartu = new EventCard();

                    
                    kartu.SetupCard(ev);

                    
                    flpEvents.Controls.Add(kartu);
                }

                
                lblWelcome.Text = "Halo, Selamat Datang!";
            }
            else
            {
                lblWelcome.Text = "Belum ada event yang tersedia saat ini.";
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // Hapus token
            ApiService.Token = null;

            // Buka form login kembali
            FormLogin login = new FormLogin();
            login.Show();

            // Tutup dashboard
            this.Close();
        }

        private void btnTiketku_Click(object sender, EventArgs e)
        {
            FormTiketku tiketku = new FormTiketku();
            tiketku.Show();
            this.Hide();
        }

        private void btnAdminDashboard_Click(object sender, EventArgs e)
        {
            FormAdminDashboard adminDashboard = new FormAdminDashboard();
            adminDashboard.Show();
            this.Hide();
        }
    }
}

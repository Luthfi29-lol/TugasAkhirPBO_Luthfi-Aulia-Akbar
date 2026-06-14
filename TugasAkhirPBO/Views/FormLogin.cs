using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TugasAkhirPBO.Services;

namespace TugasAkhirPBO.Views
{
    public partial class FormLogin : Form
    {
        
        private ApiService apiService;

        public FormLogin()
        {
            InitializeComponent();
            
            apiService = new ApiService();
        }

        
        private async void btnLogin_Click(object sender, EventArgs e)
        {
            
            string email = txtEmail.Text;
            string password = txtPassword.Text;

           
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Email dan Password tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Hentikan proses jika kosong
            }

            // Ubah tampilan tombol agar user tahu sistem sedang memproses data
            btnLogin.Enabled = false;
            btnLogin.Text = "Loading...";

            
            bool isSuccess = await apiService.LoginAsync(email, password);

            
            btnLogin.Enabled = true;
            btnLogin.Text = "Login";

            // Cek apakah login berhasil
            if (isSuccess)
            {
                MessageBox.Show("Login Berhasil!", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Buka Form Dashboard
                FormDashboard dashboard = new FormDashboard();
                dashboard.Show();

                
                this.Hide();
            }
            else
            {
                // Pesan error jika gagal 
                MessageBox.Show("Login Gagal! Periksa kembali email dan password kamu, atau pastikan server lokal Laravel sudah berjalan.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // "Belum punya akun? Daftar"
        private void linkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormRegister formRegister = new FormRegister();
            formRegister.Show();
            this.Hide(); // Sembunyikan Form Login
        }
    }
}

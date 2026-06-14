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
    public partial class FormRegister : Form
    {
        private ApiService apiService;

        public FormRegister()
        {
            InitializeComponent();
            apiService = new ApiService();
        }

        // --- Logika Tombol Daftar ---
        private async void btnRegister_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            string email = txtEmail.Text;
            string password = txtPassword.Text;

            // Validasi jika ada kolom yang kosong
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Semua kolom harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Ubah teks tombol menjadi loading
            btnRegister.Text = "Memproses...";
            btnRegister.Enabled = false;

            // Panggil API Register
            bool isSuccess = await apiService.RegisterAsync(name, email, password);

            if (isSuccess)
            {
                MessageBox.Show("Registrasi berhasil! Silakan login menggunakan akun baru Anda.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Kembali ke Form Login
                FormLogin login = new FormLogin();
                login.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Registrasi gagal. Email mungkin sudah terdaftar atau terjadi kesalahan server.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRegister.Text = "Daftar";
                btnRegister.Enabled = true;
            }
        }

        // --- Logika Label Kembali ke Login ---
        private void lblKeLogin_Click(object sender, EventArgs e)
        {
            FormLogin login = new FormLogin();
            login.Show();
            this.Hide();
        }

        private void lblKeLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Buka form login
            FormLogin login = new FormLogin();
            login.Show();

            // Sembunyikan form register
            this.Hide();
        }
    }
}

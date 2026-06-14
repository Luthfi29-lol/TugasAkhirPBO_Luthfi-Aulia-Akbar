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
    public partial class FormKelolaEvent : Form
    {
        private string imagePath = "";
        private int eventIdUntukEdit = 0; // Jika 0 berarti Tambah, jika bukan berarti edit
        private ApiService apiService;

        public FormKelolaEvent()
        {
            InitializeComponent();
            apiService = new ApiService();
            numHarga.Maximum = 100000000; // Set maksimal 100 Juta Rupiah
            numKuota.Maximum = 100000;    // Set maksimal 100 Ribu Kuota
        }

        public void MasukModeEdit(int id, string nama, string kategori, string tanggal, int harga, int kuota)
        {
            this.Text = "Edit Event"; 
            btnSimpan.Text = "Update Event"; 

            eventIdUntukEdit = id;
            txtNama.Text = nama;
            cmbKategori.Text = kategori;

            if (DateTime.TryParse(tanggal, out DateTime tgl))
            {
                dtpTanggal.Value = tgl;
            }

            numHarga.Value = harga;
            numKuota.Value = kuota;

           
        }

        // --- AKSI PILIH GAMBAR ---
        private void btnPilihGambar_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                imagePath = openFileDialog.FileName;
                pbPoster.Image = Image.FromFile(imagePath);
                pbPoster.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        // --- AKSI SIMPAN EVENT ---
        private async void btnSimpan_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(txtNama.Text) ||
                string.IsNullOrWhiteSpace(cmbKategori.Text) ||
                string.IsNullOrWhiteSpace(txtLokasi.Text) ||
                string.IsNullOrWhiteSpace(txtDeskripsi.Text))
            {
                MessageBox.Show("Semua kolom (termasuk Lokasi dan Deskripsi) wajib diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnSimpan.Text = "Menyimpan...";
            btnSimpan.Enabled = false;

            string tanggal = dtpTanggal.Value.ToString("yyyy-MM-dd");
            int harga = (int)numHarga.Value;
            int kuota = (int)numKuota.Value;
            string deskripsi = txtDeskripsi.Text;
            string lokasi = txtLokasi.Text;

           
            bool sukses = false;

            if (eventIdUntukEdit == 0)
            {
                sukses = await apiService.CreateEventAsync(
                    txtNama.Text,
                    cmbKategori.Text,
                    tanggal,
                    harga,
                    kuota,
                    imagePath,
                    deskripsi,
                    lokasi);
            }
            else
            {
                sukses = await apiService.UpdateEventAsync(
                    eventIdUntukEdit,
                    txtNama.Text,
                    cmbKategori.Text,
                    tanggal,
                    harga,
                    kuota,
                    imagePath,
                    deskripsi,
                    lokasi);
            }

            if (sukses)
            {
                MessageBox.Show("Data berhasil disimpan!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Gagal menyimpan data!");
                btnSimpan.Text = "Simpan";
                btnSimpan.Enabled = true;
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}

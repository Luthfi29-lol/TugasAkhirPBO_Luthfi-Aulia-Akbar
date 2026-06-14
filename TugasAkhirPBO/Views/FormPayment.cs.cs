using System;
using System.Drawing;
using System.Windows.Forms;
using TugasAkhirPBO.Models;

namespace TugasAkhirPBO.Views
{
    public partial class FormPayment : Form
    {
        
        private Event eventDibayar;
        private int jumlahTiket;
        private decimal totalHarga;

        
        private string pathBuktiTransfer = "";

        public FormPayment()
        {
            InitializeComponent();
        }

        // Fungsi akan dipanggil oleh FormDetailEvent sebelum form ini dimunculkan
        public void SetDataPembayaran(Event dataEvent, int qty, decimal total)
        {
            this.eventDibayar = dataEvent;
            this.jumlahTiket = qty;
            this.totalHarga = total;

            
            this.lblTotalHarga.Text = "Total: Rp " + totalHarga.ToString("N0");
        }

        // --- LOGIKA TOMBOL PILIH BUKTI ---
        private void btnPilihBukti_Click(object sender, EventArgs e)
        {
            
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Pilih Gambar Bukti Transfer";
            openFileDialog.Filter = "Gambar (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"; // Batasi hanya file gambar

           
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                
                this.pathBuktiTransfer = openFileDialog.FileName;

                
                this.picBukti.Image = Image.FromFile(this.pathBuktiTransfer);
            }
        }

        // --- LOGIKA TOMBOL BATAL ---
        private void btnBatal_Click(object sender, EventArgs e)
        {
            
            FormDashboard dashboard = new FormDashboard();
            dashboard.Show();
            this.Close();
        }

        // --- LOGIKA TOMBOL KONFIRMASI  ---
        private async void btnKonfirmasi_Click(object sender, EventArgs e)
        {
            
            try
            {
                if (string.IsNullOrEmpty(this.pathBuktiTransfer))
                {
                    MessageBox.Show("Silakan pilih bukti transfer terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                
                if (eventDibayar == null)
                {
                    MessageBox.Show("Data event kosong! Pastikan Anda masuk berurutan dari halaman Detail Event.", "Error Sistem", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                btnKonfirmasi.Text = "Memproses...";
                btnKonfirmasi.Enabled = false;

                TugasAkhirPBO.Services.ApiService apiService = new TugasAkhirPBO.Services.ApiService();

                // TAHAP 1: Buat Booking
                int bookingId = await apiService.CreateBookingAsync(eventDibayar.id, jumlahTiket);

                if (bookingId != -1)
                {
                    // TAHAP 2: Upload Gambar
                    bool isSuccess = await apiService.UploadPaymentAsync(bookingId, this.pathBuktiTransfer);

                    if (isSuccess)
                    {
                        MessageBox.Show("Pembayaran berhasil dikirim! Silakan tunggu konfirmasi.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        FormDashboard dashboard = new FormDashboard();
                        dashboard.Show();
                        this.Hide(); 
                        return;
                    }
                    else
                    {
                        MessageBox.Show("Booking berhasil, tapi gagal mengunggah gambar bukti transfer.", "Error Upload", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Gagal menyambung ke tahap pembuatan Booking. Pastikan API Laravel /api/bookings berjalan normal!", "Error Booking", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                
                MessageBox.Show("TERJADI ERROR FATAL: \n\n" + ex.Message, "Error Terdeteksi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                
                btnKonfirmasi.Text = "Konfirmasi";
                btnKonfirmasi.Enabled = true;
            }
        }
    }
}
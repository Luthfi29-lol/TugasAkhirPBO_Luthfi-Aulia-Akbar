using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;
using TugasAkhirPBO.Services;


namespace TugasAkhirPBO.Views
{
    public partial class FormAdminDashboard : Form
    {
        private ApiService apiService;

        public FormAdminDashboard()
        {
            InitializeComponent();
            apiService = new ApiService();
        }

        //  muat data saat halaman admin dibuka
        private async void FormAdminDashboard_Load(object sender, EventArgs e)
        {
            await MuatDataPembayaran();
            await MuatDataEvent();
        }

        private async System.Threading.Tasks.Task MuatDataPembayaran()
        {
            string responseData = await apiService.GetPendingPaymentsAsync();

            if (!string.IsNullOrEmpty(responseData))
            {
                JObject json = JObject.Parse(responseData);
                JArray dataArray = (JArray)json["data"];

                DataTable dt = new DataTable();
                dt.Columns.Add("ID Pembayaran");
                dt.Columns.Add("Nama Pembeli");
                dt.Columns.Add("Nama Event");
                dt.Columns.Add("Jumlah Tiket");
                dt.Columns.Add("Status");

                int countTerjual = 0;
                int countUserUnik = 0; 

                foreach (var item in dataArray)
                {
                    string idPay = item["id"].ToString();
                    string status = item["status"].ToString().ToUpper();

                    
                    string userName = item["booking"]?["user"]?["name"]?.ToString() ?? "Anonim";
                    string eventName = item["booking"]?["event"]?["name"]?.ToString() ?? "Event Terhapus";
                    string qty = item["booking"]?["ticket_quantity"]?.ToString() ?? "0";

                    dt.Rows.Add(idPay, userName, eventName, qty, status);

                    
                    if (status == "PAID")
                    {
                        countTerjual += Convert.ToInt32(qty);
                    }
                }

                dgvAdminPayments.DataSource = dt;
                dgvAdminPayments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvAdminPayments.AllowUserToAddRows = false;

                // Tampilkan ke komponen Label Statistik
                lblTiketTerjual.Text = "Tiket Terjual: " + countTerjual.ToString();
                lblTotalUser.Text = "Total Transaksi: " + dataArray.Count.ToString();

                // Panggil jumlah event 
                var listEvent = await apiService.GetEventsAsync();
                lblTotalEvent.Text = "Total Event: " + listEvent.Count.ToString();
            }
        }

        private async System.Threading.Tasks.Task MuatDataEvent()
        {
            try
            {
                
                var listEvent = await apiService.GetEventsAsync();

                DataTable dtEvent = new DataTable();
                dtEvent.Columns.Add("ID Event");
                dtEvent.Columns.Add("Nama Event");
                dtEvent.Columns.Add("Kategori");
                dtEvent.Columns.Add("Tanggal");
                dtEvent.Columns.Add("Harga");
                dtEvent.Columns.Add("Kuota");

                foreach (var ev in listEvent)
                {
                    
                    string harga = "Rp " + ev.ticket_price.ToString("N0");
                    dtEvent.Rows.Add(ev.id, ev.name, ev.category, ev.event_date, harga, ev.quota);
                }

                dgvAdminEvents.DataSource = dtEvent;
                dgvAdminEvents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvAdminEvents.AllowUserToAddRows = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat daftar event: " + ex.Message);
            }
        }

        // --- AKSI TERIMA PEMBAYARAN ---
        private async void btnSetuju_Click(object sender, EventArgs e)
        {
            if (dgvAdminPayments.CurrentRow == null) return;

            
            int paymentId = Convert.ToInt32(dgvAdminPayments.CurrentRow.Cells["ID Pembayaran"].Value);

            bool sukses = await apiService.UpdatePaymentStatusAsync(paymentId, "paid");
            if (sukses)
            {
                MessageBox.Show("Pembayaran berhasil dikonfirmasi (PAID)!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await MuatDataPembayaran(); // Refresh isi tabel otomatis
            }
        }

        // --- AKSI TOLAK PEMBAYARAN ---
        private async void btnTolak_Click(object sender, EventArgs e)
        {
            if (dgvAdminPayments.CurrentRow == null) return;

            int paymentId = Convert.ToInt32(dgvAdminPayments.CurrentRow.Cells["ID Pembayaran"].Value);

            bool sukses = await apiService.UpdatePaymentStatusAsync(paymentId, "rejected");
            if (sukses)
            {
                MessageBox.Show("Pembayaran telah ditolak (REJECTED).", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await MuatDataPembayaran(); // Refresh isi tabel otomatis
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            FormDashboard dashboard = new FormDashboard();
            dashboard.Show();
            this.Close();
        }

        private async void btnTambahEvent_Click(object sender, EventArgs e)
        {
            FormKelolaEvent formTambah = new FormKelolaEvent();

            
            var hasil = formTambah.ShowDialog();

            
            if (hasil == DialogResult.OK)
            {
                
                await MuatDataEvent();
            }
        }

        private void btnSetuju_Click_1(object sender, EventArgs e)
        {

        }

        private void btnTolak_Click_1(object sender, EventArgs e)
        {

        }

        private void btnTambahEvent_Click_1(object sender, EventArgs e)
        {

        }

        private void btnLihatGrafik_Click(object sender, EventArgs e)
        {
            
            FormGrafikPenjualan formGrafik = new FormGrafikPenjualan();

            
            formGrafik.ShowDialog();
        }

        private async void btnHapusEvent_Click(object sender, EventArgs e)
        {
            // 1. Cek apakah admin sudah memilih baris di tabel event
            if (dgvAdminEvents.CurrentRow == null)
            {
                MessageBox.Show("Silakan pilih event yang ingin dihapus dari tabel!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Ambil ID dan Nama Event dari baris yang diklik
            int eventId = Convert.ToInt32(dgvAdminEvents.CurrentRow.Cells["ID Event"].Value);
            string eventName = dgvAdminEvents.CurrentRow.Cells["Nama Event"].Value.ToString();

            // 3. Munculkan pop-up konfirmasi (jaga-jaga agar admin tidak salah pencet)
            DialogResult dialogResult = MessageBox.Show($"Apakah Anda yakin ingin menghapus event '{eventName}' secara permanen?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (dialogResult == DialogResult.Yes)
            {
                // 4. Eksekusi penghapusan ke API Laravel
                bool success = await apiService.DeleteEventAsync(eventId);
                if (success)
                {
                    MessageBox.Show("Event berhasil dihapus!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Segarkan tabel event secara otomatis
                    await MuatDataEvent();
                }
                else
                {
                    MessageBox.Show("Gagal menghapus event. Pastikan API Laravel Anda merespons dengan benar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnEditEvent_Click(object sender, EventArgs e)
        {
            // 1. Pastikan admin sudah mengklik salah satu event di tabel
            if (dgvAdminEvents.CurrentRow == null)
            {
                MessageBox.Show("Silakan pilih event yang ingin diedit dari tabel terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Ambil data dari baris tabel yang sedang diklik
            int id = Convert.ToInt32(dgvAdminEvents.CurrentRow.Cells["ID Event"].Value);
            string nama = dgvAdminEvents.CurrentRow.Cells["Nama Event"].Value?.ToString() ?? "";
            string kategori = dgvAdminEvents.CurrentRow.Cells["Kategori"].Value?.ToString() ?? "";
            string tanggal = dgvAdminEvents.CurrentRow.Cells["Tanggal"].Value?.ToString() ?? "";

            // Membersihkan teks harga 
            string hargaTeks = dgvAdminEvents.CurrentRow.Cells["Harga"].Value?.ToString().Replace("Rp ", "").Replace(".", "") ?? "0";
            int harga = int.TryParse(hargaTeks, out int h) ? h : 0;

            int kuota = Convert.ToInt32(dgvAdminEvents.CurrentRow.Cells["Kuota"].Value ?? 0);

            // 3. Buka form kelola, masukkan datanya, lalu tampilkan
            FormKelolaEvent formEdit = new FormKelolaEvent();
            formEdit.MasukModeEdit(id, nama, kategori, tanggal, harga, kuota);

            // 4. Jika proses edit sukses dan form ditutup
            if (formEdit.ShowDialog() == DialogResult.OK)
            {
                _ = MuatDataEvent(); 
            }
        }
    }
}

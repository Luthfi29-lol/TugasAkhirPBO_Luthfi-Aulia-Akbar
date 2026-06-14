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

namespace TugasAkhirPBO.Views
{
    public partial class nudQuantity : Form
    {
        
        public Event DetailEventSaatIni;

        public nudQuantity()
        {
            InitializeComponent();
        }

       
        public void TampilkanData(Event dataEvent)
        {
            DetailEventSaatIni = dataEvent;

            
            lblEventName.Text = dataEvent.name;
            lblCategoryLocation.Text = dataEvent.category + " - " + dataEvent.location;
            lblDate.Text = "Tanggal: " + dataEvent.event_date;
            lblQuota.Text = "Sisa Kuota: " + dataEvent.quota.ToString();
            txtDescription.Text = dataEvent.description;
            lblPrice.Text = "Rp " + dataEvent.ticket_price.ToString("N0");

            if (dataEvent.quota > 0)
            {
                jumlahtiket.Maximum = dataEvent.quota;
                jumlahtiket.Enabled = true;
                btnBookTicket.Enabled = true;
            }
            else
            {
                // Jika kuota habis, kunci inputan dan tombol pesan
                jumlahtiket.Maximum = 0;
                jumlahtiket.Value = 0;
                jumlahtiket.Enabled = false;
                btnBookTicket.Enabled = false;
                btnBookTicket.Text = "Kuota Habis";
            }
            if (!string.IsNullOrEmpty(dataEvent.poster_url))
            {
                try
                {
                    
                    picPosterDetail.LoadAsync(dataEvent.poster_url);
                }
                catch
                {
                    
                }
            }
        }

        // Tambahkan fungsi  tombol kembali 
        private void btnBack_Click(object sender, EventArgs e)
        {
            FormDashboard dashboard = new FormDashboard();
            dashboard.Show();
            this.Close();
        }

        private void btnBookTicket_Click(object sender, EventArgs e)
        {
            // Ambil jumlah tiket yang diinput user
            int jumlahTiket = (int)jumlahtiket.Value;

            // Hitung total harga (Harga tiket x Jumlah)
            decimal totalHarga = DetailEventSaatIni.ticket_price * jumlahTiket;

            // Buka FormPayment dan kirim datanya
            FormPayment formBayar = new FormPayment();

            
             formBayar.SetDataPembayaran(DetailEventSaatIni, jumlahTiket, totalHarga);

            formBayar.Show();
            this.Hide(); // 
        }

        private void jumlahtiket_ValueChanged(object sender, EventArgs e)
        {
            
            if (DetailEventSaatIni != null)
            {
                
                int jumlahTiket = (int)jumlahtiket.Value;

                decimal totalHarga = DetailEventSaatIni.ticket_price * jumlahTiket;
                lblPrice.Text = "Rp " + totalHarga.ToString("N0");
            }
        }
    }
}

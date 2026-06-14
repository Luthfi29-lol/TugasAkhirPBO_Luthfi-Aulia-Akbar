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
    public partial class EventCard : UserControl
    {
        public int EventId { get; set; }
        private Event _dataEventUtuh;

        public EventCard()
        {
            InitializeComponent();
        }

        public void SetupCard(Event dataEvent)
        {
            this.EventId = dataEvent.id;
            this._dataEventUtuh = dataEvent;

            lblEventName.Text = dataEvent.name;
            lblDate.Text = dataEvent.event_date;
            lblPrice.Text = "Rp " + dataEvent.ticket_price.ToString("N0");
            if (!string.IsNullOrEmpty(dataEvent.poster_path))
            {
                try
                {
                    // picPoster.LoadAsync(dataEvent.poster_path); // Hapus tanda komentar (//) jika ingin mencoba load gambar
                }
                catch
                {
                    // Abaikan jika gambar gagal di-load
                }
            }
        }

        private void btnDetail_Click(object sender, EventArgs e)
        {
            // 1. Panggil Form Detail Event
            nudQuantity formDetail = new nudQuantity();

            // 2. Lempar data utuh dari kartu ini ke fungsi TampilkanData di Form Detail
            formDetail.TampilkanData(this._dataEventUtuh);

            // 3. Tampilkan Form Detail di layar
            formDetail.Show();

            // 4. Sembunyikan Form Dashboard saat ini
            // (Karena EventCard ada di dalam Dashboard, kita pakai FindForm untuk mencari Form induknya)
            this.FindForm().Hide();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Newtonsoft.Json.Linq;
using TugasAkhirPBO.Services;

namespace TugasAkhirPBO.Views
{
    public partial class FormGrafikPenjualan : Form
    {
        private ApiService apiService;
        private Chart chart1; // Deklarasi objek pembuat grafik

        public FormGrafikPenjualan()
        {
            InitializeComponent();
            apiService = new ApiService();

            //  KOMPONEN GRAFIK YG DINAMIS
            chart1 = new Chart();
            chart1.Dock = DockStyle.Fill; 

            ChartArea chartArea = new ChartArea();
            chart1.ChartAreas.Add(chartArea);
            this.Controls.Add(chart1); 
            this.Load += new EventHandler(FormGrafikPenjualan_Load);
        }

        // Fungsi utama yang otomatis berjalan saat halaman dimuat
        private async void FormGrafikPenjualan_Load(object sender, EventArgs e)
        {
            await GambarGrafik();
        }

        private async System.Threading.Tasks.Task GambarGrafik()
        {
            try
            {
                // Bersihkan data grafik bawaan 
                chart1.Series.Clear();

                // Konfigurasi model garis grafik (Spline = garis lengkung estetis)
                Series seriesPenjualan = new Series("Tiket Terjual");
                seriesPenjualan.ChartType = SeriesChartType.Spline;
                seriesPenjualan.BorderWidth = 4;
                seriesPenjualan.Color = Color.MediumSlateBlue; // Menggunakan warna ungu tema game
                chart1.Series.Add(seriesPenjualan);

                // Membuat array 13 slot untuk menampung total tiket (Bulan 1 = Januari s/d Bulan 12 = Desember)
                int[] totalPerBulan = new int[13];

                
                string responseData = await apiService.GetPendingPaymentsAsync();

                if (!string.IsNullOrEmpty(responseData))
                {
                    JObject json = JObject.Parse(responseData);
                    JArray dataArray = (JArray)json["data"];

                    foreach (var item in dataArray)
                    {
                        // Filter: Hanya menghitung transaksi tiket yang sudah sukses dikonfirmasi (PAID)
                        if (item["status"]?.ToString().ToUpper() == "PAID")
                        {
                            // Membaca waktu pembuatan transaksi otomatis dari database (created_at)
                            string tanggalStr = item["created_at"]?.ToString();

                            if (DateTime.TryParse(tanggalStr, out DateTime tanggalTransaksi))
                            {
                                // Mengambil kuantitas jumlah tiket yang dibeli
                                int qty = Convert.ToInt32(item["booking"]?["ticket_quantity"] ?? 0);

                                // Kelompokkan dan akumulasikan ke dalam slot bulan yang sesuai
                                totalPerBulan[tanggalTransaksi.Month] += qty;
                            }
                        }
                    }

                    // Memetakan hasil hitungan array bulanan ke dalam sumbu X dan Y grafik visual
                    string[] namaBulan = { "", "Jan", "Feb", "Mar", "Apr", "Mei", "Jun", "Jul", "Ags", "Sep", "Okt", "Nov", "Des" };

                    for (int i = 1; i <= 12; i++)
                    {
                        seriesPenjualan.Points.AddXY(namaBulan[i], totalPerBulan[i]);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memproses data grafik: \n" + ex.Message, "Error Visualisasi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormGrafikPenjualan_Load_1(object sender, EventArgs e)
        {

        }
    }
}

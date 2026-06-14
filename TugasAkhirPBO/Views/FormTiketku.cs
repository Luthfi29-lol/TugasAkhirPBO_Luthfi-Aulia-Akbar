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
    public partial class FormTiketku : Form
    {
        private ApiService apiService;

        public FormTiketku()
        {
            InitializeComponent();
            apiService = new ApiService();
        }

        
        private async void FormTiketku_Load(object sender, EventArgs e)
        {
            await TampilkanDataTiket();
        }

        private async System.Threading.Tasks.Task TampilkanDataTiket()
        {
            string responseData = await apiService.GetMyTicketsAsync();

            if (!string.IsNullOrEmpty(responseData))
            {
                
                JObject json = JObject.Parse(responseData);
                JArray dataArray = (JArray)json["data"];

                
                DataTable dt = new DataTable();
                dt.Columns.Add("Nama Event");
                dt.Columns.Add("Jumlah Tiket");
                dt.Columns.Add("Total Harga");
                dt.Columns.Add("Status");

                
                foreach (var item in dataArray)
                {
                    string eventName = item["event"]["name"].ToString();
                    string qty = item["ticket_quantity"].ToString();
                    string price = "Rp " + Convert.ToDecimal(item["total_price"]).ToString("N0");

                    
                    string status = item["status"].ToString().ToUpper();

                    dt.Rows.Add(eventName, qty, price, status);
                }

                
                dgvTiket.DataSource = dt;
                dgvTiket.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvTiket.AllowUserToAddRows = false; 
            }
            else
            {
                MessageBox.Show("Gagal mengambil data tiket atau Anda belum memiliki tiket.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        
        private void btnBack_Click(object sender, EventArgs e)
        {
            FormDashboard dashboard = new FormDashboard();
            dashboard.Show();
            this.Close();
        }
    }
}

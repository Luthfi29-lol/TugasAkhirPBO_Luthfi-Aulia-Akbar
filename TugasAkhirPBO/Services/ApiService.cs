using System;
using System.Windows.Forms;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using TugasAkhirPBO.Models;
using System.Collections.Generic;
using System.IO;
using System.Net.Http.Headers;

namespace TugasAkhirPBO.Services
{
    public class ApiService
    {
        private readonly string baseUrl = "http://localhost:8000/api/";
        private static readonly HttpClient client = new HttpClient();



        // Properti statis untuk menyimpan token
        public static string Token { get; set; }
        public static string Role { get; set; }

        // Method khusus untuk proses Registrasi
        public async Task<bool> RegisterAsync(string name, string email, string password)
        {
            try
            {
                
                
                var registerData = new
                {
                    name = name,
                    email = email,
                    password = password,
                    role = "user"
                };

                var json = JsonConvert.SerializeObject(registerData);
                var data = new StringContent(json, Encoding.UTF8, "application/json");

                // Kirim request POST ke endpoint /register
                var response = await client.PostAsync(baseUrl + "register", data);

                
                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Register: " + ex.Message);
                return false;
            }
        }
        // Method Login
        public async Task<bool> LoginAsync(string email, string password)
        {
            try
            {
                var loginData = new { email = email, password = password };
                var json = JsonConvert.SerializeObject(loginData);
                var data = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(baseUrl + "login", data);

                if (response.IsSuccessStatusCode)
                {
                    var resultString = await response.Content.ReadAsStringAsync();
                    dynamic result = JsonConvert.DeserializeObject(resultString);

                    Token = result.access_token;

                    
                    if (result.data != null)
                    {
                        Role = result.data.role; 
                    }
                    else if (result.user != null)
                    {
                        Role = result.user.role;
                    }
                    else
                    {
                        Role = result.role;
                    }

                    return true;
                }
                else
                {
                    // Menangkap jika email/password benar-benar salah 
                    var errorMsg = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Ditolak oleh Server:\n" + errorMsg, "Debug API");
                    return false;
                }
            }
            catch (Exception ex)
            {
                
                MessageBox.Show("Gagal membaca struktur data Login:\n" + ex.Message, "Error C#");
                Console.WriteLine("Error Login: " + ex.Message);
                return false;
            }
        }
        //methodpembayaran
        public async Task<int> CreateBookingAsync(int eventId, int quantity)
        {
            try
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token);

                var bookingData = new { event_id = eventId, ticket_quantity = quantity };
                var json = JsonConvert.SerializeObject(bookingData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                
                var response = await client.PostAsync(baseUrl + "bookings", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseString = await response.Content.ReadAsStringAsync();

                    
                    dynamic result = JsonConvert.DeserializeObject(responseString);
                    return (int)result.data.id;
                }
                else
                {
                    var errorMsg = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Gagal membuat pesanan (Booking):\n" + errorMsg, "Debug API");
                    return -1;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Booking: " + ex.Message);
                return -1;
            }
        }

        // Fungsi untuk mengunggah gambar
        public async Task<bool> UploadPaymentAsync(int bookingId, string filePath)
        {
            try
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token);

                using (var content = new MultipartFormDataContent())
                {
                    // Kirim booking_id sesuai paksaan dari Laravel
                    content.Add(new StringContent(bookingId.ToString()), "booking_id");

                    byte[] fileBytes = File.ReadAllBytes(filePath);
                    var fileContent = new ByteArrayContent(fileBytes);
                    fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("image/jpeg");

                    // Nama file disesuaikan persis dengan Laravel: "payment_proof"
                    content.Add(fileContent, "payment_proof", Path.GetFileName(filePath));

                    var response = await client.PostAsync(baseUrl + "payments", content);

                    if (!response.IsSuccessStatusCode)
                    {
                        var errorMsg = await response.Content.ReadAsStringAsync();
                        MessageBox.Show("Gagal mengunggah bukti:\n" + errorMsg, "Debug API");
                        return false;
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Upload: " + ex.Message);
                return false;
            }
        }

        // Mengambil daftar tiket milik user yang sedang login
        public async Task<string> GetMyTicketsAsync()
        {
            try
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token);

                // Menembak endpoint GET /api/bookings
                var response = await client.GetAsync(baseUrl + "bookings");

                if (response.IsSuccessStatusCode)
                {
                    // Mengembalikan JSON mentah dari Laravel
                    return await response.Content.ReadAsStringAsync();
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Get Tickets: " + ex.Message);
                return null;
            }
        }

        // Method Ambil Data Event
        public async Task<List<Event>> GetEventsAsync()
        {
            try
            {
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", Token);
                var response = await client.GetAsync(baseUrl + "events");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();

                    
                    var responDariLaravel = JsonConvert.DeserializeObject<EventResponse>(json);

                    
                    return responDariLaravel.data;
                }

                return new List<Event>();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                return new List<Event>();
            }
        }
        public async Task<string> GetPendingPaymentsAsync()
        {
            try
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token);
                var response = await client.GetAsync(baseUrl + "payments");

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsStringAsync();
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Get Payments: " + ex.Message);
                return null;
            }
        }
        public async Task<bool> UpdatePaymentStatusAsync(int paymentId, string status)
        {
            try
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token);

                //  validasi Laravel (paid/rejected)
                var statusData = new { status = status };
                var json = JsonConvert.SerializeObject(statusData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

               
                var request = new HttpRequestMessage(new HttpMethod("PUT"), baseUrl + "payments/" + paymentId)
                {
                    Content = content
                };

                var response = await client.SendAsync(request);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Update Status: " + ex.Message);
                return false;
            }
        }
        // Admin: Tambah Event Baru
        public async Task<bool> CreateEventAsync(string name, string category, string date, int price, int quota, string imagePath, string description, string location)
        {
            try
            {
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", Token);

                using (var content = new MultipartFormDataContent())
                {
                    content.Add(new StringContent(name), "name");
                    content.Add(new StringContent(category), "category");
                    content.Add(new StringContent(date), "event_date"); 
                    content.Add(new StringContent(price.ToString()), "ticket_price");
                    content.Add(new StringContent(quota.ToString()), "quota");

                    
                    content.Add(new StringContent(description), "description");
                    content.Add(new StringContent(location), "location");

                    if (!string.IsNullOrEmpty(imagePath))
                    {
                        byte[] fileBytes = System.IO.File.ReadAllBytes(imagePath);
                        var fileContent = new ByteArrayContent(fileBytes);
                        fileContent.Headers.ContentType = System.Net.Http.Headers.MediaTypeHeaderValue.Parse("image/jpeg");

                        
                        content.Add(fileContent, "poster", System.IO.Path.GetFileName(imagePath));
                    }

                    var response = await client.PostAsync(baseUrl + "events", content);

                    if (!response.IsSuccessStatusCode)
                    {
                        var errorMsg = await response.Content.ReadAsStringAsync();
                        MessageBox.Show("Gagal menyimpan event:\n" + errorMsg, "Debug API");
                        return false;
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Create Event: " + ex.Message);
                return false;
            }
        }

        // Admin: Edit Event 
        public async Task<bool> UpdateEventAsync(int id, string name, string category, string date, int price, int quota, string imagePath, string description, string location)
        {
            try
            {
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", Token);

                using (var content = new MultipartFormDataContent())
                {
                    
                    content.Add(new StringContent("PUT"), "_method");

                    content.Add(new StringContent(name), "name");
                    content.Add(new StringContent(category), "category");
                    content.Add(new StringContent(date), "event_date");
                    content.Add(new StringContent(price.ToString()), "ticket_price");
                    content.Add(new StringContent(quota.ToString()), "quota");
                    content.Add(new StringContent(description), "description");
                    content.Add(new StringContent(location), "location");

                    
                    if (!string.IsNullOrEmpty(imagePath))
                    {
                        byte[] fileBytes = System.IO.File.ReadAllBytes(imagePath);
                        var fileContent = new ByteArrayContent(fileBytes);
                        fileContent.Headers.ContentType = System.Net.Http.Headers.MediaTypeHeaderValue.Parse("image/jpeg");
                        content.Add(fileContent, "poster", System.IO.Path.GetFileName(imagePath));
                    }

                    
                    var response = await client.PostAsync(baseUrl + $"events/{id}", content);

                    if (!response.IsSuccessStatusCode)
                    {
                        var errorMsg = await response.Content.ReadAsStringAsync();
                        MessageBox.Show("Gagal mengupdate event:\n" + errorMsg, "Debug API");
                        return false;
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Update Event: " + ex.Message);
                return false;
            }
        }
        public async Task<bool> DeleteEventAsync(int eventId)
        {
            try
            {
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", Token);

                
                var response = await client.DeleteAsync(baseUrl + "events/" + eventId);

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Delete Event: " + ex.Message);
                return false;
            }
        }
    }
}
using System;

namespace TugasAkhirPBO.Models // Sesuaikan dengan namespace projectmu
{
    public class User
    {
        public int id { get; set; }
        public string name { get; set; }
        public string email { get; set; }
        public string role { get; set; }
    }

    public class AuthResponse
    {
        public string access_token { get; set; } // Pastikan nama variabel sesuai dengan respon JSON API Laravel kamu
        public string token_type { get; set; }
        public User user { get; set; }
    }
}
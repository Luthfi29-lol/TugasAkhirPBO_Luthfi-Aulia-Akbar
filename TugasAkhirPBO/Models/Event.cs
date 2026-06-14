namespace TugasAkhirPBO.Models
{
    public class Event
    {
        public int id { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public string category { get; set; }
        public string location { get; set; }
        public string event_date { get; set; }
        public decimal ticket_price { get; set; }
        public int quota { get; set; }
        public string poster_path { get; set; }
        public string poster_url { get; set; }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TugasAkhirPBO.Models
{
    public class EventResponse
    {
        public string message { get; set; }
        public List<Event> data { get; set; } // Ini yang akan menangkap isi array event-nya
    }
}

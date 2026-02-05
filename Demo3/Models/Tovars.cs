using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Demo3.Models
{
    
    
    public class Tovars
    {
        public int id { get; set; }
        public string Articul { get; set; } = null!;
        public string? price { get; set; }
        public string? photo { get; set; }

        public string PhotoSafe => string.IsNullOrEmpty(photo)
            ? "Images/chief.jpg"
            : photo;
    }
}


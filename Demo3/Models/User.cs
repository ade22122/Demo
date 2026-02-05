using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo3.Models
{
    public class User
    {
        public int id { get; set; }
        public string FIO { get; set; } = null!;
        public string login { get; set; } = null!;
        public string password { get; set; } = null!;
        public string role { get; set; } = null!;
    }
}

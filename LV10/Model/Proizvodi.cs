using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LV10.Model
{
    public class Proizvodi
    {
        public string Naziv { get; set; }
        public int Kolicina { get; set; }
        public bool JeKupljeno { get; set; }
        public DateTime DatumSkladistenja { get; set; }
    }
}

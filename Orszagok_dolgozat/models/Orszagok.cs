using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Orszagok_dolgozat.models
{
    public class Orszagok
    {
        public string Nev { get; set; }
        public int Nepesseg { get; set; }
        public Orszagok(string nev, int nepesseg)
        {
            Nev = nev;
            Nepesseg = nepesseg;

        }
    }
}

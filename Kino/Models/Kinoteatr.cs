using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kino.Models
{
    public class Kinoteatr
    {
        public int id { get; set; }
        public string name {  get; set; }
        public int kol_zal {  get; set; }
        public int kol_mest { get; set; }
        public Kinoteatr() { }
        public Kinoteatr(int id,string name, int kol_zal, int kol_mest)
        {
            this.id = id;
            this.name = name;
            this.kol_zal = kol_zal;
            this.kol_mest = kol_mest;
        }
    }
}

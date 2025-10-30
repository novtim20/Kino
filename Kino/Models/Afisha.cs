using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kino.Models
{
    public class Afisha
    {
        public int Id { get; set; }
        public int nameA {  get; set; }
        public string film {  get; set; }
        public DateTime tme { get; set; }
        public int price {  get; set; }
        public Afisha() { }
        public Afisha(int Id,int nameA, string film, DateTime tme, int price)
        {
            this.Id = Id;
            this.nameA = nameA;
            this.film = film;
            this.tme = tme;
            this.price = price;
        }
    }
}

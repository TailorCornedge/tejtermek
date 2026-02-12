using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tejtermek
{
    internal class Sajt : Elelem
    {
        public string nev;

        public Sajt(string nev, double zsírtartalom, string laktozmentes, double hofok) : base (zsírtartalom, laktozmentes, hofok)
        {
            this.nev = nev;

        }
        public override string ToString()
        {
            return ($"Sajt neve: {nev}, zsírtartalma: {zsírtartalom}%, laktózmentes-e: {laktozmentes}, hőfok: {hofok}°");
        }
        public override bool ehetoe()
        {
            return true;
        }

        public override bool ihatoe()
        {
            if (this.hofok > 45)
            {
                return true;
            }
            return false;
        }
        public override bool lejarte(int i)
        {
            if (i > 10)
            {
                return true;
            }
            return false;
        }
        
    }
}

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

        public Sajt(string nev, double zsírtartalom, string laktozmentes, double hofok, bool titok_nyert) : base(zsírtartalom, laktozmentes, hofok, titok_nyert)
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
        public bool nyeremeny()
        {
            if (this.titok_nyert == true)
            {
                Random rnd = new Random();
                if (rnd.Next(1, 4) == 1)
                {
                    return true;
                }
            }
            return false;
        }
    }
}

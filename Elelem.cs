using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tejtermek
{
    internal class Elelem : Tejtermek
    {
        public double zsírtartalom;
        public string laktozmentes;
        public double hofok;
        protected bool titok_nyert;

        public Elelem(double zsírtartalom, string laktozmentes, double hofok, bool titok_nyert)
        {
            this.zsírtartalom = zsírtartalom;
            this.laktozmentes = laktozmentes;
            this.hofok = hofok;
            this.titok_nyert = titok_nyert;
        }

        public virtual bool ehetoe()
        {
            return true;
        }
        public virtual bool ihatoe()
        {
            return true;
        }
        public virtual bool lejarte(int i)
        {
            return true;
        }
    }
}

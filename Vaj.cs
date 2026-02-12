using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tejtermek
{
    internal class Vaj : Elelem
    {
        public string tipus;

        public Vaj(string tipus, double zsírtartalom, string laktozmentes, double hofok, bool titok_nyert) : base(zsírtartalom, laktozmentes, hofok, titok_nyert)
        {
            this.tipus = tipus;

        }
        public override string ToString()
        {
            return ($"Vaj fajtája: {tipus}, zsírtartalma: {zsírtartalom}%, laktózmentes-e: {laktozmentes}, hőfok: {hofok}°");
        }
        public override bool ehetoe()
        {
            if (this.hofok > 50)
            {
                return false;
            }
            return true;
        }

        public override bool ihatoe()
        {
            if (this.hofok > 50)
            {
                return true;
            }
            return false;
        }
        public override bool lejarte(int i)
        {
            if (i > 30)
            {
                return true;
            }
            return false;
        }
    }
}

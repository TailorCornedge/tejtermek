using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tejtermek
{
    internal class Tejfol : Elelem
    {
        public string eloallitas;

        public Tejfol(string eloallitas, double zsírtartalom, string laktozmentes, double hofok, bool titok_nyert) : base(zsírtartalom, laktozmentes, hofok, titok_nyert)
        {
            this.eloallitas = eloallitas;

        }
        public override string ToString()
        {
            return ($"Tejföl előállítása: {eloallitas}, zsírtartalma: {zsírtartalom}%, laktózmentes-e: {laktozmentes}, hőfok: {hofok}°");
        }
        public override bool ehetoe()
        {
            if (this.hofok > 30)
            {
                return false;
            }
            return true;
        }

        public override bool ihatoe()
        {
            if (this.hofok > 30)
            {
                return true;
            }
            return false;
        }
        public override bool lejarte(int i)
        {
            if (i > 35)
            {
                return true;
            }
            return false;
        }
    }
}

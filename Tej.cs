using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tejtermek
{
    internal class Tej : Elelem
    {
        public string nemzet;

        public Tej(string nemzet, double zsírtartalom, string laktozmentes, double hofok, bool titok_nyert) : base(zsírtartalom, laktozmentes, hofok, titok_nyert)
        {
            this.nemzet = nemzet;

        }
        public override string ToString()
        {
            return ($"Tej nemzetisége: {nemzet}, zsírtartalma: {zsírtartalom}%, laktózmentes-e: {laktozmentes}, hőfok: {hofok}°");
        }
        public override bool ehetoe()
        {
            if (this.hofok < -10)
            {
                return true;
            }
            return false;
        }

        public override bool ihatoe()
        {
            return true;
        }
        public override bool lejarte(int i)
        {
            if (i > 29)
            {
                return true;
            }
            return false;
        }
    }
}

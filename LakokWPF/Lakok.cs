using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LakokWPF
{
    internal class Lakok
    {
        public Lakok(string cim, int lakokSzama, string lakokNeve, int terulet, int tartozas)
        {
            this.cim = cim;
            this.lakokSzama = lakokSzama;
            this.lakokNeve = lakokNeve;
            this.terulet = terulet;
            this.tartozas = tartozas;
        }

        public string cim { get; private set; }
        public int lakokSzama { get; private set; }
        public string lakokNeve { get; private set; }
        public int terulet { get; private set; }
        public int tartozas { get; set; }

        public Lakok(string sor)
        {
            int firstCommaIndex = sor.IndexOf(',');
            if (firstCommaIndex >= 0)
            {
                sor = sor.Substring(0, firstCommaIndex) + sor.Substring(firstCommaIndex + 1);
            }

            string[] adatok = sor.Split(',');
            this.cim = adatok[0];
            this.lakokSzama = int.Parse(adatok[1]);
            this.lakokNeve = adatok[2];
            this.terulet = int.Parse(adatok[3]);
            this.tartozas = int.Parse(adatok[4]);
        }

        public bool Tartozas(int tartozas)
        {
            if (tartozas == 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public bool Zsufoltsag(int terulet, int lakokSzama)
        {
            double max_lakok = (terulet - 40) / 4;
            if (max_lakok > lakokSzama)
            {
                return true;
            }
            else { return false; }
        }

        public void Egyenlites()
        {
            tartozas = 0;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace GTA6Spelers
{
    internal class Missie
    {
        public int Beloning { get; set; }
        public string Missienaam { get; set; }
        public int Speeltijd { get; set; }

        private string LangeOfkorteMissie()
        {
            string langeOfKorteMissie;

            if (Speeltijd >= 25)
            {
                langeOfKorteMissie = "Lang";
            }
            else
            {
                langeOfKorteMissie = "Kort";
            }

            return langeOfKorteMissie;
        }

        private Missie(string missienaam, int speeltijd, int beloning)
        {
            missienaam = Missienaam;
            speeltijd = Speeltijd;
            beloning = Beloning;
        }

        public override string ToString()
        {
            return $"{Missienaam} ({Speeltijd})";
        }

    }
}

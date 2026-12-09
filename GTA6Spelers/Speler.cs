using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;

namespace GTA6Spelers
{
    internal class Speler
    {
        List<string> missies = new List<string>();

        public string Achternaam { get; set; }
        public string Gamertag { get; set; }
        public int Id { get; set; }
        public List<string> Missies { get; }
        public string VolledigeNaam { get; }
        public string Voornaam { get; set; }

        private int AantalKorteMissies()
        {

        }

        private int AantalLangeMissies()
        {
            foreach (var missie in Missies)
            {
                
            }
        }

        private int AantalMissies()
        {
            return Missies.Count;
        }

        private Speler()
        {

        }

        private Speler(int id, string gamertag, string voornaam, string achternaam)
        {
            id = Id;
            gamertag = Gamertag;
            voornaam = Voornaam;
            achternaam = Achternaam;
        }

        public override string ToString()
        {
            return $"{Gamertag}";
        }

        private int TotaleBeloning()
        {
            foreach (var missie in Missies)
            {
                
            }
        }

        private void VerwijderMissie(Missie missie)
        {

        }
        private void VoegMissieToe(Missie missie)
        {

        }
    }
}

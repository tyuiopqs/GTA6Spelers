using MySql.Data.MySqlClient;

namespace GTA6Spelers
{
    public partial class Form1 : Form
    {



        public Form1()
        {
            InitializeComponent();
            MySqlConnection conn = new MySqlConnection();
            MySqlCommand cmd = new MySqlCommand();
            conn.ConnectionString = "server=localhost;user id=root;database=gta6";
            cmd.Connection = conn;





        }

        private void LaadSpelers()
        {
            MySqlConnection conn = new MySqlConnection();
            MySqlCommand cmd = new MySqlCommand();
            conn.ConnectionString = "server=localhost;user id=root;database=gta6";
            cmd.Connection = conn;
            cmd.CommandText = "select idSpeler, Gamertag, Voornaam, Achternaam from speler order by Gamertag";

            conn.Open();

            MySqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Speler speler = new Speler(dr[0], dr[1], dr[2], dr[3]);

                lstSpelers.Items.Add(speler);
            }

            conn.Close();

            foreach (var speler in lstSpelers.Items)
            {
                LaadMissies(speler);
            }
        }

        private void btnBesteSpeler_Click(object sender, EventArgs e)
        {

        }

        private void LaadMissies(Speler speler)
        {
            MySqlConnection conn = new MySqlConnection();
            MySqlCommand cmd = new MySqlCommand();
            conn.ConnectionString = "server=localhost;user id=root;database=gta6";
            cmd.Connection = conn;
            cmd.CommandText = "select Missienaam, Speeltijd, Beloning from missie where speler_idSpeler = ... order by idMissie";

            conn.Open();

            MySqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Missie missie = new Missie();

                VoegMissieToe(missie);
            }

            conn.Close();
        }

        private void lstSpelers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstSpelers.SelectedItem != null)
            {
                ToonSpelerDetails();
                ToonMissiesInListbox();
            }
        }

        private void lstMissies_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstMissies.select)
            {

            }
        }
    }
}

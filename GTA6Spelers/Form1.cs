using MySql.Data.MySqlClient;

namespace GTA6Spelers
{
    public partial class Form1 : Form
    {
        MySqlConnection conn = new MySqlConnection();



        public Form1()
        {
            InitializeComponent();

            conn = MySqlConnection();

        }

        private void btnBesteSpeler_Click(object sender, EventArgs e)
        {
            
        }
    }
}

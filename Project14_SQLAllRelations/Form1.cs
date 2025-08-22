using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project14_SQLAllRelations
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //sqlConnection bağlantısı
        string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Db14Project20;Integrated Security=True";
        void TeamsList()
        {
            //sqlConnection bağlantısı ve teams tablosundaki verileri datagridview'a çekme
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Teams", connection);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                dataGridView1.DataSource = dataTable;
            }
        }
        void PlayersList()
        {
            //sqlConnection bağlantısı ve players tablosundaki verileri datagridview'a çekme
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT pl.PlayerName, t.TeamName FROM Players pl join Teams t on pl.TeamId=t.TeamId", connection);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                dataGridView4.DataSource = dataTable;
            }
        }
        void SponsorsList()
        {
            //sqlConnection bağlantısı ve sponsors tablosundaki verileri datagridview'a çekme
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT SponsorId, SponsorName FROM Sponsors", connection);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                dataGridView2.DataSource = dataTable;
            }
        }
        void PlayersTeamsList()
        {
            //sqlConnection bağlantısı ve players_teams tablosundaki verileri datagridview'a çekme
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT td.TeamDetailId,t.TeamName,td.TeamColor,td.TeamCity,td.TeamValue  FROM TeamDetails td join Teams t on td.TeamId=t.TeamId", connection);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                dataGridView3.DataSource = dataTable;
            }
        }
        void TeamSponsorsList()
        {
            //sqlConnection bağlantısı ve team_sponsors tablosundaki verileri datagridview'a çekme
            //ama verileri teamId yerine teamName ve sponsorId yerine sponsorName olarak gösterme
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT ts.TeamId, t.TeamName, ts.SponsorId, s.SponsorName FROM TeamSponsors ts JOIN Teams t ON ts.TeamId = t.TeamId JOIN Sponsors s ON ts.SponsorId = s.SponsorId", connection);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                dataGridView5.DataSource = dataTable;
            }

        }
        private void Form1_Load_1(object sender, EventArgs e)
        {
            TeamsList();
            PlayersList();
            SponsorsList();
            PlayersTeamsList();
            TeamSponsorsList();
        }
    }
}

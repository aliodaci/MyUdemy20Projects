using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project10_PostgreSQLToDoListApp
{
    public partial class FrmToDoListApp : Form
    {
        public FrmToDoListApp()
        {
            InitializeComponent();
        }

        private void FrmToDoListApp_Load(object sender, EventArgs e)
        {
            //Npgsql connection string
            Npgsql.NpgsqlConnection conn = new Npgsql.NpgsqlConnection("Server=localhost;Username=postgres;Password=1234;Database=DbProject10Todolist");
            string sql = "SELECT * FROM todolist";
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, conn);
            DataSet ds = new DataSet();
            try
            {
                conn.Open();
                da.Fill(ds, "todolist");
                dataGridView1.DataSource = ds.Tables["todolist"];
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }
    }
}

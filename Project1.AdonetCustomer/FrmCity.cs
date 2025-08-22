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

namespace Project1.AdonetCustomer
{
    public partial class FrmCity : Form
    {
        public FrmCity()
        {
            InitializeComponent();
        }
        SqlConnection sqlConnection = new SqlConnection("Server=(localdb)\\MSSQLLocalDB;initial catalog=DbCustomer;integrated security=true");
        private void btnList_Click(object sender, EventArgs e)
        {
            sqlConnection.Open();
            SqlCommand cmd=new SqlCommand("Select * from Tbl_City", sqlConnection);
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(cmd);
            DataTable dataTable = new DataTable();
            sqlDataAdapter.Fill(dataTable);
            dataGridView1.DataSource = dataTable;

            sqlConnection.Close();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            sqlConnection.Open();
            SqlCommand cmd= new SqlCommand("Insert into Tbl_City (CityName, CityCountry) values (@cityName,@cityCountry)", sqlConnection);
            cmd.Parameters.AddWithValue("@cityName", txtCityName.Text);
            cmd.Parameters.AddWithValue("@cityCountry", txtCityCountry.Text);
            cmd.ExecuteNonQuery();
            sqlConnection.Close();
            MessageBox.Show("City added successfully!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            sqlConnection.Open();
            SqlCommand cmd=new SqlCommand("delete from Tbl_City where CityId=@cityId", sqlConnection);
            cmd.Parameters.AddWithValue("@cityId",Convert.ToInt32(txtCityId.Text));
            cmd.ExecuteNonQuery();
            sqlConnection.Close();
            MessageBox.Show("City deleted successfully!","Warning!",MessageBoxButtons.OK,MessageBoxIcon.Information);  

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            sqlConnection.Open();
            SqlCommand cmd =new SqlCommand("Update Tbl_City set CityName=@cityName, CityCountry=@cityCountry where CityId=@cityId",sqlConnection);
            cmd.Parameters.AddWithValue("@cityName", txtCityName.Text);
            cmd.Parameters.AddWithValue("@cityCountry", txtCityCountry.Text);
            cmd.Parameters.AddWithValue("@cityId", Convert.ToInt32(txtCityId.Text));
            cmd.ExecuteNonQuery();
            sqlConnection.Close();
            MessageBox.Show("City Updated successfully!", "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            sqlConnection.Open();
            SqlCommand cmd=new SqlCommand("Select * from Tbl_City where CityName=@cityName", sqlConnection);
            cmd.Parameters.AddWithValue("@cityName",txtCityName.Text);
            SqlDataAdapter sqlDataAdapter=new SqlDataAdapter(cmd);
            DataTable dataTable = new DataTable();
            sqlDataAdapter.Fill(dataTable);
            if(dataTable.Rows.Count>0)
            {
                dataGridView1.DataSource = dataTable;
            }
            else
            {
                MessageBox.Show("No city found with the given name.", "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dataGridView1.DataSource = null;
            }
                sqlConnection.Close();
        }
    }
}

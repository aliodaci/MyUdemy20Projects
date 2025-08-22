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
    public partial class FrmCustomer : Form
    {
        public FrmCustomer()
        {
            InitializeComponent();
        }
        SqlConnection connection = new SqlConnection("Server=(localdb)\\MSSQLLocalDB;initial catalog=DbCustomer;integrated security=true;");
        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnList_Click(object sender, EventArgs e)
        {
            connection.Open();
            SqlCommand cmd = new SqlCommand("select CustomerId, CustomerName,CustomerSurname, CustomerBalance, CustomerStatus, CityName from Tbl_Customer inner join Tbl_City on Tbl_City.CityId=Tbl_Customer.CustomerCity", connection);
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(cmd);
            DataTable dataTable = new DataTable();
            sqlDataAdapter.Fill(dataTable);
            dataGridView1.DataSource = dataTable;
            connection.Close();
        }

        private void btnProcedure_Click(object sender, EventArgs e)
        {
            connection.Open();
            SqlCommand cmd = new SqlCommand("Execute CustomerListWithCity", connection);
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(cmd);
            DataTable dataTable = new DataTable();
            sqlDataAdapter.Fill(dataTable);
            dataGridView1.DataSource = dataTable;
            connection.Close();

        }

        private void FrmCustomer_Load(object sender, EventArgs e)
        {
            connection.Open();
            SqlCommand cmd = new SqlCommand("select * from Tbl_City", connection);
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(cmd);
            DataTable dataTable = new DataTable();
            sqlDataAdapter.Fill(dataTable);
            cmbCityList.ValueMember = "CityId";
            cmbCityList.DisplayMember = "CityName";
            cmbCityList.DataSource = dataTable;
            connection.Close();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            connection.Open();
            SqlCommand cmd = new SqlCommand("Insert into Tbl_Customer(CustomerName,CustomerSurname, CustomerBalance, CustomerStatus, CustomerCity) values (@customerName, @customerSurname, @customerBalance, @customerStatus, @customerCity)", connection);
            cmd.Parameters.AddWithValue("@customerName", txtCustomerName.Text);
            cmd.Parameters.AddWithValue("@customerSurname", txtCustomerSurname.Text);
            cmd.Parameters.AddWithValue("@customerBalance", Convert.ToDecimal(txtBalance.Text));
            cmd.Parameters.AddWithValue("@customerCity", cmbCityList.SelectedValue);
            if (rdbActive.Checked)
            {
                cmd.Parameters.AddWithValue("@customerStatus", true);
            }
            else
            {
                cmd.Parameters.AddWithValue("@customerStatus", false);
            }
            cmd.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Customer added successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            connection.Open();
            SqlCommand cmd=new SqlCommand("Delete from Tbl_Customer where CustomerId=@customerId",connection);
            cmd.Parameters.AddWithValue("@customerId", Convert.ToInt32(txtCustomerId.Text));
            cmd.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Customer deleted successfully!", "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            connection.Open();
            SqlCommand cmd = new SqlCommand("update Tbl_Customer set CustomerName=@customerName,CustomerSurname=@customerSurname,CustomerBalance=@customerBalance,CustomerStatus=@customerStatus,CustomerCity=@customerCity where CustomerId=@customerId",connection);
            cmd.Parameters.AddWithValue("@customerName", txtCustomerName.Text);
            cmd.Parameters.AddWithValue("@customerSurname", txtCustomerSurname.Text);
            cmd.Parameters.AddWithValue("@customerBalance", Convert.ToDecimal(txtBalance.Text));
            cmd.Parameters.AddWithValue("@customerCity", cmbCityList.SelectedValue);
            cmd.Parameters.AddWithValue("@customerId", Convert.ToInt32(txtCustomerId.Text));
            if (rdbActive.Checked)
            {
                cmd.Parameters.AddWithValue("@customerStatus", true);
            }
            else
            {
                cmd.Parameters.AddWithValue("@customerStatus", false);
            }
            cmd.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Customer updated successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            connection.Open();
            SqlCommand cmd = new SqlCommand("select CustomerId, CustomerName,CustomerSurname, CustomerBalance, CustomerStatus, CityName from Tbl_Customer inner join Tbl_City on Tbl_City.CityId=Tbl_Customer.CustomerCity where CustomerName=@customerName", connection);
            cmd.Parameters.AddWithValue("@customerName", txtCustomerName.Text);
            cmd.Parameters.AddWithValue("@customerId", Convert.ToInt32(txtCustomerId.Text));
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(cmd);
            DataTable dataTable = new DataTable();
            sqlDataAdapter.Fill(dataTable);
            if (dataTable.Rows.Count > 0)
            {
                dataGridView1.DataSource = dataTable;
            }
            else
            {
                MessageBox.Show("No city found with the given name.", "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dataGridView1.DataSource = null;
            }
            connection.Close();
        }
    }
}

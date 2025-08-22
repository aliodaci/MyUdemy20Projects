using Dapper;
using Project5_DapperNorthwind.Dtos.CategoryDtos;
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

namespace Project5_DapperNorthwind
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        SqlConnection connectionString = new SqlConnection("Server=(localdb)\\MSSQLLocalDB; initial catalog=Db5Project20;integrated security=true");
        private async void btnCategoryList_Click_1(object sender, EventArgs e)
        {
            string query = "SELECT * FROM Categories";
            var categories = await connectionString.QueryAsync<ResultCategoryDto>(query);
            if (categories != null && categories.Any())
            {
                dataGridView1.DataSource = categories.ToList();
            }
            else
            {
                MessageBox.Show("No categories found.");
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            string sql = "INSERT INTO Categories (CategoryName, Description) VALUES (@CategoryName, @Description)";
            var parameters = new
            {
                CategoryName = txtCategoryName.Text,
                Description = txtCategoryDetails.Text
            };
            try
            {
                await connectionString.ExecuteAsync(sql, parameters);
                MessageBox.Show("Category added successfully.");
                txtCategoryName.Clear();
                txtCategoryDetails.Clear();
                btnCategoryList_Click_1(sender, e); // Refresh the category list
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            string sql = "UPDATE Categories SET CategoryName = @CategoryName, Description = @Description WHERE CategoryId = @CategoryId";
            var parameters = new
            {
                CategoryId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["CategoryId"].Value),
                CategoryName = txtCategoryName.Text,
                Description = txtCategoryDetails.Text
            };
            try
            {
                await connectionString.ExecuteAsync(sql, parameters);
                MessageBox.Show("Category updated successfully.");
                txtCategoryName.Clear();
                txtCategoryDetails.Clear();
                btnCategoryList_Click_1(sender, e); // Refresh the category list
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
            }

        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            string sql = "DELETE FROM Categories WHERE CategoryId = @CategoryId";
            var parameters = new
            {
                CategoryId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["CategoryId"].Value)
            };
            try
            {
                await connectionString.ExecuteAsync(sql, parameters);
                MessageBox.Show("Category deleted successfully.");
                btnCategoryList_Click_1(sender, e); // Refresh the category list
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
            }
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            //Category Count
            lblCategoryCount.Text = "Loading...";
            string countQuery = "SELECT COUNT(*) FROM Categories";
            try
            {
                int categoryCount = await connectionString.ExecuteScalarAsync<int>(countQuery);
                lblCategoryCount.Text = $"Total Categories: {categoryCount}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while counting categories: {ex.Message}");
            }

            //Product Count
            lblProductCount.Text = "Loading...";
            string productCountQuery = "SELECT COUNT(*) FROM Products";
            try
            {
                int productCount = await connectionString.ExecuteScalarAsync<int>(productCountQuery);
                lblProductCount.Text = $"Total Products: {productCount}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while counting products: {ex.Message}");
            }

            //Product average total stock count
             lblAvgProductStock.Text = "Loading...";
            string productAverageQuery = "SELECT AVG(UnitsInStock) FROM Products";
            try
            {
                decimal productAverage = await connectionString.ExecuteScalarAsync<decimal>(productAverageQuery);
                lblAvgProductStock.Text = $"Average Stock: {productAverage:F2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while calculating average stock: {ex.Message}");
            }

            //Seafood Product Total Price
            lblSeafoodProductPrice.Text = "Loading...";
            string seafoodTotalPriceQuery = "SELECT SUM(UnitPrice * UnitsInStock) FROM Products WHERE CategoryId = (SELECT CategoryId FROM Categories WHERE CategoryName = 'Seafood')";
            try
            {
                decimal seafoodTotalPrice = await connectionString.ExecuteScalarAsync<decimal>(seafoodTotalPriceQuery);
                lblSeafoodProductPrice.Text = $"Seafood Total Price: {seafoodTotalPrice:C2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while calculating seafood total price: {ex.Message}");
            }
        }
    }
}

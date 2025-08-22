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
    public partial class FrmCategory : Form
    {
        public FrmCategory()
        {
            InitializeComponent();
        }
        string conn = "Server=localhost;Username=postgres;Password=1234;Database=DbProject10Todolist";
        void CategoryList()
        {
            //Npgsql connection string
            var connectionString = new Npgsql.NpgsqlConnection(conn);
            string sql = "SELECT * FROM categories order by \"CategoryId\"";
            Npgsql.NpgsqlDataAdapter da = new Npgsql.NpgsqlDataAdapter(sql, conn);
            DataSet ds = new DataSet();
            try
            {
                connectionString.Open();
                da.Fill(ds, "categories");
                dataGridView1.DataSource = ds.Tables["categories"];
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                connectionString.Close();
            }
        }

        private void FrmCategory_Load(object sender, EventArgs e)
        {
            CategoryList();
        }

        private void btnList_Click(object sender, EventArgs e)
        {
            CategoryList();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            // Create a new category
            var connection= new Npgsql.NpgsqlConnection(conn);
            string categoryName = txtCategoryName.Text.Trim();
            string sql = "insert into categories (\"CategoryName\") values (@categoryName)";
            using (Npgsql.NpgsqlCommand cmd = new Npgsql.NpgsqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@categoryName", categoryName);
                try
                {
                    connection.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Category created successfully.");
                    CategoryList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
                finally
                {
                    connection.Close();
                }
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            //delete a category but datagridview selection is required
            var connection = new Npgsql.NpgsqlConnection(conn);
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int categoryId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);
                string sql = "DELETE FROM categories WHERE \"CategoryId\" = @categoryId";
                using (Npgsql.NpgsqlCommand cmd = new Npgsql.NpgsqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@categoryId", categoryId);
                    try
                    {
                        connection.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Category deleted successfully.");
                        CategoryList();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                    finally
                    {
                        connection.Close();
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a category to delete.");

            }
            
            }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Update a category but datagridview selection is required
            var connection = new Npgsql.NpgsqlConnection(conn);
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int categoryId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);
                string categoryName = txtCategoryName.Text.Trim();
                string sql = "UPDATE categories SET \"CategoryName\" = @categoryName WHERE \"CategoryId\" = @categoryId";
                using (Npgsql.NpgsqlCommand cmd = new Npgsql.NpgsqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@categoryName", categoryName);
                    cmd.Parameters.AddWithValue("@categoryId", categoryId);
                    try
                    {
                        connection.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Category updated successfully.");
                        CategoryList();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                    finally
                    {
                        connection.Close();
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a category to update.");
            }
        }

        private void btnId_Click(object sender, EventArgs e)
        {
            //Id'ye ve categoryName'e göre arama yap
            var connection = new Npgsql.NpgsqlConnection(conn);
            string sql = "SELECT * FROM categories WHERE \"CategoryId\" = @categoryId";
            using (Npgsql.NpgsqlCommand cmd = new Npgsql.NpgsqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@categoryId", Convert.ToInt32(txtCategoryId.Text.Trim()));
                Npgsql.NpgsqlDataAdapter da = new Npgsql.NpgsqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                try
                {
                    connection.Open();
                    da.Fill(ds, "categories");
                    dataGridView1.DataSource = ds.Tables["categories"];
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
                finally
                {
                    connection.Close();
                }
            }


        }
    }
}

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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string connectionString = "Server=localhost;Username=postgres;Password=1234;Database=DbProject10Todolist";
        void ProductList()
        {
            //todolist listesini datagridview listele ama datagridview kısmında kategori ismi de görünsün
            var conn = new Npgsql.NpgsqlConnection(connectionString);
            conn.Open();
            string sql = "SELECT t.\"Id\", t.\"Title\", c.\"CategoryName\", t.\"Priority\", t.\"Description\", t.\"Status\" FROM todolist t JOIN categories c ON t.\"CategoryId\" = c.\"CategoryId\" ORDER BY t.\"Id\"";
            Npgsql.NpgsqlDataAdapter da = new Npgsql.NpgsqlDataAdapter(sql, conn);
            DataSet ds = new DataSet();
            try
            {
                da.Fill(ds, "todolist");
                dataGridView1.DataSource = ds.Tables["todolist"];
                // DataGridView'de sütun başlıklarını ayarla
                dataGridView1.Columns["Id"].HeaderText = "ID";
                dataGridView1.Columns["Title"].HeaderText = "Title";
                dataGridView1.Columns["CategoryName"].HeaderText = "Category";
                dataGridView1.Columns["Priority"].HeaderText = "Priority";
                dataGridView1.Columns["Description"].HeaderText = "Description";
                dataGridView1.Columns["Status"].HeaderText = "Status";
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
        void CategoryList()
        {
            //kategori llistesini comboboxa ekleme
            var conn = new Npgsql.NpgsqlConnection(connectionString);
            string sql = "SELECT \"CategoryId\", \"CategoryName\" FROM categories ORDER BY \"CategoryId\"";
            Npgsql.NpgsqlDataAdapter da = new Npgsql.NpgsqlDataAdapter(sql, conn);
            DataSet ds = new DataSet();
            try
            {
                conn.Open();
                da.Fill(ds, "categories");
                cmbCategory.DataSource = ds.Tables["categories"];
                cmbCategory.DisplayMember = "CategoryName";
                cmbCategory.ValueMember = "CategoryId";
                cmbCategory.SelectedIndex = 0;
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
        private void Form1_Load(object sender, EventArgs e)
        {
            //Npgsql connection string
            ProductList();
            CategoryList();
        }

        private void btnCategoryList_Click(object sender, EventArgs e)
        {
            FrmCategory category = new FrmCategory();
            category.ShowDialog();
        }

        private void btnList_Click(object sender, EventArgs e)
        {
            // Npgsql connection string
            ProductList();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            //yeni bir todolist ekleme
            var conn = new Npgsql.NpgsqlConnection(connectionString);
            string titleName = txtTitle.Text.Trim();
            int categoryId = Convert.ToInt32(cmbCategory.SelectedValue);
            string priority = txtPriority.Text.Trim();
            string description = txtDescription.Text.Trim();
            //eğer rbCompleted.Checked ise tamamlandı olarak işaretle, değilse devam eden olarak işaretle
            bool isCompleted = false;
            if (rdbCompleted.Checked)
            {
                isCompleted = true;
            }
            if (rdbContinue.Checked)
            {
                isCompleted = false;
            }
            string sql = "INSERT INTO todolist (\"Title\", \"CategoryId\", \"Priority\", \"Description\", \"Status\") VALUES (@title, @categoryId, @priority, @description, @status   )";
            conn.Open();
            using (Npgsql.NpgsqlCommand cmd = new Npgsql.NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@title", titleName);
                cmd.Parameters.AddWithValue("@categoryId", categoryId);
                cmd.Parameters.AddWithValue("@priority", priority);
                cmd.Parameters.AddWithValue("@description", description);
                cmd.Parameters.AddWithValue("@status", isCompleted);
                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Task created successfully.");
                    // Listeyi güncelle
                    txtTitle.Clear();
                    txtPriority.Clear();
                    txtDescription.Clear();
                    rdbCompleted.Checked = false;
                    rdbContinue.Checked = false;
                    cmbCategory.SelectedIndex = 0;
                    cmbCategory.Text = "";
                    cmbCategory.SelectedIndex = -1;
                    cmbCategory.Text = "Select Category";
                    // Listeyi yeniden yükle
                    ProductList();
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

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Seçilen todo öğesini silme
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var conn = new Npgsql.NpgsqlConnection(connectionString);
                int selectedId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);
                string sql = "DELETE FROM todolist WHERE \"Id\" = @id";
                conn.Open();
                using (Npgsql.NpgsqlCommand cmd = new Npgsql.NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", selectedId);
                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Task deleted successfully.");
                        // Listeyi yeniden yükle
                        ProductList();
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
            else
            {
                MessageBox.Show("Please select a task to delete.");
            }
        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            // Seçilen todo öğesini güncelleme
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var conn = new Npgsql.NpgsqlConnection(connectionString);
                int selectedId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);
                string titleName = txtTitle.Text.Trim();
                int categoryId = Convert.ToInt32(cmbCategory.SelectedValue);
                string priority = txtPriority.Text.Trim();
                string description = txtDescription.Text.Trim();
                bool isCompleted = rdbCompleted.Checked;
                string sql = "UPDATE todolist SET \"Title\" = @title, \"CategoryId\" = @categoryId, \"Priority\" = @priority, \"Description\" = @description, \"Status\" = @status WHERE \"Id\" = @id";
                conn.Open();
                using (Npgsql.NpgsqlCommand cmd = new Npgsql.NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@title", titleName);
                    cmd.Parameters.AddWithValue("@categoryId", categoryId);
                    cmd.Parameters.AddWithValue("@priority", priority);
                    cmd.Parameters.AddWithValue("@description", description);
                    cmd.Parameters.AddWithValue("@status", isCompleted);
                    cmd.Parameters.AddWithValue("@id", selectedId);
                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Task updated successfully.");
                        // Listeyi yeniden yükle
                        txtTitle.Clear();
                        txtPriority.Clear();
                        txtDescription.Clear();
                        rdbCompleted.Checked = false;
                        rdbContinue.Checked = false;
                        cmbCategory.SelectedIndex = 0;
                        cmbCategory.Text = "";
                        cmbCategory.SelectedIndex = -1;
                        cmbCategory.Text = "Select Category";
                        ProductList();
                        CategoryList();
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

        private void btnAllList_Click(object sender, EventArgs e)
        {
            ProductList();
            CategoryList();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            //status seçeneğine göre listeleme rdbCompleted.Checked ise tamamlananları listele, rdbContinue.Checked ise devam edenleri listele
            var conn = new Npgsql.NpgsqlConnection(connectionString);
            string sql = "SELECT t.\"Id\", t.\"Title\", c.\"CategoryName\", t.\"Priority\", t.\"Description\", t.\"Status\" FROM todolist t JOIN categories c ON t.\"CategoryId\" = c.\"CategoryId\" WHERE t.\"Status\" = true ORDER BY t.\"Id\"";
            Npgsql.NpgsqlDataAdapter da = new Npgsql.NpgsqlDataAdapter(sql, conn);
            DataSet ds = new DataSet();
            try
            {
                conn.Open();
                da.Fill(ds, "todolist");
                dataGridView1.DataSource = ds.Tables["todolist"];
                // DataGridView'de sütun başlıklarını ayarla
                dataGridView1.Columns["Id"].HeaderText = "ID";
                dataGridView1.Columns["Title"].HeaderText = "Title";
                dataGridView1.Columns["CategoryName"].HeaderText = "Category";
                dataGridView1.Columns["Priority"].HeaderText = "Priority";
                dataGridView1.Columns["Description"].HeaderText = "Description";
                dataGridView1.Columns["Status"].HeaderText = "Status";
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

        private void btnContinue_Click(object sender, EventArgs e)
        {
            //status seçeneğine göre listeleme rdbCompleted.Checked ise tamamlananları listele, rdbContinue.Checked ise devam edenleri listele
            var conn = new Npgsql.NpgsqlConnection(connectionString);
            string sql = "SELECT t.\"Id\", t.\"Title\", c.\"CategoryName\", t.\"Priority\", t.\"Description\", t.\"Status\" FROM todolist t JOIN categories c ON t.\"CategoryId\" = c.\"CategoryId\" WHERE t.\"Status\" = false ORDER BY t.\"Id\"";
            Npgsql.NpgsqlDataAdapter da = new Npgsql.NpgsqlDataAdapter(sql, conn);
            DataSet ds = new DataSet();
            try
            {
                conn.Open();
                da.Fill(ds, "todolist");
                dataGridView1.DataSource = ds.Tables["todolist"];
                // DataGridView'de sütun başlıklarını ayarla
                dataGridView1.Columns["Id"].HeaderText = "ID";
                dataGridView1.Columns["Title"].HeaderText = "Title";
                dataGridView1.Columns["CategoryName"].HeaderText = "Category";
                dataGridView1.Columns["Priority"].HeaderText = "Priority";
                dataGridView1.Columns["Description"].HeaderText = "Description";
                dataGridView1.Columns["Status"].HeaderText = "Status";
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

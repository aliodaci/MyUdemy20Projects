using Project4_EntityFrameworkCodeFirstMovie.DAL.Context;
using Project4_EntityFrameworkCodeFirstMovie.DAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project4_EntityFrameworkCodeFirstMovie
{
    public partial class FrmCategory : Form
    {
        public FrmCategory()
        {
            InitializeComponent();
        }
        MovieContext context = new MovieContext();
        private void btnList_Click(object sender, EventArgs e)
        {
            var movies = context.Categories.ToList();
            dataGridView1.DataSource = movies;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Category category = new Category();
            category.CategoryName = txtCategoryName.Text;
            context.Categories.Add(category);
            context.SaveChanges();
            MessageBox.Show("Category added successfully!");    
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
           // Category category = context.Categories.FirstOrDefault(x => x.CategoryId == Convert.ToInt32(txtCategoryId.Text));
           var category = context.Categories.Find(Convert.ToInt32(txtCategoryId.Text));
            if (category != null)
            {
                category.CategoryName = txtCategoryName.Text;
                context.SaveChanges();
                MessageBox.Show("Category updated successfully!");
            }
            else
            {
                MessageBox.Show("Category not found!");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id= Convert.ToInt32(txtCategoryId.Text);
            var values=context.Categories.Find(id);
            context.Categories.Remove(values);
            context.SaveChanges();
            MessageBox.Show("Category deleted successfully!");
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            var values = context.Categories.Where(x => x.CategoryName.Contains(txtSearch.Text)).ToList();
            dataGridView1.DataSource = values;
        }
    }
}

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
    public partial class FrmMovie : Form
    {
        public FrmMovie()
        {
            InitializeComponent();
        }
        MovieContext db = new MovieContext();
        void CategoryList()
        {
            var movieCategoryList = db.Categories.ToList();
            cmbCategory.DataSource = movieCategoryList;
            cmbCategory.DisplayMember = "CategoryName";
            cmbCategory.ValueMember = "CategoryId";
        }
        private void btnList_Click(object sender, EventArgs e)
        {
            var movieList= db.Movies.ToList();
            dataGridView1.DataSource = movieList;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var movieAdd = new Movie
            {
                Name = txtName.Text,
                CategoryId = Convert.ToInt32(cmbCategory.SelectedValue),
                Description = txtDescription.Text,
                Duration = Convert.ToInt32(txtDuration.Text),
                CreateDate=Convert.ToDateTime(msdtxtDate.Text),
            };
            db.Movies.Add(movieAdd);
            db.SaveChanges();
            MessageBox.Show("Movie Added Successfully");
        }

        private void FrmMovie_Load(object sender, EventArgs e)
        {
            CategoryList();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var movieId= Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
            var movieDelete = db.Movies.Find(movieId);
            if (movieDelete != null)
            {
                db.Movies.Remove(movieDelete);
                db.SaveChanges();
                MessageBox.Show("Movie Deleted Successfully");
            }
            else
            {
                MessageBox.Show("Movie Not Found");
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            

            // Search for a movie by name
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter a movie name to search.");
                return;
            }
           
            var searchTerm = txtName.Text.ToLower();
            var searchResults = db.Movies
                .Where(m => m.Name.ToLower().Contains(searchTerm))
                .ToList();
            if (searchResults.Any())
            {
                var movieDetails = searchResults
                    .Join(db.Categories,
                        movie => movie.CategoryId,
                        category => category.CategoryId,
                        (movie, category) => new
                        {
                            movieId = movie.Id,
                            movieName = movie.Name,
                            movieDuration = movie.Duration,
                            movieDescription = movie.Description,
                            movieCreateDate = movie.CreateDate,
                            categoryName = category.CategoryName
                        }).ToList();
                dataGridView1.DataSource = movieDetails;

            }
            else
            {
                MessageBox.Show("No movies found with that name.");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            var movieId = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
            var movieUpdate = db.Movies.Find(movieId);
            if (movieUpdate != null)
            {
                movieUpdate.Name = txtName.Text;
                movieUpdate.CategoryId = Convert.ToInt32(cmbCategory.SelectedValue);
                movieUpdate.Description = txtDescription.Text;
                movieUpdate.Duration = Convert.ToInt32(txtDuration.Text);
                movieUpdate.CreateDate = Convert.ToDateTime(msdtxtDate.Text);

                db.SaveChanges();
                MessageBox.Show("Movie Updated Successfully");
            }
            else
            {
                MessageBox.Show("Movie Not Found");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Clear all input fields
            txtName.Clear();
            cmbCategory.SelectedIndex = -1; // Reset the combo box selection
            txtDescription.Clear();
            txtDuration.Clear();
            msdtxtDate.Clear();
            // Optionally, you can also clear the DataGridView
            //dataGridView1.DataSource = null; // Clear the DataGridView
           // dataGridView1.Rows.Clear(); // Clear any rows in the DataGridView
            MessageBox.Show("Fields Cleared Successfully");
        }

        private void btnMovieCategoryList_Click(object sender, EventArgs e)
        {
            // Open the category list form
            var values = db.Movies.
                Join(db.Categories,
                 movie=> movie.CategoryId,
                 category => category.CategoryId,
                 (movie, category) => new
                 {
                     movieId = movie.Id,
                     movieName = movie.Name,
                     movieDuration = movie.Duration,
                     movieDescription = movie.Description,
                     movieCreateDate = movie.CreateDate,
                     categoryName = category.CategoryName
                 }).ToList();
            dataGridView1.DataSource = values;
        }
    }
}

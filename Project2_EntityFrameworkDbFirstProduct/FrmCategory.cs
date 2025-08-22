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

namespace Project2_EntityFrameworkDbFirstProduct
{
    public partial class FrmCategory : Form
    {
        public FrmCategory()
        {
            InitializeComponent();
        }
        Db2Project20Entities db = new Db2Project20Entities();
        void CategoryList()
        {
            var values = db.Tbl_Category.ToList();
            txtCategoryId.DataSource = values;
        }
        private void btnList_Click(object sender, EventArgs e)
        {
            CategoryList();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            Tbl_Category category = new Tbl_Category();
            category.CategoryName = txtCategoryName.Text;
            db.Tbl_Category.Add(category);
            db.SaveChanges();
            CategoryList();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id=Convert.ToInt32(textBox1.Text);
            var values = db.Tbl_Category.Find(id);
            db.Tbl_Category.Remove(values);
            db.SaveChanges();
            CategoryList();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(textBox1.Text);
            var values= db.Tbl_Category.Find(id);
            values.CategoryName = txtCategoryName.Text;
            db.SaveChanges();
            CategoryList();
        }
    }
}

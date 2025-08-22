using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project2_EntityFrameworkDbFirstProduct
{
    public partial class FrmProduct : Form
    {
        public FrmProduct()
        {
            InitializeComponent();
        }
        Db2Project20Entities db = new Db2Project20Entities();
        void ProductList()
        {
            dataGridView1.DataSource = db.Tbl_Product.ToList(); ;
        }
        private void btnList_Click(object sender, EventArgs e)
        {
            ProductList();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            Tbl_Product product = new Tbl_Product();
            product.ProductName = txtProductName.Text;
            product.ProductStock = Convert.ToInt32(txtProductStock.Text);
            product.ProductPrice = Convert.ToDecimal(txtProductPrice.Text);
            product.CategoryId= Convert.ToInt32(cmbProductCategory.SelectedValue.ToString());
            db.Tbl_Product.Add(product);
            db.SaveChanges();
            ProductList();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var values=db.Tbl_Product.Find(Convert.ToInt32(txtProductId.Text));
            db.Tbl_Product.Remove(values);
            db.SaveChanges();
            ProductList();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            var values=db.Tbl_Product.Find(Convert.ToInt32(txtProductId.Text));
            values.ProductName = txtProductName.Text;
            values.ProductStock = Convert.ToInt32(txtProductStock.Text);
            values.ProductPrice = Convert.ToDecimal(txtProductPrice.Text);
            values.CategoryId = Convert.ToInt32(cmbProductCategory.SelectedValue.ToString());
            db.SaveChanges();
            ProductList();
        }

        private void FrmProduct_Load(object sender, EventArgs e)
        {
            var values=db.Tbl_Category.ToList();
            cmbProductCategory.DisplayMember = "CategoryName";
            cmbProductCategory.ValueMember = "CategoryId";
            cmbProductCategory.DataSource = values;
        }

        private void btnProductListWithCategory_Click(object sender, EventArgs e)
        {
            var values = db.Tbl_Product.Join(
                db.Tbl_Category,
                product => product.CategoryId,
                category => category.CategoryId,
                (product, category) => new
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    ProductPrice = product.ProductPrice,
                    ProductStock = product.ProductStock,
                    CategoryId = category.CategoryId,
                    CategoryName = category.CategoryName
                }).ToList();
            dataGridView1.DataSource = values;
            //var values= (from x in db.Tbl_Product
            //             join y in db.Tbl_Category on x.CategoryId equals y.CategoryId
            //             select new
            //             {
            //                 x.ProductId,
            //                 x.ProductName,
            //                 x.ProductStock,
            //                 x.ProductPrice,
            //                 CategoryName = y.CategoryName
            //             }).ToList();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            var values =db.Tbl_Product.Where(x=>x.ProductName==txtProductName.Text).ToList();
            if (values.Count > 0)
            {
                dataGridView1.DataSource = values;
            }
            else
            {
                MessageBox.Show("No product found with this name.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dataGridView1.DataSource = null;
            }
        }
    }
}

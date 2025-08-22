using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project3_EntityFrameworkStatistics
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        Db3Project20Entities db = new Db3Project20Entities();
        private void Form1_Load(object sender, EventArgs e)
        {
            //Toplam kategori sayısı
            int categoryCount=db.TblCategories.Count();
            lblCategoryCount.Text = categoryCount.ToString();

            //toplam ürün sayısı
            int productCount=db.TblProducts.Count();
            lblProductCount.Text=productCount.ToString();

            //Toplam müşteri sayısı
            int customerCount = db.TblCustomers.Count();
            lblCustomerCount.Text = customerCount.ToString();

            //toplam sipariş sayısı
            int orderCount = db.TblOrders.Count();
            lblOrderCount.Text = orderCount.ToString();

            //Toplam Stok Sayısı
            var totalProductStock = db.TblProducts.Sum(x => x.ProductStock);
            lblProductTotalStock.Text= totalProductStock.ToString();

            //ORtalama Ürün Fiyatı
            var averageProductPrice = db.TblProducts.Average(x => x.ProductPrice);
            lblAverageProductCount.Text = averageProductPrice.ToString()+"Tl";

            //Toplam meyve Stoğu
            var totalFruitStock = db.TblProducts.Where(x => x.TblCategory.CategoryName == "Meyve").Sum(x => x.ProductStock);
            lblProductTotalFruitStock.Text = totalFruitStock.ToString();

            //Gazoz isimli ürünün toplam işlem hacmi
            /*var totalPriceProductNameIsGazozStock=db.TblProducts.Where(x=> x.ProductName == "Gazoz").
                Select(y=>y.ProductStock).FirstOrDefault();
            var totalPriceProductNameIsGazozUnitPrice=db.TblProducts.Where(x=>x.ProductName=="Gazoz").
                Select(y => y.ProductPrice).FirstOrDefault();
            var totalPriceByProductNameIsGazoz = totalPriceProductNameIsGazozStock * totalPriceProductNameIsGazozUnitPrice;
            lblTotalPriceByProduct.Text = totalPriceByProductNameIsGazoz.ToString() + " TL";*/

            var totalPriceByProductNameIsGazoz = db.TblProducts
                .Where(x => x.ProductName == "Gazoz")
                .Sum(x => x.ProductPrice * x.ProductStock);
            lblProductGazozProcess.Text=totalPriceByProductNameIsGazoz.ToString() + " TL";

            //Stok sayısı 100'den az olan ürünler
            var lowStockProducts = db.TblProducts.Where(x => x.ProductStock < 100).ToList();
            lblProductHundredLittle.Text = lowStockProducts.Count.ToString();

            //Aktif olan ürünler

            var activeProducts = db.TblProducts.Where(z=>z.CategoryId==(db.TblCategories.Where(x => x.CategoryName == "Sebze").Select(y => y.CategoryId).FirstOrDefault()) &&z.ProductStatus== true).Sum(c=>c.ProductStock);
            lblProductActive.Text = activeProducts.ToString();

            /* var productStockCountByCategoryNameIsFruitAndStatusTrue= db.TblProducts
                 .Where(x => x.TblCategory.CategoryName == "Sebze" && x.ProductStatus == true)
                 .Sum(y=>y.ProductStock);
             lblProductActiveFruitStock.Text = productStockCountByCategoryNameIsFruitAndStatusTrue.ToString();*/

            //Türkiyeden yapılan sipariş sayısı Sql Query ile

            var orderCountFromTurkiye = db.Database.SqlQuery<int>
            ("select Count(*) from TblOrder where CustomerId in (select CustomerId from TblCustomer where CustomerCountry='Türkiye')").FirstOrDefault();
            lblOrderTurkey.Text = orderCountFromTurkiye.ToString();

            //Türkiyeden yapılan sipariş sayısı Linq ile (Ef)
            var turkishCustomerIds=db.TblCustomers.Where(x=>x.CustomerCountry=="Türkiye").
                Select(y=>y.CustomerId).ToList();
            var orderCountFromTurkiyeLinq = db.TblOrders.Where(x => turkishCustomerIds.Contains(x.CustomerId.Value)).Count();
            lblOrderTurkeyEf.Text = orderCountFromTurkiyeLinq.ToString();

            //Siparişler içinde kategorisi meyve olan ürünlerin toplam satış fiyatı
            var orderFruitTotalPrice =db.Database.SqlQuery<decimal>("select sum(o.TotalPrice)from TblOrder o join TblProduct p on o.ProductId=p.ProductId join TblCategory c on p.CategoryId=c.CategoryId where c.CategoryName='Meyve'").FirstOrDefault();
            lblOrderFruitTotalPrice.Text = orderFruitTotalPrice.ToString() + " TL";

            var orderFruitTotalPriceEf=(from o in db.TblOrders
                                        join p in db.TblProducts on o.ProductId equals p.ProductId
                                        join c in db.TblCategories on p.CategoryId equals c.CategoryId
                                        where c.CategoryName=="Meyve" select o.TotalPrice).Sum();
            lblOrderFruitTotalPriceEf.Text = orderFruitTotalPriceEf.ToString() + " TL";

            //Son eklenen ürün adı
            var lastProductNameAdd=db.TblProducts.OrderByDescending(x=>x.ProductId).Select(y => y.ProductName).FirstOrDefault();
            lblProductLastAdd.Text = lastProductNameAdd.ToString();

            //Son eklenen kategori adı
            var lastCategoryNameId=db.TblProducts.OrderByDescending(x => x.ProductId).Select(y => y.CategoryId).FirstOrDefault();
            var lastCategoryProductName = db.TblCategories.Where(x => x.CategoryId == lastCategoryNameId).Select(y => y.CategoryName).FirstOrDefault();
            lblLastCategoryProduct.Text = lastCategoryProductName.ToString();

            //Aktif Ürün sayısı
             var activeProductCount = db.TblProducts.Count(x => x.ProductStatus == true);
            lblProductActiveCount.Text = activeProductCount.ToString();

            //Toplam kola Stok Satışlarından kazanılan para
            var kolaTock=db.TblProducts.Where(z => z.ProductName == "Kola").Select(c => c.ProductStock).FirstOrDefault();
            var colaPrice=db.TblProducts.Where(x=>x.ProductName=="Kola").Select(y=>y.ProductPrice).FirstOrDefault();
            lblTotalColaaStock.Text = (kolaTock * colaPrice).ToString() + " TL";

            //Sistemde son sipariş veren müşteri adı
            var lastCustomerId = db.TblOrders.OrderByDescending(x => x.OrderId).Select(y => y.CustomerId).FirstOrDefault();
            var lastCustomerName = db.TblCustomers.Where(x => x.CustomerId == lastCustomerId).Select(y => y.CustomerName).FirstOrDefault();
            lblLastCustomerAdd.Text = lastCustomerName.ToString();

            //Ülke çeşitliliği sayısı
            var countryDiversityCount = db.TblCustomers.Select(x => x.CustomerCountry).Distinct().Count();
            lblCustomerCountryDifferent.Text = countryDiversityCount.ToString();
        }

        private void label27_Click(object sender, EventArgs e)
        {

        }
    }
}

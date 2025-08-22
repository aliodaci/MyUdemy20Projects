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

namespace Project18_DashboardSuperStoreDataset
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        SqlConnection context = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Db17Project20;Integrated Security=True");
        private void Form1_Load(object sender, EventArgs e)
        {
            #region Widgets
            //sqlcommand ile veritabanından verileri çekiyoruz
            context.Open();
            var command = new SqlCommand("select Count(*) from SuperStore", context);
            SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                lblProductCount.Text = reader[0].ToString();
            }
            context.Close();

            //2
            //sqlcommand ile superstore tablosundaki toplam şehir sayısını çekiyoruz
            context.Open();
            var command2 = new SqlCommand("select Count(Distinct State) from SuperStore", context);
            SqlDataReader reader2 = command2.ExecuteReader();
            while (reader2.Read())
            {
                lblCityCount.Text = reader2[0].ToString();
            }
            context.Close();

            //Türkiyedeki sipariş sayısını çekiyoruz
            context.Open();
            var command3 = new SqlCommand("select Count(*) from SuperStore where Country='Turkey'", context);
            SqlDataReader reader3 = command3.ExecuteReader();
            while (reader3.Read())
            {
                lblTurkeyOrder.Text = reader3[0].ToString();
            }
            context.Close();

            //Toplam sipariş adedi
                        context.Open();
            var command4 = new SqlCommand("select Sum(Quantity) from SuperStore", context);
            SqlDataReader reader4 = command4.ExecuteReader();
            while (reader4.Read())
            {
                lblOrderQuantity.Text = reader4[0].ToString();
            }
            context.Close();
            #endregion

            #region Charts
            //chart1 i dolduruyoruz
            context.Open();
            var command5 = new SqlCommand("select top(7) Country, Count(*) from superstore group by Country order by count(*) desc", context);
            SqlDataReader reader5 = command5.ExecuteReader();
            while (reader5.Read())
            {
                chart1.Series["Series1"].Points.AddXY(reader5[0], reader5[1]);
            }
            context.Close();

            //chart2 yi dolduruyoruz
            context.Open();
            var command6 = new SqlCommand("select top(3) Country, sum(Quantity) from superstore group by Country order by sum(Quantity) desc", context);
            SqlDataReader reader6 = command6.ExecuteReader();
            while (reader6.Read())
            {
                chart2.Series["Series1"].Points.AddXY(reader6[0], reader6[1]);
            }
            context.Close();

            //chart3 ü dolduruyoruz
            context.Open();
            var command7 = new SqlCommand("select Order_Priority, count(*) from superstore group by Order_Priority order by Order_Priority desc", context);
            SqlDataReader reader7 = command7.ExecuteReader();
            while (reader7.Read())
            {
                chart3.Series["Series1"].Points.AddXY(reader7[0], reader7[1]);
            }
            context.Close();

            #endregion
        }

        private void label14_Click(object sender, EventArgs e)
        {

        }
    }
}

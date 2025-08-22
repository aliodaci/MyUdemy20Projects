using Project9_MongoDbOrder.Entities;
using Project9_MongoDbOrder.Services;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Project9_MongoDbOrder
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            //
            // MongoDB veritabanına bağlanma ve veri ekleme işlemleri burada yapılacak.
            var order = new Entities.Order
            {
                OrderId = txtId.Text,
                CustomerName = txtCustomer.Text,
                District = txtDistrict.Text,
                City = txtCity.Text,
                TotalPrice = Convert.ToDecimal(txtTotalPrice.Text)
            };
            var orderOperation = new Services.OrderOperation();
            try
            {
                orderOperation.AddOrder(order);
                MessageBox.Show("Sipariş başarıyla eklendi.");
                btnList_Click(sender, e); // Listeyi güncelle
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Sipariş eklenirken hata oluştu: {ex.Message}");
            }
        }

        private void btnList_Click(object sender, EventArgs e)
        {
            // MongoDB veritabanından verileri listeleme işlemleri burada yapılacak.
            List<Order> orders = new List<Order>();
            var orderOperation = new Services.OrderOperation();
            try
            {
                orders = orderOperation.GetAllOrders();
                dataGridView1.DataSource = orders;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Siparişler alınırken hata oluştu: {ex.Message}");
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // MongoDB veritabanından veri silme işlemleri burada yapılacak.
            // Sipariş ID'sini dataGridView'den alarak silme işlemi yapacağız.
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var selectedRow = dataGridView1.SelectedRows[0];
                string orderId = selectedRow.Cells["OrderId"].Value.ToString();
                var orderOperation = new Services.OrderOperation();
                try
                {
                    orderOperation.DeleteOrder(orderId);
                    MessageBox.Show("Sipariş başarıyla silindi.");
                    btnList_Click(sender, e); // Listeyi güncelle
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Sipariş silinirken hata oluştu: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("Silinecek siparişi seçiniz.");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // MongoDB veritabanında güncelleme işlemleri burada yapılacak.
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var selectedRow = dataGridView1.SelectedRows[0];
                string orderId = selectedRow.Cells["OrderId"].Value.ToString();
                var order = new Entities.Order
                {
                    OrderId = orderId,
                    CustomerName = txtCustomer.Text,
                    District = txtDistrict.Text,
                    City = txtCity.Text,
                    TotalPrice = Convert.ToDecimal(txtTotalPrice.Text)
                };
                var orderOperation = new Services.OrderOperation();
                try
                {
                    orderOperation.UpdateOrder(order);
                    MessageBox.Show("Sipariş başarıyla güncellendi.");
                    btnList_Click(sender, e); // Listeyi güncelle
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Sipariş güncellenirken hata oluştu: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("Güncellenecek siparişi seçiniz.");
            }
        }

        private void btnGetById_Click(object sender, EventArgs e)
        {
            // MongoDB veritabanından ID'ye göre sipariş alma işlemleri burada yapılacak.
            string orderId = txtId.Text;

            var orderOperation = new Services.OrderOperation();
            try
            {
                var order = orderOperation.GetOrderById(orderId);
                if (order != null)
                {
                    txtCustomer.Text = order.CustomerName;
                    txtDistrict.Text = order.District;
                    txtCity.Text = order.City;
                    txtTotalPrice.Text = order.TotalPrice.ToString();
                }
                else
                {
                    MessageBox.Show("Sipariş bulunamadı.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Sipariş alınırken hata oluştu: {ex.Message}");
            }
        }

        private void btnSearchGet_Click(object sender, EventArgs e)
        {
            // MongoDB veritabanında arama işlemleri burada yapılacak.
            string searchTerm = txtId.Text;
            var orderOperation = new OrderOperation();
            try
            {
                Order orders = orderOperation.GetById(searchTerm);
                // Eğer arama kriterine uygun bir sipariş bulunursa, dataGridView1'e atama yapıyoruz.
                if (orders != null)
                 {
                    List<Order> orderList = new List<Order> { orders };
                    dataGridView1.DataSource = orderList;
                }
                else
                {
                    MessageBox.Show("Arama kriterine uygun sipariş bulunamadı.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Arama işlemi sırasında hata oluştu: {ex.Message}");
            }
        }
    }
}

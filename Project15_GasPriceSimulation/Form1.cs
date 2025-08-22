using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project15_GasPriceSimulation
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        double dieselPrice = 0;
        double petrolPrice = 0;
        double gas = 0;
        double gasAmount=0;
        double dieselAmount = 0;
        double lpgAmount = 0;
        double totalPrice;
        int count = 0;
        private void btnStart_Click(object sender, EventArgs e)
        {
            gasAmount = Convert.ToDouble(txtGas.Text);
            dieselAmount = Convert.ToDouble(txtGas.Text);
            lpgAmount=Convert.ToDouble(txtGas.Text);
            timer1.Start();
            timer1.Interval = 100; // Set timer interval to 1 second
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            
            this.Text = count.ToString();
            // Simulate gas price increase
            if (rdbGasolinePrice.Checked)
            {
                count++;
                if (count <= gasAmount)
                {
                    totalPrice += petrolPrice;
                    txtTotalPrice.Text = totalPrice.ToString() + "₺";
                }
                else
                {
                    txtTotalPrice.Text = totalPrice.ToString() + "₺";
                }

                progressBar1.Value += 3; // Increase progress bar value
                if (progressBar1.Value >= 100)
                {
                    
                    timer1.Stop();
                }
                
            }

            if (rdbDiesel.Checked)
            {
                count++;
                if (count<=dieselAmount)
                {
                    totalPrice += dieselPrice;
                    txtTotalPrice.Text = totalPrice.ToString() + " ₺";
                }
                else
                {
                    txtTotalPrice.Text = totalPrice.ToString() + " ₺";
                }
                progressBar1.Value += 3; // Increase progress bar value
                if (progressBar1.Value >= 99)
                {

                    timer1.Stop();
                }
            }

            if (rdbGas.Checked)
            {
                count++;
                if (count<=lpgAmount)
                {
                    totalPrice += gas;
                    txtDieselPrice.Text = totalPrice.ToString() + " ₺";
                }
                else
                {
                    txtTotalPrice.Text = totalPrice.ToString() + " ₺";
                }
                progressBar1.Value += 3; // Increase progress bar value
                if (progressBar1.Value >= 100)
                {

                    timer1.Stop();
                }
            }
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            //MessageBox.Show("Api Yakıt Verileri Alınıyor...");
           
            var client = new HttpClient();
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://akaryakit-fiyatlari.p.rapidapi.com/fuel/istanbul"),
                Headers =
                {
                    { "x-rapidapi-key", "5453058242msh5e8e654490d1b3fp13358fjsn2f3422a5238a" },
                    { "x-rapidapi-host", "akaryakit-fiyatlari.p.rapidapi.com" },
                },
            };
            using (var response = await client.SendAsync(request))
            {
                response.EnsureSuccessStatusCode();
                var body = await response.Content.ReadAsStringAsync();
                var json = JObject.Parse(body);
                var gasolineJsonValue= json["data"][16]["prices"][0]["benzin"];
                var dieselJsonValue= json["data"][16]["prices"][0]["motorin"];
                var lpgJsonValue= json["data"][16]["prices"][0]["lpg"];
                dieselPrice = Convert.ToDouble(dieselJsonValue);
                txtGasolinePrice.Text = gasolineJsonValue.ToString() + "₺";
                txtDieselPrice.Text = dieselJsonValue.ToString() + "₺";
                txtGasPrice.Text = lpgJsonValue.ToString() + "₺";

            }

            //txtDieselPrice.Text = dieselPrice.ToString()+"₺";
            //txtGasolinePrice.Text = petrolPrice.ToString()+"₺";
            //txtGasPrice.Text= gas.ToString()+"₺";


        }
    }
}

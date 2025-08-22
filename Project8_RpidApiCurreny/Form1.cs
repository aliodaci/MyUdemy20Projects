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

namespace Project8_RapidApiCurrency
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            #region Dollar For
            var client = new HttpClient();
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://currency-conversion-and-exchange-rates.p.rapidapi.com/convert?from=USD&to=TRY&amount=1"),
                Headers =
            {
                { "x-rapidapi-key", "5453058242msh5e8e654490d1b3fp13358fjsn2f3422a5238a" },
                { "x-rapidapi-host", "currency-conversion-and-exchange-rates.p.rapidapi.com" },
            },
            };
            using (var response = await client.SendAsync(request))
            {
                response.EnsureSuccessStatusCode();
                var body = await response.Content.ReadAsStringAsync();
                var data = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(body);
                if (data != null)
                {
                    lblUsd.Text = $"USD to TRY: {data.result}"; // Assuming 'result' contains the conversion rate
                }
                else
                {
                    lblUsd.Text = "No data available for USD to TRY.";
                }
            }
            #endregion

            #region For Euro

            var clientEuro = new HttpClient();
            var requestEuro = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://currency-conversion-and-exchange-rates.p.rapidapi.com/convert?from=EUR&to=TRY&amount=1"),
                Headers =
            {
                { "x-rapidapi-key", "5453058242msh5e8e654490d1b3fp13358fjsn2f3422a5238a" },
                { "x-rapidapi-host", "currency-conversion-and-exchange-rates.p.rapidapi.com" },
            },
            };
            using (var responseEuro = await clientEuro.SendAsync(requestEuro))
            {
                responseEuro.EnsureSuccessStatusCode();
                var bodyEuro = await responseEuro.Content.ReadAsStringAsync();
                //var dataEuro = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(bodyEuro);
                var json=JObject.Parse(bodyEuro);
                var dataEuro = json["result"].ToString(); // Assuming 'result' contains the conversion rate
                if (dataEuro != null)
                {
                    lblEuro.Text = $"EUR to TRY: {dataEuro}"; // Assuming 'result' contains the conversion rate
                }
                else
                {
                    lblEuro.Text = "No data available for EUR to TRY.";
                }
            }
            #endregion

            #region For Sterlin
            var clientSterlin = new HttpClient();
            var requestSterlin = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://currency-conversion-and-exchange-rates.p.rapidapi.com/convert?from=GBP&to=TRY&amount=1"),
                Headers =
            {
                { "x-rapidapi-key", "5453058242msh5e8e654490d1b3fp13358fjsn2f3422a5238a" },
                { "x-rapidapi-host", "currency-conversion-and-exchange-rates.p.rapidapi.com" },
            },
            };
            using (var responseSterlin = await clientSterlin.SendAsync(requestSterlin))
            {
                responseSterlin.EnsureSuccessStatusCode();
                var bodySterlin = await responseSterlin.Content.ReadAsStringAsync();
                var dataSterlin = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(bodySterlin);
                if (dataSterlin != null)
                {
                    lblSterlin.Text = $"GBP to TRY: {dataSterlin.result}"; // Assuming 'result' contains the conversion rate
                }
                else
                {
                    lblSterlin.Text = "No data available for GBP to TRY.";
                }
            }
            #endregion

            txtPayPrice.Text = "0.00"; // Initialize the payment price textbox
            txtPayPrice.Enabled = false; // Disable the payment price textbox
        }

        private void btnProccess_Click(object sender, EventArgs e)
        {
            // Check if the input is a valid number
            if (string.IsNullOrWhiteSpace(txtUnitTotal.Text))
            {
                MessageBox.Show("Lütfen bir miktar girin.");
                return;
            }
            if (decimal.TryParse(txtUnitTotal.Text, out decimal unitTotal) && unitTotal > 0)
            {
                decimal payPrice = 0;
                if (rdbUsd.Checked)
                {
                    payPrice = unitTotal * decimal.Parse(lblUsd.Text.Split(':')[1].Trim());
                }
                else if (rdbEuro.Checked)
                {
                    payPrice = unitTotal * decimal.Parse(lblEuro.Text.Split(':')[1].Trim());
                }
                else if (rdbSterlin.Checked)
                {
                    payPrice = unitTotal * decimal.Parse(lblSterlin.Text.Split(':')[1].Trim());
                }
                txtPayPrice.Text = payPrice.ToString("F2");
            }
            else
            {
                MessageBox.Show("Lütfen geçerli bir miktar girin.");
            }

            

        }
    }
}

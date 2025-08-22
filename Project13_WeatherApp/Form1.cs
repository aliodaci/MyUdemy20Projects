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

namespace Project13_WeatherApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            var client = new HttpClient();
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://open-weather13.p.rapidapi.com/city?city=istanbul&lang=EN"),
                Headers =
                {
                    { "x-rapidapi-key", "5453058242msh5e8e654490d1b3fp13358fjsn2f3422a5238a" },
                    { "x-rapidapi-host", "open-weather13.p.rapidapi.com" },
                },
            };
            using (var response = await client.SendAsync(request))
            {
                response.EnsureSuccessStatusCode();
                var body = await response.Content.ReadAsStringAsync();
                var json = JObject.Parse(body);
                var fahren = json["main"]["feels_like"].ToString();
                var temp = json["main"]["temp"].ToString();
                var winSpeed = json["wind"]["speed"].ToString();
                var humidity = json["main"]["humidity"].ToString();
                var city = json["name"].ToString();
                var icon = json["weather"][0]["icon"].ToString();
                var celcius = ((Convert.ToDouble(temp) - 32) * 5 / 9).ToString();

                labelCity.Text = city;

                lblFah.Text = fahren;
                labelCelcius.Text = temp;
                labelWind.Text = winSpeed;
                labelHumidity.Text = humidity;
                labelCelcius.Text = celcius;
            }
        }
    }
}

using Project12_JwtToken.JWT;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project12_JwtToken
{
    public partial class FrmEmployee : Form
    {
        public FrmEmployee()
        {
            InitializeComponent();
        }
        SqlConnection connection = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Db12Project20;Integrated Security=True");
        public string tokenGet;
        
        private void FrmEmployee_Load(object sender, EventArgs e)
        {
            TokenValidator tokenValidator = new TokenValidator();
            // Sql server bağlantısı ve verileri datagridview'a yükleme
            //eğer yetkisi varsa gösterilecek if(yetki)
            richTextBox1.Text = tokenGet;
            var principal = tokenValidator.ValidateJwtToken(tokenGet);
            if (principal != null)
            {
                string username = principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
                MessageBox.Show("Hoş geldiniz " + username);

                connection.Open();
                SqlDataAdapter dataAdapter = new SqlDataAdapter("SELECT * FROM TblEmployee", connection);
                DataTable dataTable = new DataTable();
                dataAdapter.Fill(dataTable);
                dataGridView1.DataSource = dataTable;
            }
            else
            {
                MessageBox.Show("Token geçersiz veya süresi dolmuş.");
            }
            //else
            //yetkisi yoksa mesaj gösterilecek yetkiniz yok
        }
    }
}

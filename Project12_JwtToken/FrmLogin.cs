using Project12_JwtToken.JWT;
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

namespace Project12_JwtToken
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Db12Project20;Integrated Security=True");
        
        
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            TokenGenerator tokenGenerator = new TokenGenerator();
            // Kullanıcı adı ve şifre kontrolü
            //sql bağlantısı aç ve kullanıcı adı ve şifreyi kontrol et
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM TblUser WHERE UserName=@username AND Password=@password", con);
                cmd.Parameters.AddWithValue("@username", txtUserName.Text);
                cmd.Parameters.AddWithValue("@password", txtPassword.Text);
                SqlDataReader dr = cmd.ExecuteReader();
                
                if (dr.Read())
                {
                    string token = tokenGenerator.GenerateToken2(txtUserName.Text);
                    // Token'ı kullanarak işlemler yapabilirsiniz
                    MessageBox.Show("Giriş başarılı! Token: " + token);
                    // Token'ı bir yere kaydedebilir veya kullanabilirsiniz
                    // Örneğin, token'ı bir label'a yazdırabilirsiniz
                    //lblToken.Text = "Token: " + token;
                    // Giriş başarılı, FrmEmployee formunu aç
                    FrmEmployee frmEmployee = new FrmEmployee();
                    frmEmployee.tokenGet = token; // Token'ı FrmEmployee formuna gönder
                    frmEmployee.Show();
                    this.Hide(); // Giriş formunu gizle
                }
                else
                {
                    MessageBox.Show("Kullanıcı adı veya şifre yanlış.");
                    txtUserName.Clear();
                    txtPassword.Clear();
                    txtUserName.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
    }
}

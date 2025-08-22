using Project12_JwtToken.JWT;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project12_JwtToken
{
    public partial class FrmTokenGenerator : Form
    {
        public FrmTokenGenerator()
        {
            InitializeComponent();
        }

        private void btnToken_Click(object sender, EventArgs e)
        {
            string username = txtUserName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string name = txtName.Text.Trim();
            string surname = txtLastName.Text.Trim();
            TokenGenerator tokenGenerator = new TokenGenerator();
            string token =tokenGenerator.GenerateToken(username,email,name,surname);
            richTextBox1.Text = token;
            richTextBox1.SelectionStart = 0;
            richTextBox1.SelectionLength = 0;
            richTextBox1.ScrollToCaret();
            MessageBox.Show("Token başarı");
        }
    }
}

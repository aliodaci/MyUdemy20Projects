using Project16_MailRegister.Context;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project16_MailRegister
{
    public partial class FrmMailConfirm : Form
    {
        public FrmMailConfirm()
        {
            InitializeComponent();
        }
        Db16Project20Entities db = new Db16Project20Entities();
        public string mail;
        private void brnConfirm_Click(object sender, EventArgs e)
        {
            // Doğrulama Kodu Kontrol
            var sorgu = db.TblUsers.Where(x => x.Email == txtMailAdress.Text).Select(y=>y.Confirmcode).FirstOrDefault();
            if (txtConfirmCode.Text==sorgu.ToString())
            {
                var guncelle = db.TblUsers.Where(x => x.Email == txtMailAdress.Text).FirstOrDefault();
                guncelle.IsConfirm = true;
                db.SaveChanges();
                MessageBox.Show("Hesabınız Doğrulandı.");
            }
            else
            {
                MessageBox.Show("Doğrulama Kodu Hatalı");
            }
        }

        private void FrmMailConfirm_Load(object sender, EventArgs e)
        {
            txtMailAdress.Text = mail;
        }
    }
}

using MailKit.Net.Smtp;
using MimeKit;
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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Db16Project20Entities db = new Db16Project20Entities();
        private void button1_Click(object sender, EventArgs e)
        {
            TblUser tblUser = new TblUser();

            tblUser.Username=txtName.Text;
            tblUser.Surname=txtSurname.Text;
            tblUser.Email=txtEmail.Text;
            tblUser.Password=txtPassword.Text;
            tblUser.Confirmcode=Guid.NewGuid().ToString().Substring(0,6);
            tblUser.IsConfirm=false;

            db.TblUsers.Add(tblUser);
            db.SaveChanges();
            MessageBox.Show("Kayıt Başarılı");

            #region Mail Gönderme
            MimeMessage mimeMessage = new MimeMessage();

            MailboxAddress mailboxAddressFrom = new MailboxAddress("Admin", "webdeveplower@gmail.com");
            mimeMessage.From.Add(mailboxAddressFrom);

            MailboxAddress mailboxAddressTo = new MailboxAddress("User", txtEmail.Text);
            mimeMessage.To.Add(mailboxAddressTo);
            mimeMessage.Subject = "Hesap Doğrulama";

            BodyBuilder bodyBuilder = new BodyBuilder();
            bodyBuilder.TextBody = "Hesabınızı Doğrulamak İçin Doğrulama Kodunuz : " + tblUser.Confirmcode;
            mimeMessage.Body = bodyBuilder.ToMessageBody();

            SmtpClient smtpClient = new SmtpClient();
            smtpClient.Connect("smtp.gmail.com", 587, false);
            smtpClient.Authenticate("webdeveplower@gmail.com", "dkfflwbhapulofgb");
            smtpClient.Send(mimeMessage);
            smtpClient.Disconnect(true);

            MessageBox.Show("Doğrulama Kodu Mail Adresinize Gönderilmiştir.");
            
            FrmMailConfirm frmMailConfirm = new FrmMailConfirm();
            frmMailConfirm.mail = txtEmail.Text;
            frmMailConfirm.ShowDialog();
            #endregion
        }
    }
}

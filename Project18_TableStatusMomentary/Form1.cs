using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project18_TableStatusMomentary
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Db19Project20Entities db = new Db19Project20Entities();
        private void Form1_Load(object sender, EventArgs e)
        {
            var val = db.TblTables.ToList();

            int buttonWidth = 100;
            int buttonHeight = 50;
            int padding = 10;
            int xOffset = padding;
            int yOffset = padding;

            for (int i = 0; i < val.Count; i++)
            {
                var val2 = db.TblTables.Find(i + 1);
                Button button=new Button();
                button.Text = val2.TableNumber.ToString();
                button.Size = new Size(buttonWidth, buttonHeight);
                button.Location = new Point(xOffset+(i%4)*(buttonWidth+padding),yOffset + (i / 4) * (buttonHeight + padding));
                button.BackColor = val2.Status == true ? Color.Red : Color.Lime;
                button.Tag = val2.TableId;
                button.Click += (s, args) =>
                {
                    int tableId = (int)((Button)s).Tag;
                    var table = db.TblTables.Find(tableId);
                    table.Status = true;
                    db.SaveChanges();
                    button.BackColor = Color.Red;
                    // Timer to reset status kullanıp durumu lime ve status fasle yapıyoruz.
                    Timer timer = new Timer();
                    timer.Interval = 2000; // 2 seconds
                    timer.Tick += (s2, args2) =>
                    {
                        table.Status = false;
                        db.SaveChanges();
                        button.BackColor = Color.Lime;
                        timer.Stop();
                        timer.Dispose();
                    };
                    timer.Start();

                    // End of button click event
                };
                this.Controls.Add(button);
            }
        }
    }
}

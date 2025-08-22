namespace Project8_RapidApiCurrency
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblUsd = new System.Windows.Forms.Label();
            this.lblEuro = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtUnitTotal = new System.Windows.Forms.TextBox();
            this.rdbUsd = new System.Windows.Forms.RadioButton();
            this.rdbEuro = new System.Windows.Forms.RadioButton();
            this.rdbSterlin = new System.Windows.Forms.RadioButton();
            this.btnProccess = new System.Windows.Forms.Button();
            this.txtPayPrice = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lblSterlin = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblUsd
            // 
            this.lblUsd.AutoSize = true;
            this.lblUsd.Location = new System.Drawing.Point(29, 13);
            this.lblUsd.Name = "lblUsd";
            this.lblUsd.Size = new System.Drawing.Size(44, 16);
            this.lblUsd.TabIndex = 0;
            this.lblUsd.Text = "label1";
            // 
            // lblEuro
            // 
            this.lblEuro.AutoSize = true;
            this.lblEuro.Location = new System.Drawing.Point(374, 13);
            this.lblEuro.Name = "lblEuro";
            this.lblEuro.Size = new System.Drawing.Size(44, 16);
            this.lblEuro.TabIndex = 2;
            this.lblEuro.Text = "label3";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(50, 163);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 16);
            this.label1.TabIndex = 4;
            this.label1.Text = "Birim Tutar";
            // 
            // txtUnitTotal
            // 
            this.txtUnitTotal.Location = new System.Drawing.Point(125, 160);
            this.txtUnitTotal.Name = "txtUnitTotal";
            this.txtUnitTotal.Size = new System.Drawing.Size(241, 22);
            this.txtUnitTotal.TabIndex = 5;
            // 
            // rdbUsd
            // 
            this.rdbUsd.AutoSize = true;
            this.rdbUsd.Location = new System.Drawing.Point(35, 110);
            this.rdbUsd.Name = "rdbUsd";
            this.rdbUsd.Size = new System.Drawing.Size(57, 20);
            this.rdbUsd.TabIndex = 6;
            this.rdbUsd.TabStop = true;
            this.rdbUsd.Text = "USD";
            this.rdbUsd.UseVisualStyleBackColor = true;
            // 
            // rdbEuro
            // 
            this.rdbEuro.AutoSize = true;
            this.rdbEuro.Location = new System.Drawing.Point(147, 110);
            this.rdbEuro.Name = "rdbEuro";
            this.rdbEuro.Size = new System.Drawing.Size(56, 20);
            this.rdbEuro.TabIndex = 7;
            this.rdbEuro.TabStop = true;
            this.rdbEuro.Text = "Euro";
            this.rdbEuro.UseVisualStyleBackColor = true;
            // 
            // rdbSterlin
            // 
            this.rdbSterlin.AutoSize = true;
            this.rdbSterlin.Location = new System.Drawing.Point(267, 110);
            this.rdbSterlin.Name = "rdbSterlin";
            this.rdbSterlin.Size = new System.Drawing.Size(65, 20);
            this.rdbSterlin.TabIndex = 8;
            this.rdbSterlin.TabStop = true;
            this.rdbSterlin.Text = "Sterlin";
            this.rdbSterlin.UseVisualStyleBackColor = true;
            // 
            // btnProccess
            // 
            this.btnProccess.Location = new System.Drawing.Point(159, 239);
            this.btnProccess.Name = "btnProccess";
            this.btnProccess.Size = new System.Drawing.Size(207, 33);
            this.btnProccess.TabIndex = 9;
            this.btnProccess.Text = "İşlem yap";
            this.btnProccess.UseVisualStyleBackColor = true;
            this.btnProccess.Click += new System.EventHandler(this.btnProccess_Click);
            // 
            // txtPayPrice
            // 
            this.txtPayPrice.Location = new System.Drawing.Point(125, 199);
            this.txtPayPrice.Name = "txtPayPrice";
            this.txtPayPrice.Size = new System.Drawing.Size(241, 22);
            this.txtPayPrice.TabIndex = 11;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(17, 204);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(104, 16);
            this.label2.TabIndex = 10;
            this.label2.Text = "Ödenecek Tutar";
            // 
            // lblSterlin
            // 
            this.lblSterlin.AutoSize = true;
            this.lblSterlin.Location = new System.Drawing.Point(32, 57);
            this.lblSterlin.Name = "lblSterlin";
            this.lblSterlin.Size = new System.Drawing.Size(44, 16);
            this.lblSterlin.TabIndex = 12;
            this.lblSterlin.Text = "label3";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1135, 458);
            this.Controls.Add(this.lblSterlin);
            this.Controls.Add(this.txtPayPrice);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnProccess);
            this.Controls.Add(this.rdbSterlin);
            this.Controls.Add(this.rdbEuro);
            this.Controls.Add(this.rdbUsd);
            this.Controls.Add(this.txtUnitTotal);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblEuro);
            this.Controls.Add(this.lblUsd);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblUsd;
        private System.Windows.Forms.Label lblEuro;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtUnitTotal;
        private System.Windows.Forms.RadioButton rdbUsd;
        private System.Windows.Forms.RadioButton rdbEuro;
        private System.Windows.Forms.RadioButton rdbSterlin;
        private System.Windows.Forms.Button btnProccess;
        private System.Windows.Forms.TextBox txtPayPrice;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblSterlin;
    }
}


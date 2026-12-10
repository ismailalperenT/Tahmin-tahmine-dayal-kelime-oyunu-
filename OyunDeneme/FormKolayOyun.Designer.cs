namespace OyunDeneme
{
    partial class FormKolayOyun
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
            this.btnGeri = new System.Windows.Forms.Button();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.pbAvatar = new System.Windows.Forms.PictureBox();
            this.lblKullaniciAdi = new System.Windows.Forms.Label();
            this.btnCikisYap = new System.Windows.Forms.Button();
            this.lblTahminIstegi = new System.Windows.Forms.Label();
            this.btnIpucuAl = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.flpTahminler = new System.Windows.Forms.FlowLayoutPanel();
            this.btnTahminEt = new System.Windows.Forms.Button();
            this.cmbTahmin = new System.Windows.Forms.ComboBox();
            this.btnBilgiAc = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pbAvatar)).BeginInit();
            this.SuspendLayout();
            // 
            // btnGeri
            // 
            this.btnGeri.Location = new System.Drawing.Point(12, 8);
            this.btnGeri.Name = "btnGeri";
            this.btnGeri.Size = new System.Drawing.Size(75, 38);
            this.btnGeri.TabIndex = 0;
            this.btnGeri.Text = "<--";
            this.btnGeri.UseVisualStyleBackColor = true;
            this.btnGeri.Click += new System.EventHandler(this.btnGeri_Click);
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Location = new System.Drawing.Point(389, 19);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(66, 16);
            this.lblBaslik.TabIndex = 1;
            this.lblBaslik.Text = "Tahmin@";
            // 
            // pbAvatar
            // 
            this.pbAvatar.Location = new System.Drawing.Point(693, 12);
            this.pbAvatar.Name = "pbAvatar";
            this.pbAvatar.Size = new System.Drawing.Size(50, 49);
            this.pbAvatar.TabIndex = 2;
            this.pbAvatar.TabStop = false;
            // 
            // lblKullaniciAdi
            // 
            this.lblKullaniciAdi.AutoSize = true;
            this.lblKullaniciAdi.Location = new System.Drawing.Point(783, 29);
            this.lblKullaniciAdi.Name = "lblKullaniciAdi";
            this.lblKullaniciAdi.Size = new System.Drawing.Size(42, 32);
            this.lblKullaniciAdi.TabIndex = 3;
            this.lblKullaniciAdi.Text = "Umut \r\nİsmail";
            // 
            // btnCikisYap
            // 
            this.btnCikisYap.Location = new System.Drawing.Point(933, 24);
            this.btnCikisYap.Name = "btnCikisYap";
            this.btnCikisYap.Size = new System.Drawing.Size(75, 37);
            this.btnCikisYap.TabIndex = 4;
            this.btnCikisYap.Text = "Çıkış Yap";
            this.btnCikisYap.UseVisualStyleBackColor = true;
            this.btnCikisYap.Click += new System.EventHandler(this.btnCikisYap_Click);
            // 
            // lblTahminIstegi
            // 
            this.lblTahminIstegi.AutoSize = true;
            this.lblTahminIstegi.Location = new System.Drawing.Point(181, 107);
            this.lblTahminIstegi.Name = "lblTahminIstegi";
            this.lblTahminIstegi.Size = new System.Drawing.Size(99, 16);
            this.lblTahminIstegi.TabIndex = 5;
            this.lblTahminIstegi.Text = "Bir SKH Seçiniz";
            // 
            // btnIpucuAl
            // 
            this.btnIpucuAl.Location = new System.Drawing.Point(12, 185);
            this.btnIpucuAl.Name = "btnIpucuAl";
            this.btnIpucuAl.Size = new System.Drawing.Size(140, 40);
            this.btnIpucuAl.TabIndex = 7;
            this.btnIpucuAl.Text = "Cevap";
            this.btnIpucuAl.UseVisualStyleBackColor = true;
            this.btnIpucuAl.Click += new System.EventHandler(this.btnIpucuAl_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(594, 107);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(34, 16);
            this.label1.TabIndex = 8;
            this.label1.Text = "SKH";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(667, 107);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 16);
            this.label3.TabIndex = 10;
            this.label3.Text = "Kategori";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(754, 107);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(40, 16);
            this.label4.TabIndex = 11;
            this.label4.Text = "Odak";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(818, 91);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(49, 32);
            this.label5.TabIndex = 12;
            this.label5.Text = "  G.O. \r\nODAĞI";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(902, 107);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(41, 16);
            this.label6.TabIndex = 13;
            this.label6.Text = "Bütçe";
            // 
            // flpTahminler
            // 
            this.flpTahminler.AutoScroll = true;
            this.flpTahminler.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpTahminler.Location = new System.Drawing.Point(509, 148);
            this.flpTahminler.Name = "flpTahminler";
            this.flpTahminler.Size = new System.Drawing.Size(499, 359);
            this.flpTahminler.TabIndex = 14;
            this.flpTahminler.WrapContents = false;
            // 
            // btnTahminEt
            // 
            this.btnTahminEt.Location = new System.Drawing.Point(245, 185);
            this.btnTahminEt.Name = "btnTahminEt";
            this.btnTahminEt.Size = new System.Drawing.Size(140, 40);
            this.btnTahminEt.TabIndex = 15;
            this.btnTahminEt.Text = "Tahmin Et";
            this.btnTahminEt.UseVisualStyleBackColor = true;
            this.btnTahminEt.Click += new System.EventHandler(this.btnTahminEt_Click);
            // 
            // cmbTahmin
            // 
            this.cmbTahmin.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbTahmin.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbTahmin.FormattingEnabled = true;
            this.cmbTahmin.Location = new System.Drawing.Point(12, 148);
            this.cmbTahmin.Name = "cmbTahmin";
            this.cmbTahmin.Size = new System.Drawing.Size(443, 24);
            this.cmbTahmin.TabIndex = 18;
            this.cmbTahmin.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cmbTahmin_KeyDown);
            // 
            // btnBilgiAc
            // 
            this.btnBilgiAc.Location = new System.Drawing.Point(12, 265);
            this.btnBilgiAc.Name = "btnBilgiAc";
            this.btnBilgiAc.Size = new System.Drawing.Size(140, 40);
            this.btnBilgiAc.TabIndex = 19;
            this.btnBilgiAc.Text = "Hedefler";
            this.btnBilgiAc.UseVisualStyleBackColor = true;
            this.btnBilgiAc.Click += new System.EventHandler(this.btnBilgiAc_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(528, 107);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(27, 16);
            this.label2.TabIndex = 20;
            this.label2.Text = "NO";
            // 
            // FormKolayOyun
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1034, 529);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnBilgiAc);
            this.Controls.Add(this.lblTahminIstegi);
            this.Controls.Add(this.cmbTahmin);
            this.Controls.Add(this.btnCikisYap);
            this.Controls.Add(this.btnIpucuAl);
            this.Controls.Add(this.lblKullaniciAdi);
            this.Controls.Add(this.btnTahminEt);
            this.Controls.Add(this.pbAvatar);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnGeri);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.flpTahminler);
            this.Controls.Add(this.label4);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormKolayOyun";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormOyun";
            this.Load += new System.EventHandler(this.FormOyun_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbAvatar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnGeri;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.PictureBox pbAvatar;
        private System.Windows.Forms.Label lblKullaniciAdi;
        private System.Windows.Forms.Button btnCikisYap;
        private System.Windows.Forms.Label lblTahminIstegi;
        private System.Windows.Forms.Button btnIpucuAl;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.FlowLayoutPanel flpTahminler;
        private System.Windows.Forms.Button btnTahminEt;
        private System.Windows.Forms.ComboBox cmbTahmin;
        private System.Windows.Forms.Button btnBilgiAc;
        private System.Windows.Forms.Label label2;
    }
}
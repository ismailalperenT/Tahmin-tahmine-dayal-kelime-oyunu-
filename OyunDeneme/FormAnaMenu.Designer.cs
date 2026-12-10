namespace OyunDeneme
{
    partial class FormAnaMenu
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
            this.lblBaslik = new System.Windows.Forms.Label();
            this.btnGirisYap = new System.Windows.Forms.Button();
            this.lnkNasılOynanır = new System.Windows.Forms.LinkLabel();
            this.lnkHakkimizda = new System.Windows.Forms.LinkLabel();
            this.lblKullaniciAdi = new System.Windows.Forms.Label();
            this.btnCikisYap = new System.Windows.Forms.Button();
            this.pbAvatar = new System.Windows.Forms.PictureBox();
            this.lnkBilgi = new System.Windows.Forms.LinkLabel();
            this.btnAdminPaneli = new System.Windows.Forms.Button();
            this.btnZorMod = new System.Windows.Forms.Button();
            this.btnKolayMod = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pbAvatar)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.Location = new System.Drawing.Point(308, 27);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(173, 39);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Tahmin@";
            // 
            // btnGirisYap
            // 
            this.btnGirisYap.Location = new System.Drawing.Point(769, 27);
            this.btnGirisYap.Name = "btnGirisYap";
            this.btnGirisYap.Size = new System.Drawing.Size(90, 41);
            this.btnGirisYap.TabIndex = 1;
            this.btnGirisYap.Text = "Giriş Yap";
            this.btnGirisYap.UseVisualStyleBackColor = true;
            this.btnGirisYap.Click += new System.EventHandler(this.btnGirisYap_Click);
            // 
            // lnkNasılOynanır
            // 
            this.lnkNasılOynanır.AutoSize = true;
            this.lnkNasılOynanır.Location = new System.Drawing.Point(340, 259);
            this.lnkNasılOynanır.Name = "lnkNasılOynanır";
            this.lnkNasılOynanır.Size = new System.Drawing.Size(94, 16);
            this.lnkNasılOynanır.TabIndex = 3;
            this.lnkNasılOynanır.TabStop = true;
            this.lnkNasılOynanır.Text = "Nasıl Oynanır?";
            this.lnkNasılOynanır.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkNasılOynanır_LinkClicked);
            // 
            // lnkHakkimizda
            // 
            this.lnkHakkimizda.AutoSize = true;
            this.lnkHakkimizda.Location = new System.Drawing.Point(340, 340);
            this.lnkHakkimizda.Name = "lnkHakkimizda";
            this.lnkHakkimizda.Size = new System.Drawing.Size(78, 16);
            this.lnkHakkimizda.TabIndex = 4;
            this.lnkHakkimizda.TabStop = true;
            this.lnkHakkimizda.Text = "Hakkımızda";
            this.lnkHakkimizda.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkHakkimizda_LinkClicked);
            // 
            // lblKullaniciAdi
            // 
            this.lblKullaniciAdi.AutoSize = true;
            this.lblKullaniciAdi.Location = new System.Drawing.Point(626, 39);
            this.lblKullaniciAdi.Name = "lblKullaniciAdi";
            this.lblKullaniciAdi.Size = new System.Drawing.Size(56, 16);
            this.lblKullaniciAdi.TabIndex = 5;
            this.lblKullaniciAdi.Text = "Kullanıcı";
            this.lblKullaniciAdi.Visible = false;
            this.lblKullaniciAdi.Click += new System.EventHandler(this.lblKullaniciAdi_Click);
            // 
            // btnCikisYap
            // 
            this.btnCikisYap.ForeColor = System.Drawing.Color.Red;
            this.btnCikisYap.Location = new System.Drawing.Point(769, 86);
            this.btnCikisYap.Name = "btnCikisYap";
            this.btnCikisYap.Size = new System.Drawing.Size(90, 40);
            this.btnCikisYap.TabIndex = 6;
            this.btnCikisYap.Text = "Çıkış Yap";
            this.btnCikisYap.UseVisualStyleBackColor = true;
            this.btnCikisYap.Click += new System.EventHandler(this.btnCikisYap_Click);
            // 
            // pbAvatar
            // 
            this.pbAvatar.Location = new System.Drawing.Point(543, 27);
            this.pbAvatar.Name = "pbAvatar";
            this.pbAvatar.Size = new System.Drawing.Size(59, 50);
            this.pbAvatar.TabIndex = 7;
            this.pbAvatar.TabStop = false;
            this.pbAvatar.Click += new System.EventHandler(this.pbAvatar_Click);
            // 
            // lnkBilgi
            // 
            this.lnkBilgi.AutoSize = true;
            this.lnkBilgi.Location = new System.Drawing.Point(340, 299);
            this.lnkBilgi.Name = "lnkBilgi";
            this.lnkBilgi.Size = new System.Drawing.Size(149, 16);
            this.lnkBilgi.TabIndex = 8;
            this.lnkBilgi.TabStop = true;
            this.lnkBilgi.Text = "Hedefler Hakkında Bilgi";
            this.lnkBilgi.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkBilgi_LinkClicked);
            // 
            // btnAdminPaneli
            // 
            this.btnAdminPaneli.Location = new System.Drawing.Point(769, 143);
            this.btnAdminPaneli.Name = "btnAdminPaneli";
            this.btnAdminPaneli.Size = new System.Drawing.Size(90, 78);
            this.btnAdminPaneli.TabIndex = 9;
            this.btnAdminPaneli.Text = "Admin Paneli";
            this.btnAdminPaneli.UseVisualStyleBackColor = true;
            this.btnAdminPaneli.Visible = false;
            this.btnAdminPaneli.Click += new System.EventHandler(this.btnAdminPaneli_Click);
            // 
            // btnZorMod
            // 
            this.btnZorMod.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnZorMod.Location = new System.Drawing.Point(446, 154);
            this.btnZorMod.Name = "btnZorMod";
            this.btnZorMod.Size = new System.Drawing.Size(140, 67);
            this.btnZorMod.TabIndex = 10;
            this.btnZorMod.Text = "Zor Mod \r\n(Numarasız)";
            this.btnZorMod.UseVisualStyleBackColor = true;
            this.btnZorMod.Click += new System.EventHandler(this.btnZorMod_Click);
            // 
            // btnKolayMod
            // 
            this.btnKolayMod.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKolayMod.Location = new System.Drawing.Point(254, 154);
            this.btnKolayMod.Name = "btnKolayMod";
            this.btnKolayMod.Size = new System.Drawing.Size(140, 67);
            this.btnKolayMod.TabIndex = 11;
            this.btnKolayMod.Text = "Kolay Mod \r\n(Numaralı)";
            this.btnKolayMod.UseVisualStyleBackColor = true;
            this.btnKolayMod.Click += new System.EventHandler(this.btnKolayMod_Click);
            // 
            // FormAnaMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(871, 450);
            this.Controls.Add(this.btnKolayMod);
            this.Controls.Add(this.btnZorMod);
            this.Controls.Add(this.btnAdminPaneli);
            this.Controls.Add(this.lnkBilgi);
            this.Controls.Add(this.pbAvatar);
            this.Controls.Add(this.btnCikisYap);
            this.Controls.Add(this.lblKullaniciAdi);
            this.Controls.Add(this.lnkHakkimizda);
            this.Controls.Add(this.lnkNasılOynanır);
            this.Controls.Add(this.btnGirisYap);
            this.Controls.Add(this.lblBaslik);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormAnaMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tahmin@ - Tahmine Dayalı Kelime Oyunu";
            this.Load += new System.EventHandler(this.FormAnaMenu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbAvatar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Button btnGirisYap;
        private System.Windows.Forms.LinkLabel lnkNasılOynanır;
        private System.Windows.Forms.LinkLabel lnkHakkimizda;
        private System.Windows.Forms.Label lblKullaniciAdi;
        private System.Windows.Forms.Button btnCikisYap;
        private System.Windows.Forms.PictureBox pbAvatar;
        private System.Windows.Forms.LinkLabel lnkBilgi;
        private System.Windows.Forms.Button btnAdminPaneli;
        private System.Windows.Forms.Button btnZorMod;
        private System.Windows.Forms.Button btnKolayMod;
    }
}
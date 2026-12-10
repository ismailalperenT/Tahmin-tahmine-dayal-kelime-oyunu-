namespace OyunDeneme
{
    partial class FormOyunBitti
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
            this.lblSonucBaslik = new System.Windows.Forms.Label();
            this.btnTekrarOyna = new System.Windows.Forms.Button();
            this.btnAnaMenuDon = new System.Windows.Forms.Button();
            this.pbAvatar = new System.Windows.Forms.PictureBox();
            this.lblTahminSayisi = new System.Windows.Forms.Label();
            this.lblDogruSKH = new System.Windows.Forms.Label();
            this.lblKullaniciAdi = new System.Windows.Forms.Label();
            this.btnCikisYap = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pbAvatar)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Location = new System.Drawing.Point(297, 9);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(66, 16);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Tahmin@";
            // 
            // lblSonucBaslik
            // 
            this.lblSonucBaslik.AutoSize = true;
            this.lblSonucBaslik.Location = new System.Drawing.Point(252, 82);
            this.lblSonucBaslik.Name = "lblSonucBaslik";
            this.lblSonucBaslik.Size = new System.Drawing.Size(95, 16);
            this.lblSonucBaslik.TabIndex = 1;
            this.lblSonucBaslik.Text = "Doğru Tahmin!";
            // 
            // btnTekrarOyna
            // 
            this.btnTekrarOyna.Location = new System.Drawing.Point(237, 340);
            this.btnTekrarOyna.Name = "btnTekrarOyna";
            this.btnTekrarOyna.Size = new System.Drawing.Size(126, 61);
            this.btnTekrarOyna.TabIndex = 2;
            this.btnTekrarOyna.Text = "Tekrar \r\nOyna";
            this.btnTekrarOyna.UseVisualStyleBackColor = true;
            this.btnTekrarOyna.Click += new System.EventHandler(this.btnTekrarOyna_Click);
            // 
            // btnAnaMenuDon
            // 
            this.btnAnaMenuDon.Location = new System.Drawing.Point(405, 340);
            this.btnAnaMenuDon.Name = "btnAnaMenuDon";
            this.btnAnaMenuDon.Size = new System.Drawing.Size(126, 63);
            this.btnAnaMenuDon.TabIndex = 8;
            this.btnAnaMenuDon.Text = "Ana \r\nMenü";
            this.btnAnaMenuDon.UseVisualStyleBackColor = true;
            this.btnAnaMenuDon.Click += new System.EventHandler(this.btnAnaMenu_Click);
            // 
            // pbAvatar
            // 
            this.pbAvatar.Location = new System.Drawing.Point(342, 138);
            this.pbAvatar.Name = "pbAvatar";
            this.pbAvatar.Size = new System.Drawing.Size(110, 79);
            this.pbAvatar.TabIndex = 4;
            this.pbAvatar.TabStop = false;
            // 
            // lblTahminSayisi
            // 
            this.lblTahminSayisi.AutoSize = true;
            this.lblTahminSayisi.Location = new System.Drawing.Point(261, 289);
            this.lblTahminSayisi.Name = "lblTahminSayisi";
            this.lblTahminSayisi.Size = new System.Drawing.Size(178, 16);
            this.lblTahminSayisi.TabIndex = 6;
            this.lblTahminSayisi.Text = "5. Denemede cevabı buldun!";
            // 
            // lblDogruSKH
            // 
            this.lblDogruSKH.Location = new System.Drawing.Point(297, 191);
            this.lblDogruSKH.Name = "lblDogruSKH";
            this.lblDogruSKH.Size = new System.Drawing.Size(181, 114);
            this.lblDogruSKH.TabIndex = 0;
            this.lblDogruSKH.Text = "Lorem Ipsum";
            this.lblDogruSKH.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblKullaniciAdi
            // 
            this.lblKullaniciAdi.AutoSize = true;
            this.lblKullaniciAdi.Location = new System.Drawing.Point(576, 18);
            this.lblKullaniciAdi.Name = "lblKullaniciAdi";
            this.lblKullaniciAdi.Size = new System.Drawing.Size(42, 32);
            this.lblKullaniciAdi.TabIndex = 5;
            this.lblKullaniciAdi.Text = "Umut\r\nİsmail";
            // 
            // btnCikisYap
            // 
            this.btnCikisYap.Location = new System.Drawing.Point(713, 18);
            this.btnCikisYap.Name = "btnCikisYap";
            this.btnCikisYap.Size = new System.Drawing.Size(75, 42);
            this.btnCikisYap.TabIndex = 7;
            this.btnCikisYap.Text = "Çıkış Yap";
            this.btnCikisYap.UseVisualStyleBackColor = true;
            this.btnCikisYap.Click += new System.EventHandler(this.btnAnaMenu_Click);
            // 
            // FormOyunBitti
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnAnaMenuDon);
            this.Controls.Add(this.pbAvatar);
            this.Controls.Add(this.btnCikisYap);
            this.Controls.Add(this.lblTahminSayisi);
            this.Controls.Add(this.lblKullaniciAdi);
            this.Controls.Add(this.lblSonucBaslik);
            this.Controls.Add(this.lblDogruSKH);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.btnTekrarOyna);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormOyunBitti";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormOyunBitti";
            ((System.ComponentModel.ISupportInitialize)(this.pbAvatar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblSonucBaslik;
        private System.Windows.Forms.Button btnTekrarOyna;
        private System.Windows.Forms.Label lblDogruSKH;
        private System.Windows.Forms.PictureBox pbAvatar;
        private System.Windows.Forms.Label lblKullaniciAdi;
        private System.Windows.Forms.Label lblTahminSayisi;
        private System.Windows.Forms.Button btnCikisYap;
        private System.Windows.Forms.Button btnAnaMenuDon;
    }
}
namespace OyunDeneme
{
    partial class FormNasilOynanir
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormNasilOynanir));
            this.btnGeri = new System.Windows.Forms.Button();
            this.lblKullaniciAdi = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblDenemeSayisi = new System.Windows.Forms.Label();
            this.lblSonucBaslik = new System.Windows.Forms.Label();
            this.btnTekrarOyna = new System.Windows.Forms.Button();
            this.lblDogruSKH = new System.Windows.Forms.Label();
            this.btnCikisYap = new System.Windows.Forms.Button();
            this.grpSonucOrnegi = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.grpSonucOrnegi.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnGeri
            // 
            this.btnGeri.Location = new System.Drawing.Point(12, 12);
            this.btnGeri.Name = "btnGeri";
            this.btnGeri.Size = new System.Drawing.Size(75, 39);
            this.btnGeri.TabIndex = 0;
            this.btnGeri.Text = "<--";
            this.btnGeri.UseVisualStyleBackColor = true;
            this.btnGeri.Click += new System.EventHandler(this.btnGeri_Click);
            // 
            // lblKullaniciAdi
            // 
            this.lblKullaniciAdi.AutoSize = true;
            this.lblKullaniciAdi.Location = new System.Drawing.Point(550, 19);
            this.lblKullaniciAdi.Name = "lblKullaniciAdi";
            this.lblKullaniciAdi.Size = new System.Drawing.Size(42, 32);
            this.lblKullaniciAdi.TabIndex = 1;
            this.lblKullaniciAdi.Text = "Umut\r\nİsmail";
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Location = new System.Drawing.Point(308, 27);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(66, 16);
            this.lblBaslik.TabIndex = 2;
            this.lblBaslik.Text = "Tahmin@";
            // 
            // lblDenemeSayisi
            // 
            this.lblDenemeSayisi.AutoSize = true;
            this.lblDenemeSayisi.Location = new System.Drawing.Point(6, 127);
            this.lblDenemeSayisi.Name = "lblDenemeSayisi";
            this.lblDenemeSayisi.Size = new System.Drawing.Size(178, 16);
            this.lblDenemeSayisi.TabIndex = 6;
            this.lblDenemeSayisi.Text = "5. Denemede cevabı buldun!";
            // 
            // lblSonucBaslik
            // 
            this.lblSonucBaslik.AutoSize = true;
            this.lblSonucBaslik.Location = new System.Drawing.Point(59, 18);
            this.lblSonucBaslik.Name = "lblSonucBaslik";
            this.lblSonucBaslik.Size = new System.Drawing.Size(95, 16);
            this.lblSonucBaslik.TabIndex = 1;
            this.lblSonucBaslik.Text = "Doğru Tahmin!";
            // 
            // btnTekrarOyna
            // 
            this.btnTekrarOyna.Location = new System.Drawing.Point(58, 160);
            this.btnTekrarOyna.Name = "btnTekrarOyna";
            this.btnTekrarOyna.Size = new System.Drawing.Size(96, 23);
            this.btnTekrarOyna.TabIndex = 2;
            this.btnTekrarOyna.Text = "Tekrar Oyna";
            this.btnTekrarOyna.UseVisualStyleBackColor = true;
            // 
            // lblDogruSKH
            // 
            this.lblDogruSKH.AutoSize = true;
            this.lblDogruSKH.Location = new System.Drawing.Point(59, 58);
            this.lblDogruSKH.Name = "lblDogruSKH";
            this.lblDogruSKH.Size = new System.Drawing.Size(84, 16);
            this.lblDogruSKH.TabIndex = 0;
            this.lblDogruSKH.Text = "Lorem Ipsum";
            // 
            // btnCikisYap
            // 
            this.btnCikisYap.Location = new System.Drawing.Point(713, 12);
            this.btnCikisYap.Name = "btnCikisYap";
            this.btnCikisYap.Size = new System.Drawing.Size(75, 39);
            this.btnCikisYap.TabIndex = 12;
            this.btnCikisYap.Text = "Çıkış Yap";
            this.btnCikisYap.UseVisualStyleBackColor = true;
            this.btnCikisYap.Click += new System.EventHandler(this.btnCikisYap_Click);
            // 
            // grpSonucOrnegi
            // 
            this.grpSonucOrnegi.Controls.Add(this.lblSonucBaslik);
            this.grpSonucOrnegi.Controls.Add(this.lblDenemeSayisi);
            this.grpSonucOrnegi.Controls.Add(this.btnTekrarOyna);
            this.grpSonucOrnegi.Controls.Add(this.lblDogruSKH);
            this.grpSonucOrnegi.Location = new System.Drawing.Point(575, 165);
            this.grpSonucOrnegi.Name = "grpSonucOrnegi";
            this.grpSonucOrnegi.Size = new System.Drawing.Size(189, 206);
            this.grpSonucOrnegi.TabIndex = 11;
            this.grpSonucOrnegi.TabStop = false;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(33, 123);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(399, 326);
            this.label1.TabIndex = 13;
            this.label1.Text = resources.GetString("label1.Text");
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(581, 146);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(113, 16);
            this.label2.TabIndex = 15;
            this.label2.Text = "Oyun Sonu Ekranı";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(94, 91);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(87, 16);
            this.label3.TabIndex = 16;
            this.label3.Text = "Nasıl Oynanır";
            // 
            // FormNasilOynanir
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoValidate = System.Windows.Forms.AutoValidate.EnablePreventFocusChange;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCikisYap);
            this.Controls.Add(this.grpSonucOrnegi);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.lblKullaniciAdi);
            this.Controls.Add(this.btnGeri);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormNasilOynanir";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.FormNasilOynanir_Load);
            this.grpSonucOrnegi.ResumeLayout(false);
            this.grpSonucOrnegi.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnGeri;
        private System.Windows.Forms.Label lblKullaniciAdi;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblDenemeSayisi;
        private System.Windows.Forms.Label lblSonucBaslik;
        private System.Windows.Forms.Button btnTekrarOyna;
        private System.Windows.Forms.Label lblDogruSKH;
        private System.Windows.Forms.Button btnCikisYap;
        private System.Windows.Forms.GroupBox grpSonucOrnegi;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}
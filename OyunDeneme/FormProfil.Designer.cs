namespace OyunDeneme
{
    partial class FormProfil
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
            this.btnAnaSayfa = new System.Windows.Forms.Button();
            this.pbAvatar = new System.Windows.Forms.PictureBox();
            this.lblKullaniciAdi = new System.Windows.Forms.Label();
            this.lblGecmisOyunlar = new System.Windows.Forms.Label();
            this.lblOrtTahmin = new System.Windows.Forms.Label();
            this.btnCikisYap = new System.Windows.Forms.Button();
            this.lblTahminEt = new System.Windows.Forms.Label();
            this.dgvRapor = new System.Windows.Forms.DataGridView();
            this.btnRaporla = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pbAvatar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRapor)).BeginInit();
            this.SuspendLayout();
            // 
            // btnGeri
            // 
            this.btnGeri.Location = new System.Drawing.Point(12, 12);
            this.btnGeri.Name = "btnGeri";
            this.btnGeri.Size = new System.Drawing.Size(75, 38);
            this.btnGeri.TabIndex = 1;
            this.btnGeri.Text = "<---";
            this.btnGeri.UseVisualStyleBackColor = true;
            this.btnGeri.Click += new System.EventHandler(this.btnGeri_Click);
            // 
            // btnAnaSayfa
            // 
            this.btnAnaSayfa.Location = new System.Drawing.Point(713, 12);
            this.btnAnaSayfa.Name = "btnAnaSayfa";
            this.btnAnaSayfa.Size = new System.Drawing.Size(75, 60);
            this.btnAnaSayfa.TabIndex = 2;
            this.btnAnaSayfa.Text = "Ana\r\nMenü\r\n";
            this.btnAnaSayfa.UseVisualStyleBackColor = true;
            this.btnAnaSayfa.Click += new System.EventHandler(this.btnAnaSayfa_Click);
            // 
            // pbAvatar
            // 
            this.pbAvatar.Location = new System.Drawing.Point(349, 96);
            this.pbAvatar.Name = "pbAvatar";
            this.pbAvatar.Size = new System.Drawing.Size(108, 96);
            this.pbAvatar.TabIndex = 3;
            this.pbAvatar.TabStop = false;
            this.pbAvatar.Click += new System.EventHandler(this.pbAvatar_Click);
            // 
            // lblKullaniciAdi
            // 
            this.lblKullaniciAdi.AutoSize = true;
            this.lblKullaniciAdi.Location = new System.Drawing.Point(356, 206);
            this.lblKullaniciAdi.Name = "lblKullaniciAdi";
            this.lblKullaniciAdi.Size = new System.Drawing.Size(42, 32);
            this.lblKullaniciAdi.TabIndex = 4;
            this.lblKullaniciAdi.Text = "Umut\r\nİsmail\r\n";
            // 
            // lblGecmisOyunlar
            // 
            this.lblGecmisOyunlar.AutoSize = true;
            this.lblGecmisOyunlar.ForeColor = System.Drawing.SystemColors.Highlight;
            this.lblGecmisOyunlar.Location = new System.Drawing.Point(319, 256);
            this.lblGecmisOyunlar.Name = "lblGecmisOyunlar";
            this.lblGecmisOyunlar.Size = new System.Drawing.Size(122, 16);
            this.lblGecmisOyunlar.TabIndex = 5;
            this.lblGecmisOyunlar.Text = "Geçmiş Oyunlar: 10";
            // 
            // lblOrtTahmin
            // 
            this.lblOrtTahmin.AutoSize = true;
            this.lblOrtTahmin.ForeColor = System.Drawing.SystemColors.Highlight;
            this.lblOrtTahmin.Location = new System.Drawing.Point(319, 306);
            this.lblOrtTahmin.Name = "lblOrtTahmin";
            this.lblOrtTahmin.Size = new System.Drawing.Size(163, 16);
            this.lblOrtTahmin.TabIndex = 6;
            this.lblOrtTahmin.Text = "Ortalama Tahmin Sayısı: 5";
            // 
            // btnCikisYap
            // 
            this.btnCikisYap.Location = new System.Drawing.Point(290, 363);
            this.btnCikisYap.Name = "btnCikisYap";
            this.btnCikisYap.Size = new System.Drawing.Size(84, 62);
            this.btnCikisYap.TabIndex = 7;
            this.btnCikisYap.Text = "Çıkış Yap";
            this.btnCikisYap.UseVisualStyleBackColor = true;
            this.btnCikisYap.Click += new System.EventHandler(this.btnCikisYap_Click);
            // 
            // lblTahminEt
            // 
            this.lblTahminEt.AutoSize = true;
            this.lblTahminEt.Location = new System.Drawing.Point(308, 27);
            this.lblTahminEt.Name = "lblTahminEt";
            this.lblTahminEt.Size = new System.Drawing.Size(66, 16);
            this.lblTahminEt.TabIndex = 8;
            this.lblTahminEt.Text = "Tahmin@";
            // 
            // dgvRapor
            // 
            this.dgvRapor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRapor.Location = new System.Drawing.Point(438, 368);
            this.dgvRapor.Name = "dgvRapor";
            this.dgvRapor.RowHeadersWidth = 51;
            this.dgvRapor.RowTemplate.Height = 24;
            this.dgvRapor.Size = new System.Drawing.Size(77, 45);
            this.dgvRapor.TabIndex = 9;
            // 
            // btnRaporla
            // 
            this.btnRaporla.Location = new System.Drawing.Point(438, 363);
            this.btnRaporla.Name = "btnRaporla";
            this.btnRaporla.Size = new System.Drawing.Size(91, 62);
            this.btnRaporla.TabIndex = 10;
            this.btnRaporla.Text = "Dışa \r\nAktar";
            this.btnRaporla.UseVisualStyleBackColor = true;
            this.btnRaporla.Click += new System.EventHandler(this.btnRaporla_Click);
            // 
            // FormProfil
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnRaporla);
            this.Controls.Add(this.dgvRapor);
            this.Controls.Add(this.lblTahminEt);
            this.Controls.Add(this.btnCikisYap);
            this.Controls.Add(this.lblOrtTahmin);
            this.Controls.Add(this.lblGecmisOyunlar);
            this.Controls.Add(this.lblKullaniciAdi);
            this.Controls.Add(this.pbAvatar);
            this.Controls.Add(this.btnAnaSayfa);
            this.Controls.Add(this.btnGeri);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormProfil";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormProfil";
            this.Load += new System.EventHandler(this.FormProfil_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbAvatar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRapor)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnGeri;
        private System.Windows.Forms.Button btnAnaSayfa;
        private System.Windows.Forms.PictureBox pbAvatar;
        private System.Windows.Forms.Label lblKullaniciAdi;
        private System.Windows.Forms.Label lblGecmisOyunlar;
        private System.Windows.Forms.Label lblOrtTahmin;
        private System.Windows.Forms.Button btnCikisYap;
        private System.Windows.Forms.Label lblTahminEt;
        private System.Windows.Forms.DataGridView dgvRapor;
        private System.Windows.Forms.Button btnRaporla;
    }
}
namespace OyunDeneme
{
    partial class FormKayit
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
            this.lblTahminEt = new System.Windows.Forms.Label();
            this.txtAdSoyad = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtMailKayit = new System.Windows.Forms.TextBox();
            this.txtSifreKayit = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtSifreDogrula = new System.Windows.Forms.TextBox();
            this.btnKayitOl = new System.Windows.Forms.Button();
            this.cmbGuvenlikSorusu = new System.Windows.Forms.ComboBox();
            this.txtGuvenlikCevabi = new System.Windows.Forms.TextBox();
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
            // lblTahminEt
            // 
            this.lblTahminEt.AutoSize = true;
            this.lblTahminEt.Location = new System.Drawing.Point(308, 27);
            this.lblTahminEt.Name = "lblTahminEt";
            this.lblTahminEt.Size = new System.Drawing.Size(66, 16);
            this.lblTahminEt.TabIndex = 1;
            this.lblTahminEt.Text = "Tahmin@";
            this.lblTahminEt.Click += new System.EventHandler(this.lblTahminEt_Click);
            // 
            // txtAdSoyad
            // 
            this.txtAdSoyad.Location = new System.Drawing.Point(360, 169);
            this.txtAdSoyad.Name = "txtAdSoyad";
            this.txtAdSoyad.Size = new System.Drawing.Size(100, 22);
            this.txtAdSoyad.TabIndex = 2;
            this.txtAdSoyad.TextChanged += new System.EventHandler(this.txtAdSoyad_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(259, 169);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 16);
            this.label1.TabIndex = 3;
            this.label1.Text = "Ad Soyad";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(294, 212);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(32, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "Mail";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // txtMailKayit
            // 
            this.txtMailKayit.Location = new System.Drawing.Point(360, 212);
            this.txtMailKayit.Name = "txtMailKayit";
            this.txtMailKayit.Size = new System.Drawing.Size(100, 22);
            this.txtMailKayit.TabIndex = 5;
            this.txtMailKayit.TextChanged += new System.EventHandler(this.txtMailKayit_TextChanged);
            // 
            // txtSifreKayit
            // 
            this.txtSifreKayit.Location = new System.Drawing.Point(360, 249);
            this.txtSifreKayit.Name = "txtSifreKayit";
            this.txtSifreKayit.PasswordChar = '*';
            this.txtSifreKayit.Size = new System.Drawing.Size(100, 22);
            this.txtSifreKayit.TabIndex = 6;
            this.txtSifreKayit.TextChanged += new System.EventHandler(this.txtSifreKayit_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(292, 249);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(34, 16);
            this.label3.TabIndex = 7;
            this.label3.Text = "Şifre";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(200, 295);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(95, 16);
            this.label4.TabIndex = 8;
            this.label4.Text = "Şifreyi Doğrula";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // txtSifreDogrula
            // 
            this.txtSifreDogrula.Location = new System.Drawing.Point(360, 289);
            this.txtSifreDogrula.Name = "txtSifreDogrula";
            this.txtSifreDogrula.PasswordChar = '*';
            this.txtSifreDogrula.Size = new System.Drawing.Size(100, 22);
            this.txtSifreDogrula.TabIndex = 9;
            this.txtSifreDogrula.TextChanged += new System.EventHandler(this.txtSifreDogrula_TextChanged);
            // 
            // btnKayitOl
            // 
            this.btnKayitOl.Location = new System.Drawing.Point(360, 375);
            this.btnKayitOl.Name = "btnKayitOl";
            this.btnKayitOl.Size = new System.Drawing.Size(100, 36);
            this.btnKayitOl.TabIndex = 10;
            this.btnKayitOl.Text = "Kayıt Ol";
            this.btnKayitOl.UseVisualStyleBackColor = true;
            this.btnKayitOl.Click += new System.EventHandler(this.btnKayitOl_Click);
            // 
            // cmbGuvenlikSorusu
            // 
            this.cmbGuvenlikSorusu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGuvenlikSorusu.FormattingEnabled = true;
            this.cmbGuvenlikSorusu.Items.AddRange(new object[] {
            "Güvenlik Sorusu Seçin",
            "En Sevdiğin Renk",
            "En Sevdiğin Film/Çizgi Film Karakteri",
            "En Sevdiğin Şarkı",
            "En Sevdiğin Hayvan"});
            this.cmbGuvenlikSorusu.Location = new System.Drawing.Point(12, 333);
            this.cmbGuvenlikSorusu.Name = "cmbGuvenlikSorusu";
            this.cmbGuvenlikSorusu.Size = new System.Drawing.Size(314, 24);
            this.cmbGuvenlikSorusu.TabIndex = 11;
            // 
            // txtGuvenlikCevabi
            // 
            this.txtGuvenlikCevabi.Location = new System.Drawing.Point(360, 333);
            this.txtGuvenlikCevabi.Name = "txtGuvenlikCevabi";
            this.txtGuvenlikCevabi.Size = new System.Drawing.Size(100, 22);
            this.txtGuvenlikCevabi.TabIndex = 12;
            // 
            // FormKayit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtGuvenlikCevabi);
            this.Controls.Add(this.cmbGuvenlikSorusu);
            this.Controls.Add(this.btnKayitOl);
            this.Controls.Add(this.txtSifreDogrula);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtSifreKayit);
            this.Controls.Add(this.txtMailKayit);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtAdSoyad);
            this.Controls.Add(this.lblTahminEt);
            this.Controls.Add(this.btnGeri);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormKayit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormKayit";
            this.Load += new System.EventHandler(this.FormKayit_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnGeri;
        private System.Windows.Forms.Label lblTahminEt;
        private System.Windows.Forms.TextBox txtAdSoyad;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtMailKayit;
        private System.Windows.Forms.TextBox txtSifreKayit;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtSifreDogrula;
        private System.Windows.Forms.Button btnKayitOl;
        private System.Windows.Forms.ComboBox cmbGuvenlikSorusu;
        private System.Windows.Forms.TextBox txtGuvenlikCevabi;
    }
}
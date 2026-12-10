namespace OyunDeneme
{
    partial class FormSifreYenile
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
            this.btnSifremiYenile = new System.Windows.Forms.Button();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.txtYeniSifre = new System.Windows.Forms.TextBox();
            this.txtSifreDogrula = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btnGeri
            // 
            this.btnGeri.Location = new System.Drawing.Point(3, 12);
            this.btnGeri.Name = "btnGeri";
            this.btnGeri.Size = new System.Drawing.Size(75, 23);
            this.btnGeri.TabIndex = 1;
            this.btnGeri.Text = "<--";
            this.btnGeri.UseVisualStyleBackColor = true;
            // 
            // btnSifremiYenile
            // 
            this.btnSifremiYenile.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.btnSifremiYenile.Location = new System.Drawing.Point(326, 275);
            this.btnSifremiYenile.Name = "btnSifremiYenile";
            this.btnSifremiYenile.Size = new System.Drawing.Size(100, 23);
            this.btnSifremiYenile.TabIndex = 2;
            this.btnSifremiYenile.Text = "Şifremi Yenile";
            this.btnSifremiYenile.UseVisualStyleBackColor = true;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Location = new System.Drawing.Point(308, 27);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(66, 16);
            this.lblBaslik.TabIndex = 3;
            this.lblBaslik.Text = "Tahmin@";
            // 
            // txtYeniSifre
            // 
            this.txtYeniSifre.Location = new System.Drawing.Point(326, 190);
            this.txtYeniSifre.Name = "txtYeniSifre";
            this.txtYeniSifre.Size = new System.Drawing.Size(100, 22);
            this.txtYeniSifre.TabIndex = 4;
            this.txtYeniSifre.Text = "Yeni Şifre";
            // 
            // txtSifreDogrula
            // 
            this.txtSifreDogrula.Location = new System.Drawing.Point(326, 231);
            this.txtSifreDogrula.Name = "txtSifreDogrula";
            this.txtSifreDogrula.Size = new System.Drawing.Size(100, 22);
            this.txtSifreDogrula.TabIndex = 5;
            this.txtSifreDogrula.Text = "Şifreyi Doğrula";
            // 
            // FormSifreYenile
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtSifreDogrula);
            this.Controls.Add(this.txtYeniSifre);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.btnSifremiYenile);
            this.Controls.Add(this.btnGeri);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormSifreYenile";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormSifreYenile";
            this.Load += new System.EventHandler(this.FormSifreYenile_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnGeri;
        private System.Windows.Forms.Button btnSifremiYenile;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.TextBox txtYeniSifre;
        private System.Windows.Forms.TextBox txtSifreDogrula;
    }
}
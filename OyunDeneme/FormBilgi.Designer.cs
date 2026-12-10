namespace OyunDeneme
{
    partial class FormBilgi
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
            this.dgvBilgi = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBilgi)).BeginInit();
            this.SuspendLayout();
            // 
            // btnGeri
            // 
            this.btnGeri.Location = new System.Drawing.Point(0, 12);
            this.btnGeri.Name = "btnGeri";
            this.btnGeri.Size = new System.Drawing.Size(57, 40);
            this.btnGeri.TabIndex = 1;
            this.btnGeri.Text = "<--";
            this.btnGeri.UseVisualStyleBackColor = true;
            this.btnGeri.Click += new System.EventHandler(this.btnGeri_Click);
            // 
            // dgvBilgi
            // 
            this.dgvBilgi.AllowUserToAddRows = false;
            this.dgvBilgi.AllowUserToDeleteRows = false;
            this.dgvBilgi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBilgi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBilgi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBilgi.Location = new System.Drawing.Point(0, 0);
            this.dgvBilgi.Name = "dgvBilgi";
            this.dgvBilgi.ReadOnly = true;
            this.dgvBilgi.RowHeadersWidth = 51;
            this.dgvBilgi.RowTemplate.Height = 24;
            this.dgvBilgi.Size = new System.Drawing.Size(688, 450);
            this.dgvBilgi.TabIndex = 0;
            this.dgvBilgi.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBilgi_CellContentClick);
            // 
            // FormBilgi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(688, 450);
            this.Controls.Add(this.btnGeri);
            this.Controls.Add(this.dgvBilgi);
            this.Name = "FormBilgi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormBilgi";
            ((System.ComponentModel.ISupportInitialize)(this.dgvBilgi)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnGeri;
        private System.Windows.Forms.DataGridView dgvBilgi;
    }
}
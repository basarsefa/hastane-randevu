namespace HastaneRandevu
{
    partial class FrmHastaDetay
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmHastaDetay));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.KisiselBilgiMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.BilgileriDuzenleMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.randevuİşlemleriToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.RandevuAlMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.RandevuIptalMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.CikisMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.btnRandevuAl = new System.Windows.Forms.Button();
            this.BtnRandevularım = new System.Windows.Forms.Button();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(858, 29);
            this.menuStrip1.TabIndex = 4;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuToolStripMenuItem
            // 
            this.menuToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.menuToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.KisiselBilgiMenu,
            this.BilgileriDuzenleMenu,
            this.randevuİşlemleriToolStripMenuItem,
            this.CikisMenu});
            this.menuToolStripMenuItem.Font = new System.Drawing.Font("Corbel", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.menuToolStripMenuItem.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.menuToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("menuToolStripMenuItem.Image")));
            this.menuToolStripMenuItem.Name = "menuToolStripMenuItem";
            this.menuToolStripMenuItem.Size = new System.Drawing.Size(84, 25);
            this.menuToolStripMenuItem.Text = "menu";
            // 
            // KisiselBilgiMenu
            // 
            this.KisiselBilgiMenu.Image = ((System.Drawing.Image)(resources.GetObject("KisiselBilgiMenu.Image")));
            this.KisiselBilgiMenu.Name = "KisiselBilgiMenu";
            this.KisiselBilgiMenu.Size = new System.Drawing.Size(224, 26);
            this.KisiselBilgiMenu.Text = "Kişisel Bilgilerim";
            this.KisiselBilgiMenu.Click += new System.EventHandler(this.KisiselBilgiMenu_Click);
            // 
            // BilgileriDuzenleMenu
            // 
            this.BilgileriDuzenleMenu.Image = ((System.Drawing.Image)(resources.GetObject("BilgileriDuzenleMenu.Image")));
            this.BilgileriDuzenleMenu.Name = "BilgileriDuzenleMenu";
            this.BilgileriDuzenleMenu.Size = new System.Drawing.Size(224, 26);
            this.BilgileriDuzenleMenu.Text = "Bilgileri Düzenle";
            this.BilgileriDuzenleMenu.Click += new System.EventHandler(this.BilgileriDuzenleMenu_Click);
            // 
            // randevuİşlemleriToolStripMenuItem
            // 
            this.randevuİşlemleriToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.RandevuAlMenu,
            this.RandevuIptalMenu});
            this.randevuİşlemleriToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("randevuİşlemleriToolStripMenuItem.Image")));
            this.randevuİşlemleriToolStripMenuItem.Name = "randevuİşlemleriToolStripMenuItem";
            this.randevuİşlemleriToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.randevuİşlemleriToolStripMenuItem.Text = "Randevu İşlemleri";
            // 
            // RandevuAlMenu
            // 
            this.RandevuAlMenu.Name = "RandevuAlMenu";
            this.RandevuAlMenu.Size = new System.Drawing.Size(189, 26);
            this.RandevuAlMenu.Text = "Randevu Al";
            this.RandevuAlMenu.Click += new System.EventHandler(this.RandevuAlMenu_Click);
            // 
            // RandevuIptalMenu
            // 
            this.RandevuIptalMenu.Name = "RandevuIptalMenu";
            this.RandevuIptalMenu.Size = new System.Drawing.Size(189, 26);
            this.RandevuIptalMenu.Text = "Randevu İptal";
            this.RandevuIptalMenu.Click += new System.EventHandler(this.RandevuIptalMenu_Click);
            // 
            // CikisMenu
            // 
            this.CikisMenu.Image = ((System.Drawing.Image)(resources.GetObject("CikisMenu.Image")));
            this.CikisMenu.Name = "CikisMenu";
            this.CikisMenu.Size = new System.Drawing.Size(224, 26);
            this.CikisMenu.Text = "Çıkış";
            this.CikisMenu.Click += new System.EventHandler(this.CikisMenu_Click);
            // 
            // btnRandevuAl
            // 
            this.btnRandevuAl.BackColor = System.Drawing.Color.Red;
            this.btnRandevuAl.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnRandevuAl.ForeColor = System.Drawing.SystemColors.Control;
            this.btnRandevuAl.Location = new System.Drawing.Point(12, 300);
            this.btnRandevuAl.Name = "btnRandevuAl";
            this.btnRandevuAl.Size = new System.Drawing.Size(287, 71);
            this.btnRandevuAl.TabIndex = 5;
            this.btnRandevuAl.Text = "Randevu Al";
            this.btnRandevuAl.UseVisualStyleBackColor = false;
            this.btnRandevuAl.Click += new System.EventHandler(this.btnRandevuAl_Click);
            // 
            // BtnRandevularım
            // 
            this.BtnRandevularım.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.BtnRandevularım.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnRandevularım.ForeColor = System.Drawing.SystemColors.Control;
            this.BtnRandevularım.Location = new System.Drawing.Point(12, 210);
            this.BtnRandevularım.Name = "BtnRandevularım";
            this.BtnRandevularım.Size = new System.Drawing.Size(287, 71);
            this.BtnRandevularım.TabIndex = 6;
            this.BtnRandevularım.Text = "Randevularım";
            this.BtnRandevularım.UseVisualStyleBackColor = false;
            this.BtnRandevularım.Click += new System.EventHandler(this.BtnRandevularım_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.HighlightText;
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.Location = new System.Drawing.Point(378, 71);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(431, 275);
            this.button1.TabIndex = 10;
            this.button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.SystemColors.HighlightText;
            this.button2.Image = ((System.Drawing.Image)(resources.GetObject("button2.Image")));
            this.button2.Location = new System.Drawing.Point(12, 47);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(290, 140);
            this.button2.TabIndex = 11;
            this.button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(407, 364);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 23);
            this.button3.TabIndex = 12;
            this.button3.Text = "button3";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // FrmHastaDetay
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(858, 427);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.BtnRandevularım);
            this.Controls.Add(this.btnRandevuAl);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FrmHastaDetay";
            this.Text = "FrmHastaDetay";
            this.Load += new System.EventHandler(this.FrmHastaDetay_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem KisiselBilgiMenu;
        private System.Windows.Forms.Button btnRandevuAl;
        private System.Windows.Forms.Button BtnRandevularım;
        private System.Windows.Forms.ToolStripMenuItem BilgileriDuzenleMenu;
        private System.Windows.Forms.ToolStripMenuItem randevuİşlemleriToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem RandevuAlMenu;
        private System.Windows.Forms.ToolStripMenuItem RandevuIptalMenu;
        private System.Windows.Forms.ToolStripMenuItem CikisMenu;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
    }
}
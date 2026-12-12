namespace UlduzToplama
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlUst = new System.Windows.Forms.Panel();
            this.btnBasla = new System.Windows.Forms.Button();
            this.lblXal = new System.Windows.Forms.Label();
            this.lblVaxt = new System.Windows.Forms.Label();
            this.pnlOyunSahəsi = new System.Windows.Forms.Panel();
            this.btnUlduz = new System.Windows.Forms.Button();
            this.timerVaxt = new System.Windows.Forms.Timer(this.components);
            this.timerUlduz = new System.Windows.Forms.Timer(this.components);
            this.pnlUst.SuspendLayout();
            this.pnlOyunSahəsi.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlUst
            // 
            this.pnlUst.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlUst.Controls.Add(this.btnBasla);
            this.pnlUst.Controls.Add(this.lblXal);
            this.pnlUst.Controls.Add(this.lblVaxt);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(1100, 70);
            this.pnlUst.TabIndex = 0;
            // 
            // btnBasla
            // 
            this.btnBasla.Location = new System.Drawing.Point(20, 15);
            this.btnBasla.Name = "btnBasla";
            this.btnBasla.Size = new System.Drawing.Size(150, 40);
            this.btnBasla.TabIndex = 0;
            this.btnBasla.Text = "Başla";
            this.btnBasla.UseVisualStyleBackColor = true;
            this.btnBasla.Click += new System.EventHandler(this.btnBasla_Click);
            // 
            // lblXal
            // 
            this.lblXal.AutoSize = true;
            this.lblXal.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblXal.Location = new System.Drawing.Point(270, 19);
            this.lblXal.Name = "lblXal";
            this.lblXal.Size = new System.Drawing.Size(92, 32);
            this.lblXal.TabIndex = 1;
            this.lblXal.Text = "Xal: 0";
            // 
            // lblVaxt
            // 
            this.lblVaxt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblVaxt.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblVaxt.Location = new System.Drawing.Point(900, 19);
            this.lblVaxt.Name = "lblVaxt";
            this.lblVaxt.Size = new System.Drawing.Size(170, 32);
            this.lblVaxt.TabIndex = 2;
            this.lblVaxt.Text = "Vaxt: 30";
            this.lblVaxt.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlOyunSahəsi
            // 
            this.pnlOyunSahəsi.Controls.Add(this.btnUlduz);
            this.pnlOyunSahəsi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOyunSahəsi.Location = new System.Drawing.Point(0, 70);
            this.pnlOyunSahəsi.Name = "pnlOyunSahəsi";
            this.pnlOyunSahəsi.Size = new System.Drawing.Size(1100, 630);
            this.pnlOyunSahəsi.TabIndex = 1;
            // 
            // btnUlduz
            // 
            this.btnUlduz.BackColor = System.Drawing.Color.LightGray;
            this.btnUlduz.FlatAppearance.BorderColor = System.Drawing.Color.DimGray;
            this.btnUlduz.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUlduz.Font = new System.Drawing.Font("Segoe UI Symbol", 22F, System.Drawing.FontStyle.Bold);
            this.btnUlduz.ForeColor = System.Drawing.Color.Gold;
            this.btnUlduz.Location = new System.Drawing.Point(500, 260);
            this.btnUlduz.Name = "btnUlduz";
            this.btnUlduz.Size = new System.Drawing.Size(50, 50);
            this.btnUlduz.TabIndex = 0;
            this.btnUlduz.Text = "★";
            this.btnUlduz.UseVisualStyleBackColor = false;
            this.btnUlduz.Visible = false;
            this.btnUlduz.Click += new System.EventHandler(this.btnUlduz_Click);
            // 
            // timerVaxt
            // 
            this.timerVaxt.Interval = 1000;
            this.timerVaxt.Tick += new System.EventHandler(this.timerVaxt_Tick);
            // 
            // timerUlduz
            // 
            this.timerUlduz.Interval = 800;
            this.timerUlduz.Tick += new System.EventHandler(this.timerUlduz_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Controls.Add(this.pnlOyunSahəsi);
            this.Controls.Add(this.pnlUst);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ulduz toplama";
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.pnlOyunSahəsi.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Button btnBasla;
        private System.Windows.Forms.Label lblXal;
        private System.Windows.Forms.Label lblVaxt;
        private System.Windows.Forms.Panel pnlOyunSahəsi;
        private System.Windows.Forms.Button btnUlduz;
        private System.Windows.Forms.Timer timerVaxt;
        private System.Windows.Forms.Timer timerUlduz;
    }
}

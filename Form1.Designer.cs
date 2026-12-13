namespace ulduztoplama
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlHeader = new Panel();
            lblVaxt = new Label();
            lblXal = new Label();
            btnBasla = new Button();
            pnlOyun = new Panel();
            btnUlduz = new Button();
            timerOyun = new System.Windows.Forms.Timer(components);
            timerVaxt = new System.Windows.Forms.Timer(components);
            pnlHeader.SuspendLayout();
            pnlOyun.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(lblVaxt);
            pnlHeader.Controls.Add(lblXal);
            pnlHeader.Controls.Add(btnBasla);
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(984, 90);
            pnlHeader.TabIndex = 0;
            // 
            // lblVaxt
            // 
            lblVaxt.AutoSize = true;
            lblVaxt.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVaxt.ForeColor = Color.Black;
            lblVaxt.Location = new Point(750, 25);
            lblVaxt.Name = "lblVaxt";
            lblVaxt.Size = new Size(131, 41);
            lblVaxt.TabIndex = 2;
            lblVaxt.Text = "Vaxt: 30";
            // 
            // lblXal
            // 
            lblXal.AutoSize = true;
            lblXal.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblXal.ForeColor = Color.Black;
            lblXal.Location = new Point(250, 25);
            lblXal.Name = "lblXal";
            lblXal.Size = new Size(96, 41);
            lblXal.TabIndex = 1;
            lblXal.Text = "Xal: 0";
            // 
            // btnBasla
            // 
            btnBasla.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBasla.Location = new Point(20, 15);
            btnBasla.Name = "btnBasla";
            btnBasla.Size = new Size(180, 60);
            btnBasla.TabIndex = 0;
            btnBasla.Text = "Başla";
            btnBasla.UseVisualStyleBackColor = true;
            btnBasla.Click += btnBasla_Click;
            // 
            // pnlOyun
            // 
            pnlOyun.Controls.Add(btnUlduz);
            pnlOyun.Location = new Point(0, 90);
            pnlOyun.Name = "pnlOyun";
            pnlOyun.Size = new Size(981, 563);
            pnlOyun.TabIndex = 1;
            // 
            // btnUlduz
            // 
            btnUlduz.FlatStyle = FlatStyle.Flat;
            btnUlduz.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            btnUlduz.ForeColor = Color.Yellow;
            btnUlduz.Location = new Point(450, 189);
            btnUlduz.Name = "btnUlduz";
            btnUlduz.Size = new Size(70, 70);
            btnUlduz.TabIndex = 0;
            btnUlduz.Text = "★";
            btnUlduz.UseVisualStyleBackColor = true;
            btnUlduz.Visible = false;
            btnUlduz.Click += btnUlduz_Click;
            // 
            // timerOyun
            // 
            timerOyun.Interval = 800;
            timerOyun.Tick += timerOyun_Tick;
            // 
            // timerVaxt
            // 
            timerVaxt.Interval = 1000;
            timerVaxt.Tick += timerVaxt_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 653);
            Controls.Add(pnlOyun);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ulduz toplama";
            Load += Form1_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlOyun.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblVaxt;
        private Label lblXal;
        private Button btnBasla;
        private Panel pnlOyun;
        private Button btnUlduz;
        private System.Windows.Forms.Timer timerOyun;
        private System.Windows.Forms.Timer timerVaxt;
    }
}

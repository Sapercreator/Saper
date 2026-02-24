namespace Login
{
    partial class Form1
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
            this.Label2 = new System.Windows.Forms.Label();
            this.Label1 = new System.Windows.Forms.Label();
            this.txtpas = new System.Windows.Forms.TextBox();
            this.txtlog = new System.Windows.Forms.TextBox();
            this.lblGo = new System.Windows.Forms.Label();
            this.lblReg = new System.Windows.Forms.Label();
            this.lblN = new System.Windows.Forms.Label();
            this.txtname = new System.Windows.Forms.TextBox();
            this.lblReg2 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblCheck = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.Location = new System.Drawing.Point(54, 89);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(45, 13);
            this.Label2.TabIndex = 8;
            this.Label2.Text = "Пароль";
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Location = new System.Drawing.Point(62, 51);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(38, 13);
            this.Label1.TabIndex = 7;
            this.Label1.Text = "Логин";
            // 
            // txtpas
            // 
            this.txtpas.Location = new System.Drawing.Point(109, 84);
            this.txtpas.Name = "txtpas";
            this.txtpas.Size = new System.Drawing.Size(100, 20);
            this.txtpas.TabIndex = 6;
            // 
            // txtlog
            // 
            this.txtlog.Location = new System.Drawing.Point(109, 46);
            this.txtlog.Name = "txtlog";
            this.txtlog.Size = new System.Drawing.Size(100, 20);
            this.txtlog.TabIndex = 5;
            // 
            // lblGo
            // 
            this.lblGo.AutoSize = true;
            this.lblGo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblGo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblGo.ForeColor = System.Drawing.Color.Blue;
            this.lblGo.Location = new System.Drawing.Point(42, 136);
            this.lblGo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblGo.Name = "lblGo";
            this.lblGo.Size = new System.Drawing.Size(37, 13);
            this.lblGo.TabIndex = 9;
            this.lblGo.Text = "Войти";
            this.lblGo.Click += new System.EventHandler(this.lblGo_Click);
            // 
            // lblReg
            // 
            this.lblReg.AutoSize = true;
            this.lblReg.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblReg.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblReg.ForeColor = System.Drawing.Color.Blue;
            this.lblReg.Location = new System.Drawing.Point(202, 136);
            this.lblReg.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblReg.Name = "lblReg";
            this.lblReg.Size = new System.Drawing.Size(113, 13);
            this.lblReg.TabIndex = 10;
            this.lblReg.Text = "Зарегистрироваться";
            this.lblReg.Click += new System.EventHandler(this.lblReg_Click);
            // 
            // lblN
            // 
            this.lblN.AutoSize = true;
            this.lblN.Location = new System.Drawing.Point(45, 15);
            this.lblN.Name = "lblN";
            this.lblN.Size = new System.Drawing.Size(57, 13);
            this.lblN.TabIndex = 12;
            this.lblN.Text = "Ваше имя";
            this.lblN.Visible = false;
            // 
            // txtname
            // 
            this.txtname.Location = new System.Drawing.Point(109, 11);
            this.txtname.Name = "txtname";
            this.txtname.Size = new System.Drawing.Size(100, 20);
            this.txtname.TabIndex = 11;
            this.txtname.Visible = false;
            // 
            // lblReg2
            // 
            this.lblReg2.AutoSize = true;
            this.lblReg2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblReg2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblReg2.ForeColor = System.Drawing.Color.Blue;
            this.lblReg2.Location = new System.Drawing.Point(137, 136);
            this.lblReg2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblReg2.Name = "lblReg2";
            this.lblReg2.Size = new System.Drawing.Size(61, 13);
            this.lblReg2.TabIndex = 13;
            this.lblReg2.Text = "Отправить";
            this.lblReg2.Visible = false;
            this.lblReg2.Click += new System.EventHandler(this.lblReg2_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::Saper.Properties.Resources.mina1;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.Location = new System.Drawing.Point(311, 11);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(40, 40);
            this.pictureBox1.TabIndex = 14;
            this.pictureBox1.TabStop = false;
            // 
            // lblCheck
            // 
            this.lblCheck.AutoSize = true;
            this.lblCheck.Location = new System.Drawing.Point(12, 206);
            this.lblCheck.Name = "lblCheck";
            this.lblCheck.Size = new System.Drawing.Size(0, 13);
            this.lblCheck.TabIndex = 15;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Saper.Properties.Resources.пнг;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(373, 228);
            this.Controls.Add(this.lblCheck);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblReg2);
            this.Controls.Add(this.lblN);
            this.Controls.Add(this.txtname);
            this.Controls.Add(this.lblReg);
            this.Controls.Add(this.lblGo);
            this.Controls.Add(this.Label2);
            this.Controls.Add(this.Label1);
            this.Controls.Add(this.txtpas);
            this.Controls.Add(this.txtlog);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Вход";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.TextBox txtpas;
        internal System.Windows.Forms.TextBox txtlog;
        private System.Windows.Forms.Label lblGo;
        private System.Windows.Forms.Label lblReg;
        internal System.Windows.Forms.Label lblN;
        internal System.Windows.Forms.TextBox txtname;
        private System.Windows.Forms.Label lblReg2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblCheck;
    }
}


namespace Saper
{
    partial class Saper1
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Saper1));
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnSTART = new System.Windows.Forms.Button();
            this.lbl_flazki = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.lbl_timer = new System.Windows.Forms.Label();
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.lbl_Pometka = new System.Windows.Forms.Label();
            this.Victory = new System.Windows.Forms.Label();
            this.Defeat = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(198, 30);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(400, 400);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // btnSTART
            // 
            this.btnSTART.Location = new System.Drawing.Point(45, 167);
            this.btnSTART.Name = "btnSTART";
            this.btnSTART.Size = new System.Drawing.Size(100, 122);
            this.btnSTART.TabIndex = 2;
            this.btnSTART.Text = "НАЧАТЬ\r\n(нажми на\r\nEnter)";
            this.btnSTART.UseVisualStyleBackColor = true;
            this.btnSTART.Click += new System.EventHandler(this.button1_Click);
            // 
            // lbl_flazki
            // 
            this.lbl_flazki.AutoSize = true;
            this.lbl_flazki.Location = new System.Drawing.Point(42, 90);
            this.lbl_flazki.Name = "lbl_flazki";
            this.lbl_flazki.Size = new System.Drawing.Size(35, 13);
            this.lbl_flazki.TabIndex = 4;
            this.lbl_flazki.Text = "label2";
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // lbl_timer
            // 
            this.lbl_timer.AutoSize = true;
            this.lbl_timer.Location = new System.Drawing.Point(45, 38);
            this.lbl_timer.Name = "lbl_timer";
            this.lbl_timer.Size = new System.Drawing.Size(35, 13);
            this.lbl_timer.TabIndex = 5;
            this.lbl_timer.Text = "label1";
            this.lbl_timer.Click += new System.EventHandler(this.lbl_timer_Click);
            // 
            // timer2
            // 
            this.timer2.Interval = 1000;
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
            // 
            // lbl_Pometka
            // 
            this.lbl_Pometka.AutoSize = true;
            this.lbl_Pometka.Location = new System.Drawing.Point(12, 323);
            this.lbl_Pometka.Name = "lbl_Pometka";
            this.lbl_Pometka.Size = new System.Drawing.Size(48, 13);
            this.lbl_Pometka.TabIndex = 6;
            this.lbl_Pometka.Text = "pometka";
            this.lbl_Pometka.Click += new System.EventHandler(this.lbl_Pometka_Click);
            // 
            // Victory
            // 
            this.Victory.AutoSize = true;
            this.Victory.Location = new System.Drawing.Point(24, 380);
            this.Victory.Name = "Victory";
            this.Victory.Size = new System.Drawing.Size(39, 13);
            this.Victory.TabIndex = 7;
            this.Victory.Text = "Victory";
            // 
            // Defeat
            // 
            this.Defeat.AutoSize = true;
            this.Defeat.Location = new System.Drawing.Point(24, 408);
            this.Defeat.Name = "Defeat";
            this.Defeat.Size = new System.Drawing.Size(39, 13);
            this.Defeat.TabIndex = 8;
            this.Defeat.Text = "Defeat";
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(569, 1);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 23);
            this.btnExit.TabIndex = 9;
            this.btnExit.Text = "Выйти";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // Saper1
            // 
            this.AcceptButton = this.btnSTART;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.AutoValidate = System.Windows.Forms.AutoValidate.Disable;
            this.ClientSize = new System.Drawing.Size(649, 442);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.Defeat);
            this.Controls.Add(this.Victory);
            this.Controls.Add(this.lbl_Pometka);
            this.Controls.Add(this.lbl_timer);
            this.Controls.Add(this.lbl_flazki);
            this.Controls.Add(this.btnSTART);
            this.Controls.Add(this.panel1);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Saper1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Сапёр";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnSTART;
        private System.Windows.Forms.Label lbl_flazki;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label lbl_timer;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.Label lbl_Pometka;
        private System.Windows.Forms.Label Victory;
        private System.Windows.Forms.Label Defeat;
        private System.Windows.Forms.Button btnExit;
    }
}


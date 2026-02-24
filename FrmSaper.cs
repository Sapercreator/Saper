using Login;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.LinkLabel;

namespace Saper
{
    public partial class Saper1 : Form
    {
        string namme;
        string loog;
        string paass;
        string user;
        int d;
        int v;
        int hi = 1;
        int mm = 0;
        Random rnd = new Random();
        int btns_left = 100;
        int timeSchet = 0;
        int mina_index = 0;
        int flazkov_left = 10;
        int wokrugMini = 0;
        int times = 000;
        List<int> nol = new List<int>();
        List<string> ochki;
        Font m = new Font("Arial", 6);
        int n = -1;
        public Saper1()
        {
            InitializeComponent();
        }

        private void restart_fone()
        {
            int mm = 0;
            panel1.Controls.Clear();
            n = -1;
            nol.Clear();
            int x = 0, y = 0;
            for (int i = 0; i <= 9; i++)
            {
                for (int k = 0; k <= 9; k++)
                {
                    Button btn = new Button();

                    btn.Width = panel1.Width / 10;
                    btn.Height = panel1.Height / 10;
                    btn.Name = n.ToString();
                    btn.Left = x;
                    btn.Font = m;
                    btn.BackgroundImageLayout = ImageLayout.Stretch;
                    x = x + btn.Width - 2;
                    btn.Top = y;
                    btn.FlatStyle = FlatStyle.Flat;


                    btn.MouseDown += new MouseEventHandler(btn_MouseDown);

                    panel1.Controls.Add(btn);



                }
                x = 0;
                y += 38;
            }

            btnSTART.Focus();
            for (int i = 0; i <= 99; i++)
            {
                nol.Add(0);
            }
            foreach (Button g in panel1.Controls)
            {
                n++;
                if (n < 10 || (n < 30 && n > 19) || (n > 39 && n < 50) || (n > 59 && n < 70) || (n > 79 && n < 90))
                {
                    if (n % 2 == 0)
                    {
                        g.BackColor = Color.MediumSeaGreen;
                    }
                    else
                    {
                        g.BackColor = Color.SeaGreen;
                    }
                }
                else
                {
                    if (n % 2 != 0)
                    {
                        g.BackColor = Color.MediumSeaGreen;
                    }
                    else
                    {
                        g.BackColor = Color.SeaGreen;
                    }
                }
                g.Enabled = false;
                g.BackgroundImage = null;
                g.Text = "";
            }
            flazkov_left = 10;
            lbl_flazki.Text = "Флажков осталось: " + flazkov_left.ToString();
            lbl_timer.Text = "Таймер: " + "00" + times;
            lbl_Pometka.Text = "Невозможно открыть\r\nячейку с флажком.\r\nСначала уберите флажок ПКМ.";
            lbl_flazki.Visible = true;
            lbl_timer.Visible = true;
            btns_left = 100;


        }

        private void restart()
        {
            for (int i = 0; i <= 99; i++)
            {
                nol.Add(0);
            }
            int r = 0;
            int menaem = 0;

            for (int i = 0; i < 10; i++)
            {
                do
                {
                    r = rnd.Next(0, 100);
                } while (nol[r] == 9);
                nol[r] = 9;

                if ((r / 10 != 0) && (r / 10 != 9) && (r % 10 > 0) && (r % 10 < 9))
                {
                    menaem = 1;
                    wokrugMini = nol[r + menaem];
                    nol[r + menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r + menaem] = 9; }


                    wokrugMini = nol[r - menaem];
                    nol[r - menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r - menaem] = 9; }

                    menaem = 9;
                    wokrugMini = nol[r + menaem];
                    nol[r + menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r + menaem] = 9; }

                    wokrugMini = nol[r - menaem];
                    nol[r - menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r - menaem] = 9; }

                    menaem = 10;
                    wokrugMini = nol[r - menaem];
                    nol[r - menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r - menaem] = 9; }

                    wokrugMini = nol[r + menaem];
                    nol[r + menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r + menaem] = 9; }
                    menaem = 11;
                    wokrugMini = nol[r + menaem];
                    nol[r + menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r + menaem] = 9; }

                    wokrugMini = nol[r - menaem];
                    nol[r - menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9)
                    { nol[r - menaem] = 9; }

                }
                else if (r == 0)
                {
                    menaem = 1;
                    wokrugMini = nol[r + menaem];
                    nol[r + menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r + menaem] = 9; }

                    menaem = 10;
                    wokrugMini = nol[r + menaem];
                    nol[r + menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r + menaem] = 9; }

                    menaem = 11;
                    wokrugMini = nol[r + menaem];
                    nol[r + menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r + menaem] = 9; }
                }
                else if (r == 9)
                {
                    menaem = 1;
                    wokrugMini = nol[r - menaem];
                    nol[r - menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r - menaem] = 9; }

                    menaem = 10;
                    wokrugMini = nol[r + menaem];
                    nol[r + menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r + menaem] = 9; }

                    menaem = 9;
                    wokrugMini = nol[r + menaem];
                    nol[r + menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r + menaem] = 9; }
                }
                else if (r == 90)
                {
                    menaem = 1;
                    wokrugMini = nol[r + menaem];
                    nol[r + menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r + menaem] = 9; }

                    menaem = 10;
                    wokrugMini = nol[r - menaem];
                    nol[r - menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r - menaem] = 9; }

                    menaem = 9;
                    wokrugMini = nol[r - menaem];
                    nol[r - menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r - menaem] = 9; }
                }
                else if (r == 99)
                {
                    menaem = 1;
                    wokrugMini = nol[r - menaem];
                    nol[r - menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r + menaem] = 9; }

                    menaem = 10;
                    wokrugMini = nol[r - menaem];
                    nol[r - menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r - menaem] = 9; }

                    menaem = 11;
                    wokrugMini = nol[r - menaem];
                    nol[r - menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r - menaem] = 9; }
                }
                else if (r > 0 && r < 9)
                {
                    menaem = 1;
                    wokrugMini = nol[r - menaem];
                    nol[r - menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r - menaem] = 9; }

                    wokrugMini = nol[r + menaem];
                    nol[r + menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r + menaem] = 9; }

                    menaem = 10;
                    wokrugMini = nol[r + menaem];
                    nol[r + menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r + menaem] = 9; }

                    menaem = 11;
                    wokrugMini = nol[r + menaem];
                    nol[r + menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r + menaem] = 9; }

                    menaem = 9;
                    wokrugMini = nol[r + menaem];
                    nol[r + menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r + menaem] = 9; }
                }
                else if (r % 10 == 9 && r > 9 && r < 90)
                {
                    menaem = 10;
                    wokrugMini = nol[r + menaem];
                    nol[r + menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r + menaem] = 9; }

                    wokrugMini = nol[r - menaem];
                    nol[r - menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r - menaem] = 9; }

                    menaem = 11;
                    wokrugMini = nol[r - menaem];
                    nol[r - menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r - menaem] = 9; }

                    menaem = 9;
                    wokrugMini = nol[r + menaem];
                    nol[r + menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r + menaem] = 9; }

                    menaem = 1;
                    wokrugMini = nol[r - menaem];
                    nol[r - menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r - menaem] = 9; }
                }
                else if (r > 90 && r < 99)
                {
                    menaem = 10;
                    wokrugMini = nol[r - menaem];
                    nol[r - menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r - menaem] = 9; }

                    menaem = 11;
                    wokrugMini = nol[r - menaem];
                    nol[r - menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r - menaem] = 9; }

                    menaem = 9;
                    wokrugMini = nol[r - menaem];
                    nol[r - menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r - menaem] = 9; }

                    menaem = 1;
                    wokrugMini = nol[r - menaem];
                    nol[r - menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r - menaem] = 9; }

                    wokrugMini = nol[r + menaem];
                    nol[r + menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r + menaem] = 9; }
                }
                else if (r % 10 == 0 && r > 0 && r < 90)
                {
                    menaem = 10;
                    wokrugMini = nol[r + menaem];
                    nol[r + menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r + menaem] = 9; }

                    wokrugMini = nol[r - menaem];
                    nol[r - menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r - menaem] = 9; }

                    menaem = 11;
                    wokrugMini = nol[r + menaem];
                    nol[r + menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r + menaem] = 9; }

                    menaem = 9;
                    wokrugMini = nol[r - menaem];
                    nol[r - menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r - menaem] = 9; }

                    menaem = 1;
                    wokrugMini = nol[r + menaem];
                    nol[r + menaem] = wokrugMini + 1;
                    if (wokrugMini + 1 > 9) { nol[r + menaem] = 9; }
                }

            }
            int mm = 0;
            foreach (Button g in panel1.Controls)
            {
                g.Tag = nol[mm].ToString();
                g.Enabled = true;
                mm++;

            }
        }
        private void btn_Click(object sender, EventArgs e)
        {
            Button bbb = (Button)sender;
        }
        private void Form1_Load(object sender, EventArgs e)
        {

            Form1 my = new Form1();
            DialogResult res = my.ShowDialog();
            this.Text += ", (" + my.nam + ")";
            user = my.nam;
            if ((my.bazaVic == null) && (my.bazaDef == null))
            {
                MessageBox.Show("Игра будет происходить без входа в аккаунт!\r\nДостижения не сохранятся", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Text = "Сапёр (без входа)";
            }
            else
            {
                v = int.Parse(my.bazaVic);
                d = int.Parse(my.bazaDef);

            }

            paass = my.passs;
            loog = my.logg;
            my.Dispose();

            lbl_timer.Visible = false;
            lbl_flazki.Visible = false;
            lbl_Pometka.Visible = false;
            btnSTART.Enabled = true;
            panel1.Controls.Clear();
            restart_fone();
            Defeat.Visible = false;
            Victory.Visible = false;
            Defeat.Text = d.ToString();
            Victory.Text = v.ToString();
            btnExit.Enabled = false;
            btnExit.Visible = false;


        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            restart();
            if (hi == 1)
            {
                hi = 0;
                MessageBox.Show("Сейчас Вы сыграете в игру 'Сапёр'!\r\nВаша задача открывать поле ЛКМ.\r\nЦифра ячейки означает, сколько вокруг неё мин.\r\nПКМ Вы можете поставить флажок.\r\nЕсли откроете все поля и не попадётесь на мину - Вы победите!\r\nНу а если нет, то ничего страшного. Всегда можно сыграть ещё раз!\r\nНаслаждайтесь игрой! Удачи!", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            timer1.Start();
            btnExit.Enabled = true;
            btnExit.Visible = true;
            btnSTART.Visible = false;
            btnSTART.Enabled = false;
        }
        private void btn_MouseDown(object sender, MouseEventArgs e)
        {
            int tag;
            Button bbb = (Button)sender;
            if (e.Button == MouseButtons.Left)
            {
                if (bbb.BackgroundImage == null)
                {
                    bbb.Text = bbb.Tag.ToString();
                    tag = int.Parse(bbb.Text.ToString());
                    if (int.Parse(bbb.Tag.ToString()) == 9)
                    {
                        bbb.BackColor = Color.Red;
                        bbb.Text = "";
                        bbb.BackgroundImage = Properties.Resources.mina;
                        int mm = 0;
                        foreach (Button g in panel1.Controls)
                        {
                            g.Tag = nol[mm].ToString();
                            g.Enabled = false;
                            mm++;

                        }
                        timer1.Stop();
                        foreach (Button bbbb in panel1.Controls)
                        {
                            if (int.Parse(bbbb.Tag.ToString()) == 9)
                            {
                                bbbb.BackgroundImage = null;
                                bbbb.BackgroundImage = Properties.Resources.mina;
                                bbbb.BackColor = Color.Red;
                            }
                        }

                        MessageBox.Show("Поражение!\r\nВремени ушло: " + times + " секунд;\r\nФлажков поставлено: " + (10 - flazkov_left) + ".\r\nУдачи в следующий раз!", "Defeat!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        lbl_Pometka.Visible = false;
                        btnSTART.Enabled = true;
                        btnSTART.Visible = true;
                        times = 000;
                        restart_fone();
                        flazkov_left = 10;
                        Defeat.Visible = true;
                        d++;
                        Defeat.Text = "Поражений: " + d;
                        zamena();
                    }
                    else if (int.Parse(bbb.Tag.ToString()) == 0)
                    {
                        bbb.BackColor = Color.Lavender;
                        btns_left--;
                        bbb.Enabled = false;
                    }
                    else
                    {
                        bbb.BackColor = Color.GreenYellow;
                        btns_left--;
                        bbb.Enabled = false;
                    }
                }
                else
                {
                    timer2.Start();
                    lbl_Pometka.Visible = true;
                }
                if (btns_left == 10)
                {
                    timer1.Stop();
                    MessageBox.Show("Победа!\r\nВремени ушло: " + times + " секунд;\r\nФлажков поставлено: " + (10 - flazkov_left) + ".\r\nЗдорово! Хочешь поиграть ещё раз?", "Victory");
                    lbl_Pometka.Visible = false;
                    btnSTART.Enabled = true;
                    btnSTART.Visible = true;

                    times = 000;
                    restart_fone();
                    Victory.Visible = true;
                    v++;
                    Victory.Text = "Побед: " + v;
                    zamena();
                }
            }

            if (e.Button == MouseButtons.Right)
            {


                if (bbb.BackgroundImage == null)
                {
                    if (flazkov_left <= 0) { MessageBox.Show("Флажков не осталось"); }
                    else
                    {
                        bbb.BackgroundImage = Properties.Resources.flag1;
                        flazkov_left--;
                        lbl_flazki.Text = "Флажков осталось: " + flazkov_left.ToString();
                    }
                }
                else
                {
                    bbb.BackgroundImage = null;
                    flazkov_left++;
                    lbl_flazki.Text = "Флажков осталось: " + flazkov_left.ToString();
                }



            }

        }
        private void zamena()
        {
            ochki = new List<string>();
            StreamReader sr = new StreamReader("baza.abc");
            string s;
            while ((s = sr.ReadLine()) != null)
            {
                ochki.Add(s);
            }
            sr.Close();
            sr.Dispose();



            for (int i = 0; i < ochki.Count; i++)
            {
                int p1 = ochki[i].IndexOf(" ");
                string blog = ochki[i].Substring(0, p1);

                if (blog == loog)
                {

                    string op = loog + " " + paass + " " + user + " " + v.ToString() + " " + d.ToString();
                    ochki[i] = op;
                }

            }

            FileStream ms = new FileStream("baza.abc", FileMode.Create);
            StreamWriter sw = new StreamWriter(ms);
            foreach (string str in ochki)
            {
                sw.WriteLine(str);
            }

            sw.Close();
            ms.Dispose();
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            times++;
            if (times < 10)
            {
                lbl_timer.Text = "Таймер: " + "00" + times;
            }
            else if (times < 100)
            {
                lbl_timer.Text = "Таймер: " + "0" + times;
            }
            else
            {
                lbl_timer.Text = "Таймер: " + times;
            }

        }

        private void lbl_timer_Click(object sender, EventArgs e)
        {

        }

        private void lbl_Pometka_Click(object sender, EventArgs e)
        {

        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            timeSchet++;
            if (timeSchet >= 5)
            {
                lbl_Pometka.Visible = false;
                timeSchet = 0;
                timer2.Stop();
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Application.Restart();
        }
    }
}
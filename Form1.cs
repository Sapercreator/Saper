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


namespace Login
{
    public partial class Form1 : Form
    {
        public string namee;
        public string passs;
        public string logg;
        List<string> BAZZZZZ = new List<string>();
        public string nam = "";
        public string bazaVic;
        public string bazaDef;


        public Form1()
        {
            InitializeComponent();
        }

        private void lblReg_Click(object sender, EventArgs e)
        {
            lblN.Visible = true;
            txtname.Visible = true;
            lblReg2.Visible = true;
            lblReg.Visible = false;

        }
        private void Readbaza()
        {
            BAZZZZZ = new List<string>();
            StreamReader sr = new StreamReader("baza.abc");
            string s;
            while ((s = sr.ReadLine()) != null)
            {
                BAZZZZZ.Add(s);

            }
            sr.Close();
            sr.Dispose();

        }
        private void lblReg2_Click(object sender, EventArgs e)
        {
            if (txtlog.Text != "" && txtname.Text != "" && txtpas.Text != "")
            {
                Readbaza();
                bool naideno = false;
                foreach (string aaa in BAZZZZZ)
                {
                    int num = aaa.IndexOf(" ");
                    if (num > -1)
                    {
                        string polzname = aaa.Substring(0, num);
                        if (polzname == txtlog.Text)
                        {
                            MessageBox.Show("Логин занят, введите другой!!");
                            naideno = true;
                            break;
                        }
                    }
                }

                if (!naideno)
                {
                    FileStream ms = new FileStream("baza.abc", FileMode.Append);
                    StreamWriter sw = new StreamWriter(ms);
                    sw.WriteLine(txtlog.Text + " " + txtpas.Text + " " + txtname.Text + " " + "0" + " " + "0");
                    sw.Close();
                    ms.Dispose();
                    MessageBox.Show("Вы успешно зарегистрировались!");
                    Application.Restart(); //так можно перезапустить проект после успешной регистрации

                }
            }
            else
            {
                MessageBox.Show("Вы заполнили не все поля!!!");
            }



        }

        private void lblGo_Click(object sender, EventArgs e)
        {
            string bazalog;
            Readbaza();
            bool naideno = false;
            foreach (string aaa in BAZZZZZ)
            {
                int p1 = aaa.IndexOf(" ");
                if (p1 < 0)
                {
                    MessageBox.Show("Нет совпадений, введите правильный логин и пароль!");
                    Application.Restart();
                    bazalog = "5";
                }
                int p2 = aaa.IndexOf(" ", p1 + 1);
                int p3 = aaa.IndexOf(" ", p2 + 1);
                int p4 = aaa.IndexOf(" ", p3 + 1);
                bazalog = aaa.Substring(0, p1);
                string bazapas = aaa.Substring(p1 + 1, p2 - p1 - 1);
                bazaVic = aaa.Substring(p3 + 1, p4 - p3 - 1);
                bazaDef = aaa.Substring(p4 + 1);

                logg = txtlog.Text;
                passs = txtpas.Text;


                if (bazalog == txtlog.Text && bazapas == txtpas.Text)
                {
                    MessageBox.Show("Вход прошел успешно, здавствуйте " +
                        aaa.Substring(p2 + 1, p3 - (p2 + 1)) + "\r\nНа Вашем счету: \r\nпобед: " + aaa.Substring(p3 + 1, p4 - p3 - 1) + "  и \r\nпоражений: " + aaa.Substring(p4 + 1) + ".");
                    nam = aaa.Substring(p2 + 1, p3 - (p2 + 1));
                    naideno = true;
                    this.Hide();
                    break;
                }

            }
            if (!naideno)
            {
                MessageBox.Show("Нет совпадений, введите правильный логин и пароль!");
            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}

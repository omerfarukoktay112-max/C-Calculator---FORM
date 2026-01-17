using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator_FORM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

    
        double sayi1, sayi2;
        char islem = 'a';
        bool islemyapilabilir = true;
        double sonuc = 0;
        bool ekranitemizle = false;

        private void islem_click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            if (!islemyapilabilir)
            {
                if (label1.Text == "+" || label1.Text == "-" ||
                    label1.Text == "X" || label1.Text == "/" ||
                    label1.Text == "%")
                {
                    islem = Convert.ToChar(btn.Text); 
                    label1.Text = btn.Text;
                    return;
                }

                buttonhesapla_Click(null, null);
            }
            if (btn == null) return;

            sayi1 = Convert.ToDouble(label1.Text);
            label1.Text = btn.Text;
            islem = Convert.ToChar(btn.Text);
            islemyapilabilir = false;
            this.ActiveControl = null;


        }

        private void buttonhesapla_Click(object sender, EventArgs e)
        {
            sayi2 = Convert.ToDouble(label1.Text);
            label1.Text = "";
            if (islem == '+')
            {
                sonuc = sayi1 + sayi2;
            }
            else if (islem == '-')
            {
                sonuc = sayi1 - sayi2;
            }
            else if (islem == 'X')
            {
                sonuc = sayi1 * sayi2;
            }
            else if (islem == '/')
            {
                if (sayi2 == 0)
                {
                    label1.Text = "Sıfıra Bölünemez";
                    islemyapilabilir = true;
                    islem = 'a';
                    sayi1 = 0;
                    sayi2 = 0;
                    return;
                }
                sonuc = sayi1 / sayi2;
            }
            else if (islem == '%')
            {
                if (sayi2 == 0)
                {
                    label1.Text = "Sıfıra Bölünemez";
                    islemyapilabilir = true;
                    islem = 'a';
                    sayi1 = 0;
                    sayi2 = 0;
                    return;
                }
                sonuc = sayi1 % sayi2;
            }
            islem = 'a';
            islemyapilabilir = true;
            label1.Text = Convert.ToString(sonuc);
            ekranitemizle = true;
            this.ActiveControl = null;
        }

        private void buttonsifirla_Click(object sender, EventArgs e)
        {
            label1.Text = "0";
            islemyapilabilir = true;
            islem = 'a';
            sayi1 = 0;
            sayi2 = 0;
            this.ActiveControl = null;
        }

        private void buttoneksiartidegistir_Click(object sender, EventArgs e)
        {
            if (label1.Text == "0" || label1.Text == "Sıfıra Bölünemez")
            {
                return;
            }
            if (label1.Text == "+" || label1.Text == "-" ||
                label1.Text == "X" || label1.Text == "/" ||
                label1.Text == "%")
            {
                return;
            }
            if (label1.Text.StartsWith("-"))
            {
                label1.Text = label1.Text.Substring(1);
            }
            else
            {
                label1.Text = "-" + label1.Text;
            }
            this.ActiveControl = null;
        }


        private void button10_Click(object sender, EventArgs e)
        {
            if (label1.Text == "Sıfıra Bölünemez" || label1.Text == "0")
            {
                label1.Text="0";
            }
            if (label1.Text == "+" || label1.Text == "-" ||
                label1.Text == "X" || label1.Text == "/" || label1.Text == "%")
            {
                return;
            }

            if (label1.Text.Length > 0)
            {
                label1.Text = label1.Text.Substring(0, label1.Text.Length - 1);
            }

            if (label1.Text == "" || label1.Text == "-")
            {
                label1.Text = "0";
            }
            this.ActiveControl = null;
        }

        private void buttonce_Click(object sender, EventArgs e)
        {
            label1.Text = "0";
            this.ActiveControl = null;
        }

        private void button1x_Click(object sender, EventArgs e)
        {
            sayi1 = Convert.ToDouble(label1.Text);
            if (label1.Text == "0")
            {
                label1.Text = "Sıfıra Bölünemez";
            }
            else
            {
                sonuc = 1 / sayi1;
                label1.Text = Convert.ToString(sonuc);
            }
            this.ActiveControl = null;

        }

        private void buttonx2_Click(object sender, EventArgs e)
        {
            sayi1 = Convert.ToDouble(label1.Text);
            if (sayi1 < 0)
            {
                label1.Text = "Geçersiz Giriş";
                return;
            }
            sonuc = Math.Sqrt(sayi1);
            label1.Text = Convert.ToString(sonuc);
            this.ActiveControl = null;
        }

        private void button2x_Click(object sender, EventArgs e)
        {
            sayi1 = Convert.ToDouble(label1.Text);
            sonuc = Math.Sqrt(sayi1);
            label1.Text = Convert.ToString(sonuc);
            this.ActiveControl = null;
        }

        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
            switch (e.KeyChar)
            {
                case '1': button1.PerformClick(); break; 
                case '2': button2.PerformClick(); break;
                case '3': button3.PerformClick(); break;
                case '4': button4.PerformClick(); break;
                case '5': button5.PerformClick(); break;
                case '6': button6.PerformClick(); break;
                case '7': button7.PerformClick(); break;
                case '8': button8.PerformClick(); break;
                case '9': button9.PerformClick(); break;
                case '0': button0.PerformClick(); break;

                case '+': buttonarti.PerformClick(); break; 
                case '-': buttoneksi.PerformClick(); break;
                case '*': buttoncarpim.PerformClick(); break;
                case '/': buttonbolum.PerformClick(); break;

                case (char)Keys.Enter:
                case '=':
                    buttonhesapla.PerformClick();
                    break;

                case (char)Keys.Back:
                    button10.PerformClick();
                    break;

                case ',':
                case '.':
                    buttonvirgul.PerformClick();
                    break;
                case (char)Keys.Escape:
                    button11.PerformClick();
                    break;
                default:
                    break;
            }

            e.Handled = true;
        }

        private void sayi_click(object sender, EventArgs e)
        {
            if (ekranitemizle)
            {
                label1.Text = "";
                ekranitemizle = false;
            }
            if (label1.Text == "+"|| label1.Text == "-" 
                || label1.Text == "%"|| label1.Text == "/" 
                || label1.Text == "X" )
            {
                label1.Text = "";
            }
            Button btn = sender as Button;
            if (btn == null)
            { return; }

            if (btn.Text == ",")
            {
                if (label1.Text.Contains(","))
                {
                    return;
                }

                if (label1.Text == "" || label1.Text == "0")
                {
                    label1.Text = "0,";
                    return;
                }
            }

            if (label1.Text == "0"||label1.Text=="Sıfıra Bölünemez")
            {
                label1.Text = btn.Text;
            }
            else
            {
                label1.Text += btn.Text;
            }
            this.ActiveControl = null;
        }

    }

}

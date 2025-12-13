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

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        double sayi1, sayi2;
        char islem = 'a';
        bool islemyapilabilir = true;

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


        }

        private void buttonhesapla_Click(object sender, EventArgs e)
        {
            sayi2 = Convert.ToDouble(label1.Text);
            label1.Text = "";
            double sonuc = 0;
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
                    buttonsifirla_Click(null, null);
                    return;
                }
                sonuc = sayi1 / sayi2;
            }
            else if (islem == '%')
            {
                if (sayi2 == 0)
                {
                    label1.Text = "Sıfıra Bölünemez";
                    buttonsifirla_Click(null, null);
                    return;
                }
                sonuc = sayi1 % sayi2;
            }
            islem = 'a';
            islemyapilabilir = true;
            label1.Text = Convert.ToString(sonuc);


        }

        private void buttonsifirla_Click(object sender, EventArgs e)
        {
            label1.Text = "0";
            islemyapilabilir = true;
            islem = 'a';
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
        }

        private void sayi_click(object sender, EventArgs e)
        {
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

            if (label1.Text == "0")
            {
                label1.Text = btn.Text;
            }
            else
            {
                label1.Text += btn.Text;
            }
        }

    }

}

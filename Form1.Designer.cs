namespace Calculator_FORM
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.button8 = new System.Windows.Forms.Button();
            this.button9 = new System.Windows.Forms.Button();
            this.button0 = new System.Windows.Forms.Button();
            this.buttonvirgul = new System.Windows.Forms.Button();
            this.buttonarti = new System.Windows.Forms.Button();
            this.buttoneksi = new System.Windows.Forms.Button();
            this.buttoncarpim = new System.Windows.Forms.Button();
            this.buttonbolum = new System.Windows.Forms.Button();
            this.buttonmod = new System.Windows.Forms.Button();
            this.buttonsifirla = new System.Windows.Forms.Button();
            this.buttonhesapla = new System.Windows.Forms.Button();
            this.buttoneksiartidegistir = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(119)))), ((int)(((byte)(146)))));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(224)))), ((int)(((byte)(207)))));
            this.label1.Location = new System.Drawing.Point(12, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(399, 70);
            this.label1.TabIndex = 0;
            this.label1.Text = "0";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(180)))), ((int)(((byte)(193)))));
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.button1.Location = new System.Drawing.Point(12, 258);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 75);
            this.button1.TabIndex = 1;
            this.button1.Text = "1";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.sayi_click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(180)))), ((int)(((byte)(193)))));
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.button2.Location = new System.Drawing.Point(93, 258);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 75);
            this.button2.TabIndex = 2;
            this.button2.Text = "2";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.sayi_click);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(180)))), ((int)(((byte)(193)))));
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.button3.Location = new System.Drawing.Point(174, 258);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 75);
            this.button3.TabIndex = 3;
            this.button3.Text = "3";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.sayi_click);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(180)))), ((int)(((byte)(193)))));
            this.button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.button4.Location = new System.Drawing.Point(12, 177);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(75, 75);
            this.button4.TabIndex = 4;
            this.button4.Text = "4";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.sayi_click);
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(180)))), ((int)(((byte)(193)))));
            this.button5.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.button5.Location = new System.Drawing.Point(93, 177);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(75, 75);
            this.button5.TabIndex = 5;
            this.button5.Text = "5";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.sayi_click);
            // 
            // button6
            // 
            this.button6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(180)))), ((int)(((byte)(193)))));
            this.button6.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.button6.Location = new System.Drawing.Point(174, 177);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(75, 75);
            this.button6.TabIndex = 6;
            this.button6.Text = "6";
            this.button6.UseVisualStyleBackColor = false;
            this.button6.Click += new System.EventHandler(this.sayi_click);
            // 
            // button7
            // 
            this.button7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(180)))), ((int)(((byte)(193)))));
            this.button7.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button7.Location = new System.Drawing.Point(12, 96);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(75, 75);
            this.button7.TabIndex = 7;
            this.button7.Text = "7";
            this.button7.UseVisualStyleBackColor = false;
            this.button7.Click += new System.EventHandler(this.sayi_click);
            // 
            // button8
            // 
            this.button8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(180)))), ((int)(((byte)(193)))));
            this.button8.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.button8.Location = new System.Drawing.Point(93, 96);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(75, 75);
            this.button8.TabIndex = 8;
            this.button8.Text = "8";
            this.button8.UseVisualStyleBackColor = false;
            this.button8.Click += new System.EventHandler(this.sayi_click);
            // 
            // button9
            // 
            this.button9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(180)))), ((int)(((byte)(193)))));
            this.button9.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.button9.Location = new System.Drawing.Point(174, 96);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(75, 75);
            this.button9.TabIndex = 9;
            this.button9.Text = "9";
            this.button9.UseVisualStyleBackColor = false;
            this.button9.Click += new System.EventHandler(this.sayi_click);
            // 
            // button0
            // 
            this.button0.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(180)))), ((int)(((byte)(193)))));
            this.button0.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.button0.Location = new System.Drawing.Point(93, 339);
            this.button0.Name = "button0";
            this.button0.Size = new System.Drawing.Size(75, 75);
            this.button0.TabIndex = 10;
            this.button0.Text = "0";
            this.button0.UseVisualStyleBackColor = false;
            this.button0.Click += new System.EventHandler(this.sayi_click);
            // 
            // buttonvirgul
            // 
            this.buttonvirgul.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(180)))), ((int)(((byte)(193)))));
            this.buttonvirgul.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.buttonvirgul.Location = new System.Drawing.Point(174, 339);
            this.buttonvirgul.Name = "buttonvirgul";
            this.buttonvirgul.Size = new System.Drawing.Size(75, 75);
            this.buttonvirgul.TabIndex = 11;
            this.buttonvirgul.Text = ",";
            this.buttonvirgul.UseVisualStyleBackColor = false;
            this.buttonvirgul.Click += new System.EventHandler(this.sayi_click);
            // 
            // buttonarti
            // 
            this.buttonarti.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(180)))), ((int)(((byte)(193)))));
            this.buttonarti.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.buttonarti.Location = new System.Drawing.Point(255, 96);
            this.buttonarti.Name = "buttonarti";
            this.buttonarti.Size = new System.Drawing.Size(75, 75);
            this.buttonarti.TabIndex = 12;
            this.buttonarti.Text = "+";
            this.buttonarti.UseVisualStyleBackColor = false;
            this.buttonarti.Click += new System.EventHandler(this.islem_click);
            // 
            // buttoneksi
            // 
            this.buttoneksi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(180)))), ((int)(((byte)(193)))));
            this.buttoneksi.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.buttoneksi.Location = new System.Drawing.Point(255, 177);
            this.buttoneksi.Name = "buttoneksi";
            this.buttoneksi.Size = new System.Drawing.Size(75, 75);
            this.buttoneksi.TabIndex = 13;
            this.buttoneksi.Text = "-";
            this.buttoneksi.UseVisualStyleBackColor = false;
            this.buttoneksi.Click += new System.EventHandler(this.islem_click);
            // 
            // buttoncarpim
            // 
            this.buttoncarpim.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(180)))), ((int)(((byte)(193)))));
            this.buttoncarpim.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.buttoncarpim.Location = new System.Drawing.Point(255, 258);
            this.buttoncarpim.Name = "buttoncarpim";
            this.buttoncarpim.Size = new System.Drawing.Size(75, 75);
            this.buttoncarpim.TabIndex = 14;
            this.buttoncarpim.Text = "X";
            this.buttoncarpim.UseVisualStyleBackColor = false;
            this.buttoncarpim.Click += new System.EventHandler(this.islem_click);
            // 
            // buttonbolum
            // 
            this.buttonbolum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(180)))), ((int)(((byte)(193)))));
            this.buttonbolum.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.buttonbolum.Location = new System.Drawing.Point(255, 339);
            this.buttonbolum.Name = "buttonbolum";
            this.buttonbolum.Size = new System.Drawing.Size(75, 75);
            this.buttonbolum.TabIndex = 15;
            this.buttonbolum.Text = "/";
            this.buttonbolum.UseVisualStyleBackColor = false;
            this.buttonbolum.Click += new System.EventHandler(this.islem_click);
            // 
            // buttonmod
            // 
            this.buttonmod.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(180)))), ((int)(((byte)(193)))));
            this.buttonmod.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.buttonmod.Location = new System.Drawing.Point(336, 96);
            this.buttonmod.Name = "buttonmod";
            this.buttonmod.Size = new System.Drawing.Size(75, 75);
            this.buttonmod.TabIndex = 16;
            this.buttonmod.Text = "%";
            this.buttonmod.UseVisualStyleBackColor = false;
            this.buttonmod.Click += new System.EventHandler(this.islem_click);
            // 
            // buttonsifirla
            // 
            this.buttonsifirla.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(180)))), ((int)(((byte)(193)))));
            this.buttonsifirla.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.buttonsifirla.Location = new System.Drawing.Point(336, 177);
            this.buttonsifirla.Name = "buttonsifirla";
            this.buttonsifirla.Size = new System.Drawing.Size(75, 75);
            this.buttonsifirla.TabIndex = 17;
            this.buttonsifirla.Text = "CE";
            this.buttonsifirla.UseVisualStyleBackColor = false;
            this.buttonsifirla.Click += new System.EventHandler(this.buttonsifirla_Click);
            // 
            // buttonhesapla
            // 
            this.buttonhesapla.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(180)))), ((int)(((byte)(193)))));
            this.buttonhesapla.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.buttonhesapla.Location = new System.Drawing.Point(336, 258);
            this.buttonhesapla.Name = "buttonhesapla";
            this.buttonhesapla.Size = new System.Drawing.Size(75, 156);
            this.buttonhesapla.TabIndex = 18;
            this.buttonhesapla.Text = "=";
            this.buttonhesapla.UseVisualStyleBackColor = false;
            this.buttonhesapla.Click += new System.EventHandler(this.buttonhesapla_Click);
            // 
            // buttoneksiartidegistir
            // 
            this.buttoneksiartidegistir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(180)))), ((int)(((byte)(193)))));
            this.buttoneksiartidegistir.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.buttoneksiartidegistir.Location = new System.Drawing.Point(12, 339);
            this.buttoneksiartidegistir.Name = "buttoneksiartidegistir";
            this.buttoneksiartidegistir.Size = new System.Drawing.Size(75, 75);
            this.buttoneksiartidegistir.TabIndex = 19;
            this.buttoneksiartidegistir.Text = "+/-";
            this.buttoneksiartidegistir.UseVisualStyleBackColor = false;
            this.buttoneksiartidegistir.Click += new System.EventHandler(this.buttoneksiartidegistir_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(224)))), ((int)(((byte)(207)))));
            this.ClientSize = new System.Drawing.Size(425, 429);
            this.Controls.Add(this.buttoneksiartidegistir);
            this.Controls.Add(this.buttonhesapla);
            this.Controls.Add(this.buttonsifirla);
            this.Controls.Add(this.buttonmod);
            this.Controls.Add(this.buttonbolum);
            this.Controls.Add(this.buttoncarpim);
            this.Controls.Add(this.buttoneksi);
            this.Controls.Add(this.buttonarti);
            this.Controls.Add(this.buttonvirgul);
            this.Controls.Add(this.button0);
            this.Controls.Add(this.button9);
            this.Controls.Add(this.button8);
            this.Controls.Add(this.button7);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hesap Makinesi";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.Button button0;
        private System.Windows.Forms.Button buttonvirgul;
        private System.Windows.Forms.Button buttonarti;
        private System.Windows.Forms.Button buttoneksi;
        private System.Windows.Forms.Button buttoncarpim;
        private System.Windows.Forms.Button buttonbolum;
        private System.Windows.Forms.Button buttonmod;
        private System.Windows.Forms.Button buttonsifirla;
        private System.Windows.Forms.Button buttonhesapla;
        private System.Windows.Forms.Button buttoneksiartidegistir;
    }
}


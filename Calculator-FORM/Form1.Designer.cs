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
            this.button10 = new System.Windows.Forms.Button();
            this.button11 = new System.Windows.Forms.Button();
            this.button12 = new System.Windows.Forms.Button();
            this.button13 = new System.Windows.Forms.Button();
            this.button14 = new System.Windows.Forms.Button();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel1.SuspendLayout();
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
            this.label1.Size = new System.Drawing.Size(332, 59);
            this.label1.TabIndex = 0;
            this.label1.Text = "0";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(180)))), ((int)(((byte)(193)))));
            this.button1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.button1.Location = new System.Drawing.Point(1, 233);
            this.button1.Margin = new System.Windows.Forms.Padding(1);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(81, 56);
            this.button1.TabIndex = 1;
            this.button1.TabStop = false;
            this.button1.Text = "1";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.sayi_click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(180)))), ((int)(((byte)(193)))));
            this.button2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.button2.Location = new System.Drawing.Point(84, 233);
            this.button2.Margin = new System.Windows.Forms.Padding(1);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(81, 56);
            this.button2.TabIndex = 2;
            this.button2.TabStop = false;
            this.button2.Text = "2";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.sayi_click);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(180)))), ((int)(((byte)(193)))));
            this.button3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.button3.Location = new System.Drawing.Point(167, 233);
            this.button3.Margin = new System.Windows.Forms.Padding(1);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(81, 56);
            this.button3.TabIndex = 3;
            this.button3.TabStop = false;
            this.button3.Text = "3";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.sayi_click);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(180)))), ((int)(((byte)(193)))));
            this.button4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.button4.Location = new System.Drawing.Point(1, 175);
            this.button4.Margin = new System.Windows.Forms.Padding(1);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(81, 56);
            this.button4.TabIndex = 4;
            this.button4.TabStop = false;
            this.button4.Text = "4";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.sayi_click);
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(180)))), ((int)(((byte)(193)))));
            this.button5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button5.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.button5.Location = new System.Drawing.Point(84, 175);
            this.button5.Margin = new System.Windows.Forms.Padding(1);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(81, 56);
            this.button5.TabIndex = 5;
            this.button5.TabStop = false;
            this.button5.Text = "5";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.sayi_click);
            // 
            // button6
            // 
            this.button6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(180)))), ((int)(((byte)(193)))));
            this.button6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button6.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.button6.Location = new System.Drawing.Point(167, 175);
            this.button6.Margin = new System.Windows.Forms.Padding(1);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(81, 56);
            this.button6.TabIndex = 6;
            this.button6.TabStop = false;
            this.button6.Text = "6";
            this.button6.UseVisualStyleBackColor = false;
            this.button6.Click += new System.EventHandler(this.sayi_click);
            // 
            // button7
            // 
            this.button7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(180)))), ((int)(((byte)(193)))));
            this.button7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button7.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button7.Location = new System.Drawing.Point(1, 117);
            this.button7.Margin = new System.Windows.Forms.Padding(1);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(81, 56);
            this.button7.TabIndex = 7;
            this.button7.TabStop = false;
            this.button7.Text = "7";
            this.button7.UseVisualStyleBackColor = false;
            this.button7.Click += new System.EventHandler(this.sayi_click);
            // 
            // button8
            // 
            this.button8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(180)))), ((int)(((byte)(193)))));
            this.button8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button8.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.button8.Location = new System.Drawing.Point(84, 117);
            this.button8.Margin = new System.Windows.Forms.Padding(1);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(81, 56);
            this.button8.TabIndex = 8;
            this.button8.TabStop = false;
            this.button8.Text = "8";
            this.button8.UseVisualStyleBackColor = false;
            this.button8.Click += new System.EventHandler(this.sayi_click);
            // 
            // button9
            // 
            this.button9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(180)))), ((int)(((byte)(193)))));
            this.button9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button9.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.button9.Location = new System.Drawing.Point(167, 117);
            this.button9.Margin = new System.Windows.Forms.Padding(1);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(81, 56);
            this.button9.TabIndex = 9;
            this.button9.TabStop = false;
            this.button9.Text = "9";
            this.button9.UseVisualStyleBackColor = false;
            this.button9.Click += new System.EventHandler(this.sayi_click);
            // 
            // button0
            // 
            this.button0.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(180)))), ((int)(((byte)(193)))));
            this.button0.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button0.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.button0.Location = new System.Drawing.Point(84, 291);
            this.button0.Margin = new System.Windows.Forms.Padding(1);
            this.button0.Name = "button0";
            this.button0.Size = new System.Drawing.Size(81, 59);
            this.button0.TabIndex = 10;
            this.button0.TabStop = false;
            this.button0.Text = "0";
            this.button0.UseVisualStyleBackColor = false;
            this.button0.Click += new System.EventHandler(this.sayi_click);
            // 
            // buttonvirgul
            // 
            this.buttonvirgul.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(180)))), ((int)(((byte)(193)))));
            this.buttonvirgul.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonvirgul.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.buttonvirgul.Location = new System.Drawing.Point(167, 291);
            this.buttonvirgul.Margin = new System.Windows.Forms.Padding(1);
            this.buttonvirgul.Name = "buttonvirgul";
            this.buttonvirgul.Size = new System.Drawing.Size(81, 59);
            this.buttonvirgul.TabIndex = 11;
            this.buttonvirgul.TabStop = false;
            this.buttonvirgul.Text = ",";
            this.buttonvirgul.UseVisualStyleBackColor = false;
            this.buttonvirgul.Click += new System.EventHandler(this.sayi_click);
            // 
            // buttonarti
            // 
            this.buttonarti.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(110)))), ((int)(((byte)(123)))));
            this.buttonarti.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonarti.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.buttonarti.Location = new System.Drawing.Point(250, 233);
            this.buttonarti.Margin = new System.Windows.Forms.Padding(1);
            this.buttonarti.Name = "buttonarti";
            this.buttonarti.Size = new System.Drawing.Size(81, 56);
            this.buttonarti.TabIndex = 12;
            this.buttonarti.TabStop = false;
            this.buttonarti.Text = "+";
            this.buttonarti.UseVisualStyleBackColor = false;
            this.buttonarti.Click += new System.EventHandler(this.islem_click);
            // 
            // buttoneksi
            // 
            this.buttoneksi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(110)))), ((int)(((byte)(123)))));
            this.buttoneksi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttoneksi.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.buttoneksi.Location = new System.Drawing.Point(250, 175);
            this.buttoneksi.Margin = new System.Windows.Forms.Padding(1);
            this.buttoneksi.Name = "buttoneksi";
            this.buttoneksi.Size = new System.Drawing.Size(81, 56);
            this.buttoneksi.TabIndex = 13;
            this.buttoneksi.TabStop = false;
            this.buttoneksi.Text = "-";
            this.buttoneksi.UseVisualStyleBackColor = false;
            this.buttoneksi.Click += new System.EventHandler(this.islem_click);
            // 
            // buttoncarpim
            // 
            this.buttoncarpim.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(110)))), ((int)(((byte)(123)))));
            this.buttoncarpim.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttoncarpim.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.buttoncarpim.Location = new System.Drawing.Point(250, 117);
            this.buttoncarpim.Margin = new System.Windows.Forms.Padding(1);
            this.buttoncarpim.Name = "buttoncarpim";
            this.buttoncarpim.Size = new System.Drawing.Size(81, 56);
            this.buttoncarpim.TabIndex = 14;
            this.buttoncarpim.TabStop = false;
            this.buttoncarpim.Text = "X";
            this.buttoncarpim.UseVisualStyleBackColor = false;
            this.buttoncarpim.Click += new System.EventHandler(this.islem_click);
            // 
            // buttonbolum
            // 
            this.buttonbolum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(110)))), ((int)(((byte)(123)))));
            this.buttonbolum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonbolum.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.buttonbolum.Location = new System.Drawing.Point(250, 59);
            this.buttonbolum.Margin = new System.Windows.Forms.Padding(1);
            this.buttonbolum.Name = "buttonbolum";
            this.buttonbolum.Size = new System.Drawing.Size(81, 56);
            this.buttonbolum.TabIndex = 15;
            this.buttonbolum.TabStop = false;
            this.buttonbolum.Text = "/";
            this.buttonbolum.UseVisualStyleBackColor = false;
            this.buttonbolum.Click += new System.EventHandler(this.islem_click);
            // 
            // buttonmod
            // 
            this.buttonmod.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(110)))), ((int)(((byte)(123)))));
            this.buttonmod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonmod.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.buttonmod.Location = new System.Drawing.Point(1, 1);
            this.buttonmod.Margin = new System.Windows.Forms.Padding(1);
            this.buttonmod.Name = "buttonmod";
            this.buttonmod.Size = new System.Drawing.Size(81, 56);
            this.buttonmod.TabIndex = 16;
            this.buttonmod.TabStop = false;
            this.buttonmod.Text = "%";
            this.buttonmod.UseVisualStyleBackColor = false;
            this.buttonmod.Click += new System.EventHandler(this.islem_click);
            // 
            // buttonsifirla
            // 
            this.buttonsifirla.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(110)))), ((int)(((byte)(123)))));
            this.buttonsifirla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonsifirla.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.buttonsifirla.Location = new System.Drawing.Point(167, 1);
            this.buttonsifirla.Margin = new System.Windows.Forms.Padding(1);
            this.buttonsifirla.Name = "buttonsifirla";
            this.buttonsifirla.Size = new System.Drawing.Size(81, 56);
            this.buttonsifirla.TabIndex = 17;
            this.buttonsifirla.TabStop = false;
            this.buttonsifirla.Text = "C";
            this.buttonsifirla.UseVisualStyleBackColor = false;
            this.buttonsifirla.Click += new System.EventHandler(this.buttonsifirla_Click);
            // 
            // buttonhesapla
            // 
            this.buttonhesapla.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(239)))), ((int)(((byte)(243)))));
            this.buttonhesapla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonhesapla.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.buttonhesapla.Location = new System.Drawing.Point(250, 291);
            this.buttonhesapla.Margin = new System.Windows.Forms.Padding(1);
            this.buttonhesapla.Name = "buttonhesapla";
            this.buttonhesapla.Size = new System.Drawing.Size(81, 59);
            this.buttonhesapla.TabIndex = 18;
            this.buttonhesapla.TabStop = false;
            this.buttonhesapla.Text = "=";
            this.buttonhesapla.UseVisualStyleBackColor = false;
            this.buttonhesapla.Click += new System.EventHandler(this.buttonhesapla_Click);
            // 
            // buttoneksiartidegistir
            // 
            this.buttoneksiartidegistir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(180)))), ((int)(((byte)(193)))));
            this.buttoneksiartidegistir.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttoneksiartidegistir.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.buttoneksiartidegistir.Location = new System.Drawing.Point(1, 291);
            this.buttoneksiartidegistir.Margin = new System.Windows.Forms.Padding(1);
            this.buttoneksiartidegistir.Name = "buttoneksiartidegistir";
            this.buttoneksiartidegistir.Size = new System.Drawing.Size(81, 59);
            this.buttoneksiartidegistir.TabIndex = 19;
            this.buttoneksiartidegistir.TabStop = false;
            this.buttoneksiartidegistir.Text = "+/-";
            this.buttoneksiartidegistir.UseVisualStyleBackColor = false;
            this.buttoneksiartidegistir.Click += new System.EventHandler(this.buttoneksiartidegistir_Click);
            // 
            // button10
            // 
            this.button10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(110)))), ((int)(((byte)(123)))));
            this.button10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button10.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.button10.Location = new System.Drawing.Point(250, 1);
            this.button10.Margin = new System.Windows.Forms.Padding(1);
            this.button10.Name = "button10";
            this.button10.Size = new System.Drawing.Size(81, 56);
            this.button10.TabIndex = 20;
            this.button10.TabStop = false;
            this.button10.Text = "⌫";
            this.button10.UseVisualStyleBackColor = false;
            this.button10.Click += new System.EventHandler(this.button10_Click);
            // 
            // button11
            // 
            this.button11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(110)))), ((int)(((byte)(123)))));
            this.button11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button11.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button11.Location = new System.Drawing.Point(84, 1);
            this.button11.Margin = new System.Windows.Forms.Padding(1);
            this.button11.Name = "button11";
            this.button11.Size = new System.Drawing.Size(81, 56);
            this.button11.TabIndex = 21;
            this.button11.TabStop = false;
            this.button11.Text = "CE";
            this.button11.UseVisualStyleBackColor = false;
            this.button11.Click += new System.EventHandler(this.buttonce_Click);
            // 
            // button12
            // 
            this.button12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(110)))), ((int)(((byte)(123)))));
            this.button12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button12.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button12.Location = new System.Drawing.Point(1, 59);
            this.button12.Margin = new System.Windows.Forms.Padding(1);
            this.button12.Name = "button12";
            this.button12.Size = new System.Drawing.Size(81, 56);
            this.button12.TabIndex = 22;
            this.button12.TabStop = false;
            this.button12.Text = "1/x";
            this.button12.UseVisualStyleBackColor = false;
            this.button12.Click += new System.EventHandler(this.button1x_Click);
            // 
            // button13
            // 
            this.button13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(110)))), ((int)(((byte)(123)))));
            this.button13.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button13.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button13.Location = new System.Drawing.Point(84, 59);
            this.button13.Margin = new System.Windows.Forms.Padding(1);
            this.button13.Name = "button13";
            this.button13.Size = new System.Drawing.Size(81, 56);
            this.button13.TabIndex = 23;
            this.button13.TabStop = false;
            this.button13.Text = "x²";
            this.button13.UseVisualStyleBackColor = false;
            this.button13.Click += new System.EventHandler(this.buttonx2_Click);
            // 
            // button14
            // 
            this.button14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(110)))), ((int)(((byte)(123)))));
            this.button14.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button14.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button14.Location = new System.Drawing.Point(167, 59);
            this.button14.Margin = new System.Windows.Forms.Padding(1);
            this.button14.Name = "button14";
            this.button14.Size = new System.Drawing.Size(81, 56);
            this.button14.TabIndex = 24;
            this.button14.TabStop = false;
            this.button14.Text = "²√x";
            this.button14.UseVisualStyleBackColor = false;
            this.button14.Click += new System.EventHandler(this.button2x_Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.Controls.Add(this.buttonmod, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.buttoneksi, 3, 3);
            this.tableLayoutPanel1.Controls.Add(this.buttonhesapla, 3, 5);
            this.tableLayoutPanel1.Controls.Add(this.buttonarti, 3, 4);
            this.tableLayoutPanel1.Controls.Add(this.buttoneksiartidegistir, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.button3, 2, 4);
            this.tableLayoutPanel1.Controls.Add(this.button6, 2, 3);
            this.tableLayoutPanel1.Controls.Add(this.button14, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.buttoncarpim, 3, 2);
            this.tableLayoutPanel1.Controls.Add(this.buttonvirgul, 2, 5);
            this.tableLayoutPanel1.Controls.Add(this.buttonbolum, 3, 1);
            this.tableLayoutPanel1.Controls.Add(this.button0, 1, 5);
            this.tableLayoutPanel1.Controls.Add(this.button13, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.buttonsifirla, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.button5, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.button2, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.button12, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.button10, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.button9, 2, 2);
            this.tableLayoutPanel1.Controls.Add(this.button4, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.button7, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.button1, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.button8, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.button11, 1, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(12, 73);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 6;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(332, 351);
            this.tableLayoutPanel1.TabIndex = 25;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(224)))), ((int)(((byte)(207)))));
            this.ClientSize = new System.Drawing.Size(356, 429);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hesap Makinesi";
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Form1_KeyPress);
            this.tableLayoutPanel1.ResumeLayout(false);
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
        private System.Windows.Forms.Button button10;
        private System.Windows.Forms.Button button11;
        private System.Windows.Forms.Button button12;
        private System.Windows.Forms.Button button13;
        private System.Windows.Forms.Button button14;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    }
}


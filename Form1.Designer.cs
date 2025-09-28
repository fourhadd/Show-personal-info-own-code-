namespace lesson1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            groupBox1 = new GroupBox();
            label3 = new Label();
            label2 = new Label();
            yas = new TextBox();
            soyad = new TextBox();
            label1 = new Label();
            ad = new TextBox();
            groupBox2 = new GroupBox();
            qadin = new RadioButton();
            kisi = new RadioButton();
            groupBox3 = new GroupBox();
            reading = new CheckBox();
            musiqi = new CheckBox();
            futbol = new CheckBox();
            seher = new ComboBox();
            ixtisas = new ListBox();
            label5 = new Label();
            button1 = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(yas);
            groupBox1.Controls.Add(soyad);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(ad);
            groupBox1.ForeColor = SystemColors.ActiveCaptionText;
            groupBox1.Location = new Point(91, 88);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(379, 261);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Şəxsi Məlumatlar:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 171);
            label3.Name = "label3";
            label3.Size = new Size(52, 32);
            label3.TabIndex = 5;
            label3.Text = "Yaş:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 115);
            label2.Name = "label2";
            label2.Size = new Size(84, 32);
            label2.TabIndex = 4;
            label2.Text = "Soyad:";
            // 
            // yas
            // 
            yas.Location = new Point(107, 168);
            yas.Name = "yas";
            yas.Size = new Size(200, 39);
            yas.TabIndex = 3;
            // 
            // soyad
            // 
            soyad.Location = new Point(107, 112);
            soyad.Name = "soyad";
            soyad.Size = new Size(200, 39);
            soyad.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 53);
            label1.Name = "label1";
            label1.Size = new Size(48, 32);
            label1.TabIndex = 1;
            label1.Text = "Ad:";
            // 
            // ad
            // 
            ad.Location = new Point(107, 50);
            ad.Name = "ad";
            ad.Size = new Size(200, 39);
            ad.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(qadin);
            groupBox2.Controls.Add(kisi);
            groupBox2.Location = new Point(91, 408);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(209, 192);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Cins:";
            // 
            // qadin
            // 
            qadin.AutoSize = true;
            qadin.Location = new Point(17, 108);
            qadin.Name = "qadin";
            qadin.Size = new Size(114, 36);
            qadin.TabIndex = 1;
            qadin.TabStop = true;
            qadin.Text = "Qadın:";
            qadin.UseVisualStyleBackColor = true;
            // 
            // kisi
            // 
            kisi.AutoSize = true;
            kisi.Location = new Point(17, 51);
            kisi.Name = "kisi";
            kisi.Size = new Size(86, 36);
            kisi.TabIndex = 0;
            kisi.TabStop = true;
            kisi.Text = "Kişi:";
            kisi.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(reading);
            groupBox3.Controls.Add(musiqi);
            groupBox3.Controls.Add(futbol);
            groupBox3.Location = new Point(616, 88);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(268, 231);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Hobbi:";
            // 
            // reading
            // 
            reading.AutoSize = true;
            reading.Location = new Point(25, 167);
            reading.Name = "reading";
            reading.Size = new Size(202, 36);
            reading.TabIndex = 2;
            reading.Text = "Kitab Oxumaq:";
            reading.UseVisualStyleBackColor = true;
            // 
            // musiqi
            // 
            musiqi.AutoSize = true;
            musiqi.Location = new Point(25, 111);
            musiqi.Name = "musiqi";
            musiqi.Size = new Size(118, 36);
            musiqi.TabIndex = 1;
            musiqi.Text = "Musiqi";
            musiqi.UseVisualStyleBackColor = true;
            // 
            // futbol
            // 
            futbol.AutoSize = true;
            futbol.Location = new Point(25, 53);
            futbol.Name = "futbol";
            futbol.Size = new Size(119, 36);
            futbol.TabIndex = 0;
            futbol.Text = "Futbol:";
            futbol.UseVisualStyleBackColor = true;
            // 
            // seher
            // 
            seher.FormattingEnabled = true;
            seher.Items.AddRange(new object[] { "Bakı", "", "Gəncə", "", "Sumqayıt", "", "Mingəçevir", "", "Şəki", "", "Lənkəran", "", "Naxçıvan", "", "Şirvan", "", "Quba", "", "Zaqatala" });
            seher.Location = new Point(91, 672);
            seher.Name = "seher";
            seher.Size = new Size(242, 40);
            seher.TabIndex = 3;
            seher.Text = "Şəhər";
            // 
            // ixtisas
            // 
            ixtisas.BackColor = SystemColors.HighlightText;
            ixtisas.FormattingEnabled = true;
            ixtisas.Items.AddRange(new object[] { "Kompüter mühəndisliyi", "", "Tibb (həkimlik)", "", "Hüquqşünaslıq", "", "Maliyyə", "", "Memarlıq" });
            ixtisas.Location = new Point(437, 689);
            ixtisas.Name = "ixtisas";
            ixtisas.Size = new Size(240, 164);
            ixtisas.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(437, 638);
            label5.Name = "label5";
            label5.Size = new Size(82, 32);
            label5.TabIndex = 8;
            label5.Text = "Ixtisas:";
            // 
            // button1
            // 
            button1.Location = new Point(1330, 807);
            button1.Name = "button1";
            button1.Size = new Size(150, 46);
            button1.TabIndex = 9;
            button1.Text = "Çap Et";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1594, 889);
            Controls.Add(button1);
            Controls.Add(label5);
            Controls.Add(ixtisas);
            Controls.Add(seher);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = resources.GetString("$this.Text");
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Label label3;
        private Label label2;
        private TextBox yas;
        private TextBox soyad;
        private Label label1;
        private TextBox ad;
        private GroupBox groupBox2;
        private RadioButton qadin;
        private RadioButton kisi;
        private GroupBox groupBox3;
        private CheckBox reading;
        private CheckBox musiqi;
        private CheckBox futbol;
        private ComboBox seher;
        private ListBox ixtisas;
        private Label label5;
        private Button button1;
    }
}

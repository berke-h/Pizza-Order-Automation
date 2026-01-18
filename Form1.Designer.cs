namespace pizza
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
            cmbEbat = new ComboBox();
            listPizzalar = new ListBox();
            rbİnceKenar = new RadioButton();
            rbKalınKenar = new RadioButton();
            grpMalzemeler = new GroupBox();
            checkBox10 = new CheckBox();
            checkBox9 = new CheckBox();
            checkBox8 = new CheckBox();
            checkBox7 = new CheckBox();
            checkBox6 = new CheckBox();
            checkBox5 = new CheckBox();
            checkBox4 = new CheckBox();
            checkBox3 = new CheckBox();
            checkBox2 = new CheckBox();
            checkBox1 = new CheckBox();
            label1 = new Label();
            nudAdet = new NumericUpDown();
            label2 = new Label();
            txtTutar = new TextBox();
            btnHesapla = new Button();
            btnSepeteEkle = new Button();
            label3 = new Label();
            lblToplamTutar = new Label();
            btnSiparişOnayla = new Button();
            listBoxSepet = new ListBox();
            label4 = new Label();
            grpMalzemeler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudAdet).BeginInit();
            SuspendLayout();
            // 
            // cmbEbat
            // 
            cmbEbat.FormattingEnabled = true;
            cmbEbat.Items.AddRange(new object[] { "Küçük", "Orta", "Büyük", "Maxi" });
            cmbEbat.Location = new Point(64, 101);
            cmbEbat.Name = "cmbEbat";
            cmbEbat.Size = new Size(247, 28);
            cmbEbat.TabIndex = 0;
            cmbEbat.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // listPizzalar
            // 
            listPizzalar.FormattingEnabled = true;
            listPizzalar.Items.AddRange(new object[] { "Klasik", "Karışık", "Turkish", "Tuna", "Akdeniz", "Karadeniz" });
            listPizzalar.Location = new Point(64, 149);
            listPizzalar.Name = "listPizzalar";
            listPizzalar.Size = new Size(247, 124);
            listPizzalar.TabIndex = 1;
            // 
            // rbİnceKenar
            // 
            rbİnceKenar.AutoSize = true;
            rbİnceKenar.Location = new Point(61, 302);
            rbİnceKenar.Name = "rbİnceKenar";
            rbİnceKenar.Size = new Size(99, 24);
            rbİnceKenar.TabIndex = 2;
            rbİnceKenar.TabStop = true;
            rbİnceKenar.Text = "İnce Kenar";
            rbİnceKenar.UseVisualStyleBackColor = true;
            // 
            // rbKalınKenar
            // 
            rbKalınKenar.AutoSize = true;
            rbKalınKenar.Location = new Point(206, 302);
            rbKalınKenar.Name = "rbKalınKenar";
            rbKalınKenar.Size = new Size(105, 24);
            rbKalınKenar.TabIndex = 3;
            rbKalınKenar.TabStop = true;
            rbKalınKenar.Text = "Kalın Kenar";
            rbKalınKenar.UseVisualStyleBackColor = true;
            rbKalınKenar.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // grpMalzemeler
            // 
            grpMalzemeler.BackColor = SystemColors.ControlLight;
            grpMalzemeler.Controls.Add(checkBox10);
            grpMalzemeler.Controls.Add(checkBox9);
            grpMalzemeler.Controls.Add(checkBox8);
            grpMalzemeler.Controls.Add(checkBox7);
            grpMalzemeler.Controls.Add(checkBox6);
            grpMalzemeler.Controls.Add(checkBox5);
            grpMalzemeler.Controls.Add(checkBox4);
            grpMalzemeler.Controls.Add(checkBox3);
            grpMalzemeler.Controls.Add(checkBox2);
            grpMalzemeler.Controls.Add(checkBox1);
            grpMalzemeler.Location = new Point(64, 344);
            grpMalzemeler.Name = "grpMalzemeler";
            grpMalzemeler.Size = new Size(247, 195);
            grpMalzemeler.TabIndex = 4;
            grpMalzemeler.TabStop = false;
            grpMalzemeler.Text = "Malzemeler";
            // 
            // checkBox10
            // 
            checkBox10.AutoSize = true;
            checkBox10.Location = new Point(144, 155);
            checkBox10.Name = "checkBox10";
            checkBox10.Size = new Size(70, 24);
            checkBox10.TabIndex = 9;
            checkBox10.Text = "Peynir";
            checkBox10.UseVisualStyleBackColor = true;
            // 
            // checkBox9
            // 
            checkBox9.AutoSize = true;
            checkBox9.Location = new Point(21, 158);
            checkBox9.Name = "checkBox9";
            checkBox9.Size = new Size(72, 24);
            checkBox9.TabIndex = 8;
            checkBox9.Text = "Zeytin";
            checkBox9.UseVisualStyleBackColor = true;
            // 
            // checkBox8
            // 
            checkBox8.AutoSize = true;
            checkBox8.Location = new Point(144, 125);
            checkBox8.Name = "checkBox8";
            checkBox8.Size = new Size(97, 24);
            checkBox8.TabIndex = 7;
            checkBox8.Text = "Ton Balığı";
            checkBox8.UseVisualStyleBackColor = true;
            // 
            // checkBox7
            // 
            checkBox7.AutoSize = true;
            checkBox7.Location = new Point(21, 125);
            checkBox7.Name = "checkBox7";
            checkBox7.Size = new Size(79, 24);
            checkBox7.TabIndex = 6;
            checkBox7.Text = "Ançuez";
            checkBox7.UseVisualStyleBackColor = true;
            // 
            // checkBox6
            // 
            checkBox6.AutoSize = true;
            checkBox6.Location = new Point(144, 95);
            checkBox6.Name = "checkBox6";
            checkBox6.Size = new Size(78, 24);
            checkBox6.TabIndex = 5;
            checkBox6.Text = "Mantar";
            checkBox6.UseVisualStyleBackColor = true;
            // 
            // checkBox5
            // 
            checkBox5.AutoSize = true;
            checkBox5.Location = new Point(21, 95);
            checkBox5.Name = "checkBox5";
            checkBox5.Size = new Size(63, 24);
            checkBox5.TabIndex = 4;
            checkBox5.Text = "Mısır";
            checkBox5.UseVisualStyleBackColor = true;
            // 
            // checkBox4
            // 
            checkBox4.AutoSize = true;
            checkBox4.Location = new Point(144, 66);
            checkBox4.Name = "checkBox4";
            checkBox4.Size = new Size(73, 24);
            checkBox4.TabIndex = 3;
            checkBox4.Text = "Sucuk ";
            checkBox4.UseVisualStyleBackColor = true;
            // 
            // checkBox3
            // 
            checkBox3.AutoSize = true;
            checkBox3.Location = new Point(21, 66);
            checkBox3.Name = "checkBox3";
            checkBox3.Size = new Size(64, 24);
            checkBox3.TabIndex = 2;
            checkBox3.Text = "Sosis";
            checkBox3.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Location = new Point(144, 36);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(72, 24);
            checkBox2.TabIndex = 1;
            checkBox2.Text = "Salam";
            checkBox2.UseVisualStyleBackColor = true;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(21, 36);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(122, 24);
            checkBox1.TabIndex = 0;
            checkBox1.Text = "Dana Jambon";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(64, 78);
            label1.Name = "label1";
            label1.Size = new Size(46, 20);
            label1.TabIndex = 5;
            label1.Text = "Ebat :";
            // 
            // nudAdet
            // 
            nudAdet.Location = new Point(120, 555);
            nudAdet.Name = "nudAdet";
            nudAdet.Size = new Size(185, 27);
            nudAdet.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(66, 557);
            label2.Name = "label2";
            label2.Size = new Size(48, 20);
            label2.TabIndex = 7;
            label2.Text = "Adet :";
            // 
            // txtTutar
            // 
            txtTutar.Location = new Point(501, 556);
            txtTutar.Name = "txtTutar";
            txtTutar.Size = new Size(166, 27);
            txtTutar.TabIndex = 8;
            txtTutar.TextChanged += txtTutar_TextChanged;
            // 
            // btnHesapla
            // 
            btnHesapla.BackColor = SystemColors.ControlDark;
            btnHesapla.Location = new Point(322, 550);
            btnHesapla.Name = "btnHesapla";
            btnHesapla.Size = new Size(113, 39);
            btnHesapla.TabIndex = 9;
            btnHesapla.Text = "Hesapla";
            btnHesapla.UseVisualStyleBackColor = false;
            btnHesapla.Click += btnHesapla_Click;
            // 
            // btnSepeteEkle
            // 
            btnSepeteEkle.BackColor = SystemColors.ControlDark;
            btnSepeteEkle.Location = new Point(691, 552);
            btnSepeteEkle.Name = "btnSepeteEkle";
            btnSepeteEkle.Size = new Size(164, 35);
            btnSepeteEkle.TabIndex = 10;
            btnSepeteEkle.Text = "Sepete Ekle";
            btnSepeteEkle.UseVisualStyleBackColor = false;
            btnSepeteEkle.Click += btnSepeteEkle_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(445, 561);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 11;
            label3.Text = "Tutar :";
            // 
            // lblToplamTutar
            // 
            lblToplamTutar.AutoSize = true;
            lblToplamTutar.Location = new Point(961, 562);
            lblToplamTutar.Name = "lblToplamTutar";
            lblToplamTutar.Size = new Size(104, 20);
            lblToplamTutar.TabIndex = 12;
            lblToplamTutar.Text = "Toplam Tutar :";
            // 
            // btnSiparişOnayla
            // 
            btnSiparişOnayla.Location = new Point(947, 594);
            btnSiparişOnayla.Name = "btnSiparişOnayla";
            btnSiparişOnayla.Size = new Size(140, 29);
            btnSiparişOnayla.TabIndex = 13;
            btnSiparişOnayla.Text = "Siparişi Onayla";
            btnSiparişOnayla.UseVisualStyleBackColor = true;
            btnSiparişOnayla.Click += btnSiparişOnayla_Click;
            // 
            // listBoxSepet
            // 
            listBoxSepet.FormattingEnabled = true;
            listBoxSepet.Location = new Point(379, 102);
            listBoxSepet.Name = "listBoxSepet";
            listBoxSepet.Size = new Size(696, 424);
            listBoxSepet.TabIndex = 14;
            listBoxSepet.SelectedIndexChanged += listBoxSepet_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.BackColor = SystemColors.ControlDarkDark;
            label4.Font = new Font("Lucida Console", 24F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label4.Location = new Point(2, 9);
            label4.Name = "label4";
            label4.Size = new Size(1133, 50);
            label4.TabIndex = 15;
            label4.Text = "PİZZA OTOMASYONU";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(1158, 635);
            Controls.Add(label4);
            Controls.Add(listBoxSepet);
            Controls.Add(btnSiparişOnayla);
            Controls.Add(lblToplamTutar);
            Controls.Add(label3);
            Controls.Add(btnSepeteEkle);
            Controls.Add(btnHesapla);
            Controls.Add(txtTutar);
            Controls.Add(label2);
            Controls.Add(nudAdet);
            Controls.Add(label1);
            Controls.Add(grpMalzemeler);
            Controls.Add(rbKalınKenar);
            Controls.Add(rbİnceKenar);
            Controls.Add(listPizzalar);
            Controls.Add(cmbEbat);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            grpMalzemeler.ResumeLayout(false);
            grpMalzemeler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudAdet).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbEbat;
        private ListBox listPizzalar;
        private RadioButton rbİnceKenar;
        private RadioButton rbKalınKenar;
        private GroupBox grpMalzemeler;
        private CheckBox checkBox6;
        private CheckBox checkBox5;
        private CheckBox checkBox4;
        private CheckBox checkBox3;
        private CheckBox checkBox2;
        private CheckBox checkBox1;
        private Label label1;
        private CheckBox checkBox10;
        private CheckBox checkBox9;
        private CheckBox checkBox8;
        private CheckBox checkBox7;
        private NumericUpDown nudAdet;
        private Label label2;
        private TextBox txtTutar;
        private Button btnHesapla;
        private Button btnSepeteEkle;
        private Label label3;
        private Label lblToplamTutar;
        private Button btnSiparişOnayla;
        private ListBox listBoxSepet;
        private Label label4;
    }
}

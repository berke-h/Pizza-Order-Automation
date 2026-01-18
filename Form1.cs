using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace pizza
{
    public partial class Form1 : Form
    {
        private int toplamSiparisAdedi = 0;
        private double toplamSiparisTutari = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            if (listPizzalar.SelectedItem == null || cmbEbat.SelectedItem == null || nudAdet.Value == 0)
            {
                MessageBox.Show("Lütfen tüm seçimleri yapýnýz ve adet giriniz!", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Dictionary<string, double> pizzaFiyatlarý = new Dictionary<string, double>
            {
                { "Klasik", 140 }, { "Karýþýk", 170 }, { "Turkish", 200 },
                { "Tuna", 210 }, { "Akdeniz", 220 }, { "Karadeniz", 230 }
            };

            Dictionary<string, double> ebatCarpan = new Dictionary<string, double>
            {
                { "Küçük", 1.25 }, { "Orta", 1.5 }, { "Büyük", 1.75 }, { "Maxi", 2.0 }
            };

            double pizzaFiyat = pizzaFiyatlarý[listPizzalar.SelectedItem.ToString()];
            double ebatFaktor = ebatCarpan[cmbEbat.SelectedItem.ToString()];
            double toplamFiyat = pizzaFiyat * ebatFaktor;

            if (rbKalýnKenar.Checked)
                toplamFiyat += 20;

            toplamFiyat *= (double)nudAdet.Value;

            txtTutar.Text = toplamFiyat.ToString("C", new CultureInfo("tr-TR"));
        }

        private void btnSepeteEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTutar.Text))
            {
                MessageBox.Show("Lütfen önce hesaplama yapýnýz!", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ebat = cmbEbat.SelectedItem.ToString();
            string pizza = listPizzalar.SelectedItem.ToString();
            string kenar = rbÝnceKenar.Checked ? "Ýnce Kenar" : "Kalýn Kenar";

            string temizTutar = txtTutar.Text.Replace("?", "").Trim();
            double tutar = double.Parse(temizTutar, NumberStyles.Any, CultureInfo.GetCultureInfo("tr-TR"));

            int adet = (int)nudAdet.Value;

            string malzemeler = "";
            foreach (CheckBox cb in grpMalzemeler.Controls.OfType<CheckBox>())
            {
                if (cb.Checked)
                    malzemeler += cb.Text + ",";
            }
            malzemeler = malzemeler.TrimEnd(',');

            toplamSiparisAdedi += adet;
            toplamSiparisTutari += tutar;

            lblToplamTutar.Text = toplamSiparisTutari.ToString("C2");

            string sepetUrunu = cmbEbat.SelectedItem.ToString() + ", " +
                                 listPizzalar.SelectedItem.ToString() + ", " +
                                 kenar + ", " +
                                 malzemeler + " x" +
                                 adet.ToString() + " - " +
                                 tutar.ToString("C2");
            listBoxSepet.Items.Add(sepetUrunu);
        }

        private void btnSipariþOnayla_Click(object sender, EventArgs e)
        {
            if (listBoxSepet.Items.Count == 0)
            {
                MessageBox.Show("Sepetiniz boþ! Lütfen sipariþ ekleyiniz.", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Toplam Sipariþ Adediniz: " + toplamSiparisAdedi.ToString() +
                "\nToplam Sipariþ Tutarýnýz: " + toplamSiparisTutari.ToString("C2"),
                "Sipariþ Onaylandý", MessageBoxButtons.OK, MessageBoxIcon.Information);

            listBoxSepet.Items.Clear();
            toplamSiparisAdedi = 0;
            toplamSiparisTutari = 0;
            lblToplamTutar.Text = "0?";
        }

        private void listBoxSepet_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtTutar_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

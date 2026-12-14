using System;
using System.Windows.Forms;

namespace Find_Word
{
    public partial class Form1 : Form
    {
        string[] sozBanki = { "telefon", "oyun", "seher", "dag", "defter", "deniz", "ayna", "saat" };
        string gizliSoz = "";
        char[] acilanHerfler = Array.Empty<char>();
        int can = 3;
        Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
            OyunuBaslat();
        }

        void OyunuBaslat()
        {
            can = 3;
            gizliSoz = sozBanki[rnd.Next(sozBanki.Length)];
            acilanHerfler = new char[gizliSoz.Length];

            for (int i = 0; i < gizliSoz.Length; i++)
            {
                acilanHerfler[i] = '_';
            }

            EkraniYenile();
        }

        void EkraniYenile()
        {
            lblGizliSoz.Text = string.Join(" ", acilanHerfler);
            lblCanSayi.Text = can.ToString();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnYoxlaHerf_Click(object sender, EventArgs e)
        {
            string giris = txtHerfGiris.Text.Trim().ToLower();
            txtHerfGiris.Clear();
            txtHerfGiris.Focus();

            if (giris.Length != 1)
            {
                MessageBox.Show("Zəhmət olmasa yalnız 1 hərf daxil edin.");
                return;
            }

            char herf = giris[0];
            bool tapildi = false;

            for (int i = 0; i < gizliSoz.Length; i++)
            {
                if (gizliSoz[i] == herf)
                {
                    acilanHerfler[i] = herf;
                    tapildi = true;
                }
            }

            if (!tapildi)
            {
                can--;
            }

            EkraniYenile();

            if (!new string(acilanHerfler).Contains("_"))
            {
                MessageBox.Show("Təbriklər! Sözü tapdınız: " + gizliSoz);
                OyunuBaslat();
            }
            else if (can <= 0)
            {
                MessageBox.Show("Uduzdunuz! Gizli söz: " + gizliSoz);
                OyunuBaslat();
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Otobus_Otomasyonu
{
    public partial class CekSenet : Form
    {
        public CekSenet()
        {
            InitializeComponent();
        }
        Otobus_OtomasyonuEntities1 db=new Otobus_OtomasyonuEntities1();
        private void CekSenet_Load(object sender, EventArgs e)
        {
            listele();
        }
        public void listele()
        {
            var degerler = from x in db.TBLCEKSENETT
                           select new
                           {
                               x.CEKID,
                               x.TBLFIRMALAR.FIRMAADI,
                               x.YAZMATARIHI,
                               x.ODEMETARIHI,
                               x.TUTAR,
                               TÜR = x.TUR == "Çek" ? "ÇEK" : "SENET",
                               DURUM = x.DURUM == false ? "ÖDENMEDİ" : "ÖDENDİ"
                           };
            dataGridView1.DataSource = degerler.OrderByDescending(z => z.CEKID).ToList();

            textBox3.Text = degerler.Sum(z => z.TUTAR).ToString();
        }
        int secilenid;
        int firmaid;

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilensatir = dataGridView1.SelectedCells[0].RowIndex;

            secilenid = Convert.ToInt32(dataGridView1.Rows[secilensatir].Cells[0].Value.ToString());

            var hangikayit = db.TBLCEKSENETT.Find(secilenid);

            label4.Text = hangikayit.TBLFIRMALAR.FIRMAADI;

            firmaid = Convert.ToInt32(hangikayit.FIRMAID);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //aktif firma ödenenler
            string tur = "";
            if (radioButton1.Checked) tur = "Çek";
            if (radioButton2.Checked) tur = "Snt";

            var degerler = from x in db.TBLCEKSENETT
                           where x.FIRMAID == firmaid & x.DURUM == true && x.TUR == tur
                           select new
                           {
                               x.CEKID,
                               x.TBLFIRMALAR.FIRMAADI,
                               x.YAZMATARIHI,
                               x.ODEMETARIHI,
                               x.TUTAR,
                               TÜR = x.TUR == "Çek" ? "ÇEK" : "SENET",
                               DURUM = x.DURUM == false ? "ÖDENMEDİ" : "ÖDENDİ"
                           };
            dataGridView1.DataSource = degerler.OrderByDescending(z => z.CEKID).ToList();

            textBox3.Text = degerler.Sum(z => z.TUTAR).ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //aktif firma ödenenler
            string tur = "";
            if (radioButton1.Checked) tur = "Çek";
            if (radioButton2.Checked) tur = "Snt";

            var degerler = from x in db.TBLCEKSENETT
                           where x.FIRMAID == firmaid & x.DURUM == true && x.TUR == tur
                           select new
                           {
                               x.CEKID,
                               x.TBLFIRMALAR.FIRMAADI,
                               x.YAZMATARIHI,
                               x.ODEMETARIHI,
                               x.TUTAR,
                               TÜR = x.TUR == "Çek" ? "ÇEK" : "SENET",
                               DURUM = x.DURUM == false ? "ÖDENMEDİ" : "ÖDENDİ"
                           };
            dataGridView1.DataSource = degerler.OrderByDescending(z => z.CEKID).ToList();

            textBox3.Text = degerler.Sum(z => z.TUTAR).ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //bu gün ödenecekler

            DateTime bugun = Convert.ToDateTime(DateTime.Now.ToShortDateString());

            var degerler = from x in db.TBLCEKSENETT
                           where x.DURUM == false && DbFunctions.TruncateTime(x.ODEMETARIHI) == bugun
                           select new
                           {
                               x.CEKID,
                               x.TBLFIRMALAR.FIRMAADI,
                               x.YAZMATARIHI,
                               x.ODEMETARIHI,
                               x.TUTAR,
                               TÜR = x.TUR == "Çek" ? "ÇEK" : "SENET",
                               DURUM = x.DURUM == false ? "ÖDENMEDİ" : "ÖDENDİ"
                           };
            dataGridView1.DataSource = degerler.OrderByDescending(z => z.CEKID).ToList();

            textBox3.Text = degerler.Sum(z => z.TUTAR).ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //yarın ödenecekler

            DateTime bugun = Convert.ToDateTime(DateTime.Now.ToShortDateString());

            DateTime yarin = bugun.AddDays(1);

            var degerler = from x in db.TBLCEKSENETT
                           where x.DURUM == false && DbFunctions.TruncateTime(x.ODEMETARIHI) == yarin
                           select new
                           {
                               x.CEKID,
                               x.TBLFIRMALAR.FIRMAADI,
                               x.YAZMATARIHI,
                               x.ODEMETARIHI,
                               x.TUTAR,
                               TÜR = x.TUR == "Çek" ? "ÇEK" : "SENET",
                               DURUM = x.DURUM == false ? "ÖDENMEDİ" : "ÖDENDİ"
                           };
            dataGridView1.DataSource = degerler.OrderByDescending(z => z.CEKID).ToList();

            textBox3.Text = degerler.Sum(z => z.TUTAR).ToString();
        }

        private void button5_Click(object sender, EventArgs e)
        {

            int silID = secilenid;
            var silinecekkayit = db.TBLCEKSENETT.Find(silID);
            DialogResult cevap = MessageBox.Show(silinecekkayit.CEKID + "   no lu kaydı silmek istediğinize emin misiniz?", "ÇEK / SENET SİL", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                db.TBLCEKSENETT.Remove(silinecekkayit);
                db.SaveChanges();
                MessageBox.Show("Kayıt Silindi");
                listele();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            listele();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            var kayit = db.TBLCEKSENETT.Find(secilenid);
            kayit.DURUM = true;
            db.SaveChanges();
            MessageBox.Show(secilenid + " no lu kayıt ÖDENDİ olarak güncellendi");
            listele();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            var kayit = db.TBLCEKSENETT.Find(secilenid);
            kayit.DURUM = false;
            db.SaveChanges();
            MessageBox.Show(secilenid + " no lu kayıt ÖDENMEDİ olarak güncellendi");
            listele();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            CEKSENETYAZ fr = new CEKSENETYAZ();
            fr.TopLevel = false;
            Form1 fm = Application.OpenForms["Form1"] as Form1;
            Panel pnl = fm.Controls["panel1"] as Panel;

            fr.TopMost = true;
            fr.Show();
            pnl.Controls.Add(fr);
            fr.BringToFront();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            string tur = "";
            if (radioButton1.Checked) tur = "Çek";
            if (radioButton2.Checked) tur = "Snt";

            var degerler = from x in db.TBLCEKSENETT

                           where x.ODEMETARIHI >= dateTimePicker1.Value && x.ODEMETARIHI <= dateTimePicker2.Value && x.TUR == tur
                           select new
                           {
                               x.CEKID,
                               x.TBLFIRMALAR.FIRMAADI,
                               x.YAZMATARIHI,
                               x.ODEMETARIHI,
                               x.TUTAR,
                               TÜR = x.TUR == "Çek" ? "ÇEK" : "SENET",
                               DURUM = x.DURUM == false ? "ÖDENMEDİ" : "ÖDENDİ"
                           };
            dataGridView1.DataSource = degerler.OrderByDescending(z => z.CEKID).ToList();

            textBox3.Text = degerler.Sum(z => z.TUTAR).ToString();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}

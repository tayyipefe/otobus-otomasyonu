using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Otobus_Otomasyonu
{
    public partial class CEK_SENET : Form
    {
        Otobus_OtomasyonuEntities1 db = new Otobus_OtomasyonuEntities1();
        public CEK_SENET()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        void cekgetir()
        {
            var degerler = from x in db.TBLCEKSENETT
                           where x.DURUM == true
                           select new
                           {
                               x.CEKID,
                               x.ISLEM,
                               x.FIRMAADI,
                               x.TUR,
                               x.YAZMATARIHI,
                               x.ODEMETARIHI,
                               x.CEKSENETNO

                           };
            dataGridView1.DataSource = degerler.ToList();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            var degerler = db.TBLCEKSENETT.Where(s => s.FIRMAADI.Contains(textBox1.Text));
            dataGridView1.DataSource = degerler.ToList();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            var degerler = from x in db.TBLCEKSENETT
                           where x.ODEMETARIHI >= dateTimePicker3.Value && x.ODEMETARIHI <= dateTimePicker1.Value
                           select new
                           {
                               x.CEKID,
                               x.FIRMAADI,
                               x.TUR,
                               x.YAZMATARIHI,
                               x.ODEMETARIHI,
                               x.CEKSENETNO



                           };
            dataGridView1.DataSource = degerler.OrderByDescending(x => x.CEKID).ToList();
        }
        void getir()
        {
            var degerler = db.TBLCEKSENETT;
        }
        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                var degerler = from x in db.TBLCEKSENETT
                               where x.DURUM == true
                               select new
                               {
                                   x.CEKID,
                                   x.CEKSENETNO,
                                   x.YAZMATARIHI,
                                   x.ODEMETARIHI,
                                   x.TUR,
                                   x.TUTAR
                                   //Durum = x.Durum == false ? "ÖDENMEDİ" : "ÖDENDİ"
                               };
                dataGridView1.DataSource = degerler.ToList();
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                var degerler = from x in db.TBLCEKSENETT
                               where x.DURUM == false
                               select new
                               {
                                   x.CEKID,
                                   x.CEKSENETNO,
                                   x.YAZMATARIHI,
                                   x.ODEMETARIHI,
                                   x.TUR,
                                   x.TUTAR
                                   //Durum = x.Durum == false ? "ÖDENMEDİ" : "ÖDENDİ"
                               };
                dataGridView1.DataSource = degerler.ToList();
            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton3.Checked)
            {
                var degerler = from x in db.TBLCEKSENETT

                               select new
                               {
                                   x.CEKID,
                                   x.CEKSENETNO,
                                   x.YAZMATARIHI,
                                   x.ODEMETARIHI,
                                   x.TUR,
                                   x.TUTAR
                                   //Durum = x.Durum == false ? "ÖDENMEDİ" : "ÖDENDİ"
                               };
                dataGridView1.DataSource = degerler.ToList();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            var degerler = from x in db.TBLCEKSENETT
                           where x.DURUM == true
                           select new
                           {
                               x.CEKID,
                               x.CEKSENETNO,
                               x.YAZMATARIHI,
                               x.ODEMETARIHI,
                               x.TUR,
                               x.TUTAR
                               //Durum = x.Durum == false ? "ÖDENMEDİ" : "ÖDENDİ"
                           };
            dataGridView1.DataSource = degerler.ToList();
        }

        private void button5_Click(object sender, EventArgs e)
        {

            var degerler = from x in db.TBLCEKSENETT
                           where x.DURUM == false
                           select new
                           {
                               x.CEKID,
                               x.CEKSENETNO,
                               x.YAZMATARIHI,
                               x.ODEMETARIHI,
                               x.TUR,
                               x.TUTAR
                               //Durum = x.Durum == false ? "ÖDENMEDİ" : "ÖDENDİ"
                           };
            dataGridView1.DataSource = degerler.ToList();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            var degerler = from x in db.TBLCEKSENETT
                           where x.DURUM == true
                           select new
                           {

                               x.CEKID,
                               ÖdemeDurumu = x.ISLEM,
                               x.CEKSENETNO,
                               x.YAZMATARIHI,
                               x.ODEMETARIHI,
                               x.TUR,
                               x.TUTAR
                               //Durum = x.Durum == false ? "ÖDENMEDİ" : "ÖDENDİ"
                           };
            dataGridView1.DataSource = degerler.ToList();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            var degerler = from x in db.TBLCEKSENETT
                           where x.DURUM == false
                           select new
                           {
                               x.CEKID,
                               ÖdemeDurumu = x.ISLEM,
                               x.CEKSENETNO,
                               x.YAZMATARIHI,
                               x.ODEMETARIHI,
                               x.TUR,
                               x.TUTAR
                               //Durum = x.Durum == false ? "ÖDENMEDİ" : "ÖDENDİ"
                           };
            dataGridView1.DataSource = degerler.ToList();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            cekgetir();
        }

        private void button3_Click(object sender, EventArgs e)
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

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("Aktif kaydı silmek istediğinize emin misiniz?",
               "Çek/Senet Silme", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                var pPersonel = db.TBLCEKSENETT.Find(Convert.ToInt32(label2.Text));
                db.TBLCEKSENETT.Remove(pPersonel);
                db.SaveChanges();
                MessageBox.Show(" Silinmiştir");

            }
            else
            {
                MessageBox.Show("Kayıt Silme İşleminiz İptal Edilmiştir");
            }
            cekgetir();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var Güncellenmiş_Personel = db.TBLCEKSENETT.Find(Convert.ToInt32(label2.Text));
            Güncellenmiş_Personel.DURUM = true;
            Güncellenmiş_Personel.ISLEM = "Para Ödendi";
            db.SaveChanges();
            MessageBox.Show("Ödenmiştir");
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;
            int secilenıd = Convert.ToInt32(dataGridView1.Rows[secilen].Cells[0].Value.ToString());
            var bukim = db.TBLCEKSENETT.Find(secilenıd);
            label2.Text = bukim.CEKID.ToString();
        }

        private void CEK_SENET_Load(object sender, EventArgs e)
        {
            var ilkkayit = db.TBLCEKSENETT.OrderBy(x => x.CEKID).FirstOrDefault();
            label3.Text = ilkkayit.CEKSENETNO.ToString();
        }

        private void dataGridView1_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            int secilensatir = dataGridView1.SelectedCells[0].RowIndex;
            int secilenperdis = Convert.ToInt32(dataGridView1.Rows[secilensatir].Cells[0].Value.ToString());
            var bukim = db.TBLCEKSENETT.Find();
            label3.Text = bukim.CEKSENETNO.ToString();
        }
    }
}

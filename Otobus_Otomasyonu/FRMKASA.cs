using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Otobus_Otomasyonu
{
    public partial class FRMKASA : Form
    {
        Otobus_OtomasyonuEntities3 db = new Otobus_OtomasyonuEntities3();
        public FRMKASA()
        {
            InitializeComponent();
        }
        public void gidergetir()
        {
            var giderler = from x in db.TBLGIDER
                           select new
                           {
                               x.ID,
                               x.TARIH,
                               x.ACIKLAMA,
                               x.TUTAR
                           };
            dataGridView2.DataSource = giderler.ToList();
            textBox3.Text = giderler.Sum(x => x.TUTAR).ToString();
        }
        public void gelirgetir()
        {
            var gelirler = from x in db.TBLGELIR
                           select new
                           {
                               x.ID,
                               x.TARIH,
                               x.ACIKLAMA,
                               x.TUTAR
                           };
            dataGridView1.DataSource = gelirler.ToList();
            textBox11.Text = gelirler.Sum(x => x.TUTAR).ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            TBLGELIR yeni = new TBLGELIR();
            yeni.ACIKLAMA = tbaciklama.Text;
            yeni.TUTAR = Convert.ToDecimal(textBox1.Text);
            yeni.TARIH = Convert.ToDateTime(dateTimePicker1.Value.ToShortDateString());
            db.TBLGELIR.Add(yeni);
            db.SaveChanges();
            MessageBox.Show("Kaydedildi");
            gelirgetir();   
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void FRMKASA_Load(object sender, EventArgs e)
        {
            gelirgetir();
            gidergetir();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            TBLGIDER yeni = new TBLGIDER();
            yeni.ACIKLAMA = textBox6.Text;
            yeni.TUTAR = Convert.ToDecimal(textBox5.Text);
            yeni.TARIH = Convert.ToDateTime(dateTimePicker6.Value.ToShortDateString());
            db.TBLGIDER.Add(yeni);
            db.SaveChanges();
            MessageBox.Show("Kaydedildi");
            gidergetir();
        }

        private void dateTimePicker3_ValueChanged(object sender, EventArgs e)
        {
            var degerler = from x in db.TBLGELIR

                           where x.TARIH >= dateTimePicker2.Value && x.TARIH <= dateTimePicker3.Value
                           select new
                           {
                               x.ID,
                               x.TARIH,
                               x.ACIKLAMA,
                               x.TUTAR
                           };
            dataGridView1.DataSource = degerler.OrderByDescending(z => z.ID).ToList();
            textBox11.Text = degerler.Sum(z => z.TUTAR).ToString();
        }

        private void dateTimePicker5_ValueChanged(object sender, EventArgs e)
        {
            var degerler = from x in db.TBLGIDER


                           where x.TARIH >= dateTimePicker4.Value && x.TARIH <= dateTimePicker5.Value
                           select new
                           {
                               x.ID,
                               x.TARIH,
                               x.ACIKLAMA,
                               x.TUTAR
                           };
            dataGridView2.DataSource = degerler.OrderByDescending(z => z.ID).ToList();
            textBox3.Text = degerler.Sum(z => z.TUTAR).ToString();
        }
    }
}

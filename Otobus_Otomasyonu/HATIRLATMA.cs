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
    public partial class HATIRLATMA : Form
    {
        Otobus_OtomasyonuEntities3 db = new Otobus_OtomasyonuEntities3();
        public HATIRLATMA()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
                
            TBLHATIRLATMA yeni = new TBLHATIRLATMA();
            yeni.KAYITTARIHI = Convert.ToDateTime(dateTimePicker5.Text);
            yeni.HATIRLATMATARIHI = Convert.ToDateTime(dateTimePicker1.Text);
            yeni.DURUM = true;

            yeni.HATIRLATMAMESAJI = textBox1.Text;


           
            db.TBLHATIRLATMA.Add(yeni);
            db.SaveChanges();
            MessageBox.Show("Eklendim");
            hatırlatmagetir();
        }
        void hatırlatmagetir()
        {
            var degerler = from x in db.TBLHATIRLATMA
                           where x.DURUM == true
                           select new
                           {

                               x.HATIRLATMAID,
                               x.KAYITTARIHI,
                               x.HATIRLATMATARIHI,
                               x.HATIRLATMAMESAJI,



                           };
            dataGridView1.DataSource = degerler.ToList();
        }

        private void HATIRLATMA_Load(object sender, EventArgs e)
        {
            hatırlatmagetir();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var hatırlatmaduzelt = db.TBLHATIRLATMA.Find(Convert.ToInt32(label5.Text));



            hatırlatmaduzelt.HATIRLATMAMESAJI = textBox1.Text;

            db.SaveChanges();
            MessageBox.Show("Düzeltim");
            hatırlatmagetir();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("Bu Hatırlatmayı Silmek İstediğinize Emin Misiniz ?? ", "Hatırlatma Silme", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap == DialogResult.Yes)
            {
                var SilinecekHatırlatma = db.TBLHATIRLATMA.Find(Convert.ToInt32(label5.Text));
                SilinecekHatırlatma.DURUM = false;
                db.TBLHATIRLATMA.Remove(SilinecekHatırlatma);
                db.SaveChanges();
                MessageBox.Show("Hatırlatma Silinmiştir ");
                hatırlatmagetir();

            }
            else
            {
                MessageBox.Show("Emin Olmadan Kayıt Silmeye Çalışmayınız :)");
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;

            int secilenid = Convert.ToInt32(dataGridView1.Rows[secilen].Cells[0].Value.ToString());

            var bukim = db.TBLHATIRLATMA.Find(secilenid);

            label5.Text = bukim.HATIRLATMAID.ToString();
            dateTimePicker5.Text = bukim.KAYITTARIHI.ToString();
            dateTimePicker1.Text = bukim.HATIRLATMATARIHI.ToString();
            textBox1.Text = bukim.HATIRLATMAMESAJI;

        }

        private void button4_Click(object sender, EventArgs e)
        {
            TBLHATIRLATMA yeni = new TBLHATIRLATMA();
            yeni.KAYITTARIHI = Convert.ToDateTime(dateTimePicker5.Text);
            yeni.HATIRLATMATARIHI = Convert.ToDateTime(dateTimePicker1.Text);
            yeni.DURUM = true;

            yeni.HATIRLATMAMESAJI = textBox1.Text;



            db.TBLHATIRLATMA.Add(yeni);
            db.SaveChanges();
            MessageBox.Show("Eklendim");
            hatırlatmagetir();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            var hatırlatmaduzelt = db.TBLHATIRLATMA.Find(Convert.ToInt32(label5.Text));



            hatırlatmaduzelt.HATIRLATMAMESAJI = textBox1.Text;

            db.SaveChanges();
            MessageBox.Show("Düzeltim");
            hatırlatmagetir();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("Bu Hatırlatmayı Silmek İstediğinize Emin Misiniz ?? ", "Hatırlatma Silme", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap == DialogResult.Yes)
            {
                var SilinecekHatırlatma = db.TBLHATIRLATMA.Find(Convert.ToInt32(label5.Text));
                SilinecekHatırlatma.DURUM = false;
                db.TBLHATIRLATMA.Remove(SilinecekHatırlatma);
                db.SaveChanges();
                MessageBox.Show("Hatırlatma Silinmiştir ");
                hatırlatmagetir();

            }
            else
            {
                MessageBox.Show("Emin Olmadan Kayıt Silmeye Çalışmayınız :)");
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Otobus_Otomasyonu
{
    public partial class KASA : Form
    {
        Otobus_OtomasyonuEntities3 db =new Otobus_OtomasyonuEntities3();
        public KASA()
        {
            InitializeComponent();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            var degerler = from x in db.TBLKASA
                           where x.TARIH >= dateTimePicker1.Value && x.TARIH <= dateTimePicker2.Value
                           select new
                           {
                               x.ID,
                               //x.NETGIRDI,
                               //x.NETCIKTI,
                               //x.NETDURUM,
                               //x.GIRDI,
                               //x.CIKTI,
                               x.TARIH,
                               x.GIREBILECEKMIKTAR,
                               x.EKLENECEKKISIM,
                               x.ACIKLAMA


                           };
            dataGridView1.DataSource = degerler.OrderByDescending(x => x.ID).ToList();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            var degerler = db.TBLKASA.Where(s => s.EKLENECEKKISIM.Contains(textBox4.Text));
            dataGridView1.DataSource = degerler.ToList();
        }
        public void kasaagetir()
        {
            var degerler = from x in db.TBLKASA
                           select new
                           {
                               x.TOTEL,
                               x.ACIKLAMA
                           };
            dataGridView2.DataSource = degerler.ToList();
            textBox4.Text = degerler.Sum(x => x.TOTEL).ToString();

        }
        public void kasagetir()
        {
            var degerler = from x in db.TBLKASA
                           select new
                           {

                               x.ID,
                        
                               x.TARIH,
                               x.TOTEL,
                               x.EKLENECEKKISIM,
                               x.ACIKLAMA

                           };
            dataGridView1.DataSource = degerler.ToList();
            textBox3.Text = degerler.Sum(x => x.TOTEL).ToString();
        }


        private void KASA_Load(object sender, EventArgs e)
        {
            kasagetir();
            kasaagetir();

            //var gelirler = db.TBLKASA.Where(x => x.DURUM == true).ToList();
            //dataGridView2.DataSource = gelirler;
            //textBox10.Text = gelirler.Sum(x => x.TOTEL).ToString();

            //var asd = db.TBLKASA.Where(x => x.DURUM == false).ToList();
            //dataGridView2.DataSource = asd;
            //textBox3.Text = asd.Sum(x => x.TOTEL).ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            decimal s1 = Convert.ToDecimal(textBox3.Text);
            decimal s3 = Convert.ToDecimal(textBox4.Text);

            decimal toplam = s1 - s3;
            textBox6.Text = toplam.ToString();
            textBox5.Text = toplam.ToString();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;
            int secilenıd = Convert.ToInt32(dataGridView1.Rows[secilen].Cells[0].Value.ToString());
            var bukim = db.TBLKASA.Find(secilenıd);

            textBox6.Text = bukim.GIREBILECEKMIKTAR;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ParaGirisi fr = new ParaGirisi();
            fr.TopLevel = false;
            Form1 fm = Application.OpenForms["Form1"] as Form1;
            Panel pnl = fm.Controls["panel1"] as Panel;
            fr.TopMost = true;
            fr.Show();
            pnl.Controls.Add(fr);
            fr.BringToFront();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ParaCikisi fr = new ParaCikisi();
            fr.TopLevel = false;
            Form1 fm = Application.OpenForms["Form1"] as Form1;
            Panel pnl = fm.Controls["panel1"] as Panel;
            fr.TopMost = true;
            fr.Show();
            pnl.Controls.Add(fr);
            fr.BringToFront();
        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {
         
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
             
        }
    }
}

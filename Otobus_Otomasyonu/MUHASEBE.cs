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
    public partial class MUHASEBE : Form
    {
        Otobus_OtomasyonuEntities3 db = new Otobus_OtomasyonuEntities3();
        public MUHASEBE()
            
        {
            InitializeComponent();
        }

        private void MUHASEBE_Load(object sender, EventArgs e)
        {
            muhasabegelır();
            muhasabegıder();
            decimal TOPLAM = Convert.ToDecimal(db.TBLMUHASEBE.Sum(x => x.TOPLAMGIDER));
            decimal toplamm = Convert.ToDecimal(db.TBLMUHASEBE.Sum(x => x.TOPLAMGELIR));

            textBox1.Text = TOPLAM.ToString();
            textBox2.Text = toplamm.ToString();
        }
        void muhasabegelır()
        {
            var degerler = from x in db.TBLMUHASEBE
                           where x.DURUM == true
                           select new
                           {
                               x.MUHASEBEID,
                               x.TOPLAMGELIR,
                               x.FIRMAID,
                               x.TARIH


                           };
            dataGridView1.DataSource = degerler.ToList();
        }
        void muhasabegıder()
        {
            var degerler = from x in db.TBLMUHASEBE
                           where x.DURUM == true
                           select new
                           {
                               x.MUHASEBEID,
                               x.TOPLAMGIDER,
                               x.FIRMAID,
                               x.TARIH




                           };
            dataGridView2.DataSource = degerler.ToList();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var degerler = from x in db.TBLMUHASEBE
                           where x.TARIH >= dateTimePicker1.Value && x.TARIH <= dateTimePicker2.Value
                           select new
                           {
                               x.MUHASEBEID,
                               x.TOPLAMGELIR,
                               x.FIRMAID,
                               x.TARIH


                           };
            dataGridView1.DataSource = degerler.OrderByDescending(x => x.MUHASEBEID).ToList();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            var degerler = from x in db.TBLMUHASEBE
                           where x.TARIH >= dateTimePicker3.Value && x.TARIH <= dateTimePicker4.Value
                           select new
                           {
                               x.MUHASEBEID,
                               x.TOPLAMGIDER,
                               x.FIRMAID,
                               x.TARIH


                           };
            dataGridView2.DataSource = degerler.OrderByDescending(x => x.MUHASEBEID).ToList();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            var degerler = from x in db.TBLMUHASEBE
                           where x.TARIH >= dateTimePicker2.Value && x.TARIH <= dateTimePicker1.Value
                           select new
                           {
                               x.MUHASEBEID,
                               x.TOPLAMGELIR,
                               x.FIRMAID,
                               x.TARIH


                           };
            dataGridView1.DataSource = degerler.OrderByDescending(x => x.MUHASEBEID).ToList();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            var degerler = from x in db.TBLMUHASEBE
                           where x.TARIH >= dateTimePicker3.Value && x.TARIH <= dateTimePicker4.Value
                           select new
                           {
                               x.MUHASEBEID,
                               x.TOPLAMGIDER,
                               x.FIRMAID,
                               x.TARIH


                           };
            dataGridView2.DataSource = degerler.OrderByDescending(x => x.MUHASEBEID).ToList();

        }
    }
}

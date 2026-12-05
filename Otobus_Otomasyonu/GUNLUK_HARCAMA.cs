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
    public partial class GUNLUK_HARCAMA : Form
    {
        Otobus_OtomasyonuEntities3 db = new Otobus_OtomasyonuEntities3();
        public GUNLUK_HARCAMA()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var degerler = from x in db.TBLGUNLUK
                           where x.HARCAMATARIHI >= dateTimePicker2.Value && x.HARCAMATARIHI <= dateTimePicker1.Value
                           select new
                           {
                               x.ID,
                               x.HARCAMAYAPILANYER,
                               x.HARCAMATARIHI,
                               x.MIKTAR,
                               x.ACIKLAMA,
                               x.FIYAT


                           };
            dataGridView1.DataSource = degerler.OrderByDescending(x => x.ID).ToList();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
            Gunlukharcamayap fr = new Gunlukharcamayap();
            fr.TopLevel = false;
            Form1 fm = Application.OpenForms["Form1"] as Form1;
            Panel pnl = fm.Controls["panel1"] as Panel;
            fr.TopMost = true;
            fr.Show();
            pnl.Controls.Add(fr);
            fr.BringToFront();
            gunlukharcamagetir();
        }
        void gunlukharcamagetir()
        {
            var degerler = from x in db.TBLGUNLUK
                           where x.DURUM == true
                           select new
                           {


                               x.HARCAMAYAPILANYER,
                               x.HARCAMATARIHI,
                               x.MIKTAR,
                               x.ACIKLAMA,
                               x.FIYAT


                           };
            dataGridView1.DataSource = degerler.ToList();
            var toplamhareket = degerler.Sum(x => x.FIYAT);
            textBox1.Text = toplamhareket.ToString() + " ₺";
        }

        private void GUNLUK_HARCAMA_Load(object sender, EventArgs e)
        {
            gunlukharcamagetir();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            var degerler = from x in db.TBLGUNLUK
                           where x.HARCAMATARIHI >= dateTimePicker2.Value && x.HARCAMATARIHI <= dateTimePicker1.Value
                           select new
                           {
                               x.ID,
                               x.HARCAMAYAPILANYER,
                               x.HARCAMATARIHI,
                               x.MIKTAR,
                               x.ACIKLAMA,
                               x.FIYAT


                           };
            dataGridView1.DataSource = degerler.OrderByDescending(x => x.ID).ToList();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            var degerler = from x in db.TBLGUNLUK

                           where x.HARCAMATARIHI >= dateTimePicker1.Value && x.HARCAMATARIHI <= dateTimePicker2.Value
                           select new
                           {
                              
                               x.HARCAMAYAPILANYER,
                               x.HARCAMATARIHI,
                               x.MIKTAR,
                               x.ACIKLAMA,
                               x.FIYAT
                           };
            dataGridView1.DataSource = degerler.ToList();
        }
    }
}

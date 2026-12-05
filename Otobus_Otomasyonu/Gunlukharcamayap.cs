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
    public partial class Gunlukharcamayap : Form
    {
        Otobus_OtomasyonuEntities3 db = new Otobus_OtomasyonuEntities3();
        public Gunlukharcamayap()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            TBLGUNLUK m = new TBLGUNLUK();
            m.HARCAMAYAPILANYER = textBox1.Text;
            m.HARCAMATARIHI = Convert.ToDateTime(dateTimePicker1.Value.ToShortDateString());
            m.MIKTAR = Convert.ToInt32(textBox4.Text);

            m.ACIKLAMA = textBox2.Text;
            m.DURUM = true;
            m.FIYAT = Convert.ToInt32(textBox3.Text);
            db.TBLGUNLUK.Add(m);
            db.SaveChanges();

            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

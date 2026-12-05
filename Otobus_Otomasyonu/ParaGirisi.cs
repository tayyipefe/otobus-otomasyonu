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
    public partial class ParaGirisi : Form
    {
        Otobus_OtomasyonuEntities3 db =new Otobus_OtomasyonuEntities3 ();
        public ParaGirisi()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            TBLKASA po = new TBLKASA();
            po.TARIH = Convert.ToDateTime(dateTimePicker1.Value.ToShortDateString());
            //po.ParaGirişi = "Para Girişi Yapılmıştır";
            po.TOTEL = Convert.ToDecimal(textBox2.Text);
            po.EKLENECEKKISIM = textBox1.Text;
            po.ACIKLAMA = textBox4.Text;
            po.DURUM = true;
            po.PARAGIRISI = "250";
            po.PARACIKISI = "0";

            db.TBLKASA.Add(po);
            db.SaveChanges();
            MessageBox.Show("Para Girişi Yapıldı");
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

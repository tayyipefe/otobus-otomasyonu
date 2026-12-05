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
    public partial class CEKSENETYAZ : Form
    {
        Otobus_OtomasyonuEntities1 db = new Otobus_OtomasyonuEntities1();
        public CEKSENETYAZ()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            TBLCEKSENETT m = new TBLCEKSENETT();
            m.CEKSENETNO = Convert.ToInt32(textBox3.Text);

            m.YAZMATARIHI = Convert.ToDateTime(dateTimePicker1.Text);
            m.ODEMETARIHI = Convert.ToDateTime(dateTimePicker2.Text);
            m.TBLFIRMALAR.FIRMAADI = textBox2.Text;
            m.TUTAR = Convert.ToInt32(textBox1.Text);
            m.ACIKLAMA = textBox4.Text;






            if (radioButton1.Checked)
            {
                m.DURUM = true;
                m.TUR = "Çek";
            }
            else if (radioButton2.Checked)
            {
                m.DURUM = false;
                m.TUR = "Senet";
            }

            m.CEKDURUM = false;
            m.ISLEM = "Para Ödenmedi";

            db.TBLCEKSENETT.Add(m);
            db.SaveChanges();

            this.Close();
        }

        private void CEKSENETYAZ_Load(object sender, EventArgs e)
        {

        }
    }
}

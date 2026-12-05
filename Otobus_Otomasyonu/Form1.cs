using Otobus_Otomasyonu.STOK;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Otobus_Otomasyonu
{
    public partial class Form1 : Form
    {
        Otobus_OtomasyonuEntities3 db = new Otobus_OtomasyonuEntities3();
        public int kimkullaniyorID;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            PERSONEL fr = new PERSONEL();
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
            FIRMALAR pe = new FIRMALAR();
            pe.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MUSTERILER  pe = new MUSTERILER();
            pe.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            MUHASEBE pe = new MUHASEBE();
            pe.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            STOK_GIRISI pe = new STOK_GIRISI();
            pe.ShowDialog();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            BILET_SATIS pe = new BILET_SATIS();
            pe.ShowDialog();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            HATIRLATMA pe = new HATIRLATMA();
            pe.ShowDialog();
        }

        private void button7_Click(object sender, EventArgs e)
        {

            CekSenet pe = new CekSenet();
            pe.ShowDialog();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            GUNLUK_HARCAMA pe = new GUNLUK_HARCAMA();
            pe.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            KASA pe = new KASA();
            pe.ShowDialog();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            label1.Text = kimkullaniyorID.ToString();

            var kimbu = db.TBLADMIN.Find(kimkullaniyorID);
            label2.Text = kimbu.ADI + " " + kimbu.SOYADI + "  HOŞGELDİNİZ";

            //eğer 3 gün içersinde ödemeniz gereken çek/senet kaydınız varsa uyarı versin



            DateTime bugun = Convert.ToDateTime(DateTime.Now.ToShortDateString());

            DateTime ucgun = bugun.AddDays(3);

            var degerler = from x in db.TBLCEKSENETT
                           where x.DURUM == false && DbFunctions.TruncateTime(x.ODEMETARIHI) <= ucgun && DbFunctions.TruncateTime(x.ODEMETARIHI) >= bugun
                           select x;

            if (degerler.Count() > 0)
            {
                button13.Visible = true;
                button13.BackColor = Color.Red;
                button13.Text = "Son 3 gün içerisinde ödemeniz gereken ÇEK/SENET kayıtları var";
            }
        }
        

        private void txtadres_TextChanged(object sender, EventArgs e)
        {
            PERSONEL fr = new PERSONEL();
            fr.TopLevel = false;
            Form1 fm = Application.OpenForms["Form1"] as Form1;
            Panel pnl = fm.Controls["panel1"] as Panel;

            fr.TopMost = true;
            fr.Show();
            pnl.Controls.Add(fr);
            fr.BringToFront();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            FIRMALAR fr = new FIRMALAR();
            fr.TopLevel = false;
            Form1 fm = Application.OpenForms["Form1"] as Form1;
            Panel pnl = fm.Controls["panel1"] as Panel;

            fr.TopMost = true;
            fr.Show();
            pnl.Controls.Add(fr);
            fr.BringToFront();
        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            MUSTERILER fr = new MUSTERILER();
            fr.TopLevel = false;
            Form1 fm = Application.OpenForms["Form1"] as Form1;
            Panel pnl = fm.Controls["panel1"] as Panel;

            fr.TopMost = true;
            fr.Show();
            pnl.Controls.Add(fr);
            fr.BringToFront();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            FRMSTOKTANSATIS fr = new FRMSTOKTANSATIS();
            fr.TopLevel = false;
            Form1 fm = Application.OpenForms["Form1"] as Form1;
            Panel pnl = fm.Controls["panel1"] as Panel;

            fr.TopMost = true;
            fr.Show();
            pnl.Controls.Add(fr);
            fr.BringToFront();
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            FRMSTOKTAK fr = new FRMSTOKTAK();
            fr.TopLevel = false;
            Form1 fm = Application.OpenForms["Form1"] as Form1;
            Panel pnl = fm.Controls["panel1"] as Panel;

            fr.TopMost = true;
            fr.Show();
            pnl.Controls.Add(fr);
            fr.BringToFront();
        }

        private void button9_Click_1(object sender, EventArgs e)
        {
            BILET_SATIS fr = new BILET_SATIS();
            fr.TopLevel = false;
            Form1 fm = Application.OpenForms["Form1"] as Form1;
            Panel pnl = fm.Controls["panel1"] as Panel;

            fr.TopMost = true;
            fr.Show();
            pnl.Controls.Add(fr);
            fr.BringToFront();
        }

        private void button8_Click_1(object sender, EventArgs e)
        {
            CekSenet fr = new CekSenet();
            fr.TopLevel = false;
            Form1 fm = Application.OpenForms["Form1"] as Form1;
            Panel pnl = fm.Controls["panel1"] as Panel;

            fr.TopMost = true;
            fr.Show();
            pnl.Controls.Add(fr);
            fr.BringToFront();
        }

        private void button7_Click_1(object sender, EventArgs e)
        {
            GUNLUK_HARCAMA fr = new GUNLUK_HARCAMA();
            fr.TopLevel = false;
            Form1 fm = Application.OpenForms["Form1"] as Form1;
            Panel pnl = fm.Controls["panel1"] as Panel;

            fr.TopMost = true;
            fr.Show();
            pnl.Controls.Add(fr);
            fr.BringToFront();
        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            HATIRLATMA fr = new HATIRLATMA();
            fr.TopLevel = false;
            Form1 fm = Application.OpenForms["Form1"] as Form1;
            Panel pnl = fm.Controls["panel1"] as Panel;

            fr.TopMost = true;
            fr.Show();
            pnl.Controls.Add(fr);
            fr.BringToFront();
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            FRMKASA fr = new FRMKASA();
            fr.TopLevel = false;
            Form1 fm = Application.OpenForms["Form1"] as Form1;
            Panel pnl = fm.Controls["panel1"] as Panel;

            fr.TopMost = true;
            fr.Show();
            pnl.Controls.Add(fr);
            fr.BringToFront();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            CekSenet frm = new CekSenet();
            frm.uyari = 1;
            frm.TopLevel = false;
            panel1.Controls.Add(frm);
            frm.Show();
            frm.TopMost = true;
            frm.BringToFront();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

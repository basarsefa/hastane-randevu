using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HastaneRandevu
{
    public partial class FrmHastaDetay : Form
    {
        public FrmHastaDetay()
        {
            InitializeComponent();
        }

        public string tc;
        sqlbaglantisi bgl = new sqlbaglantisi();

        private void FrmHastaDetay_Load(object sender, EventArgs e)
        {
            
            SqlCommand komut = new SqlCommand("Select HastaAd,HastaSoyad From Tbl_Hastalar where HastaTC=@p1", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1",tc);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                string ad = dr[0].ToString().ToUpper(); // Adı büyük harflere çevir
                string soyad = dr[1].ToString().ToUpper(); // Soyadı büyük harflere çevir
                menuToolStripMenuItem.Text = ad + " " + soyad;

            }
            bgl.baglanti().Close();
        }

        

        private void BtnRandevularım_Click(object sender, EventArgs e)
        {
            frmAktifRandevu fr = new frmAktifRandevu();
            fr.tc = tc;
            fr.Show();
        }

        private void btnRandevuAl_Click(object sender, EventArgs e)
        {
            FrmRandevuAlma fr = new FrmRandevuAlma();
            fr.tcNo = tc;
            fr.Show();
        }

        

        private void KisiselBilgiMenu_Click(object sender, EventArgs e)
        {
            frmKisiselBilgi fr = new frmKisiselBilgi();
            fr.tcNo = tc;
            fr.Show();
        }

        private void RandevuAlMenu_Click(object sender, EventArgs e)
        {
            FrmRandevuAlma fr = new FrmRandevuAlma();
            fr.tcNo = tc;
            fr.Show();
        }

        private void RandevuIptalMenu_Click(object sender, EventArgs e)
        {
            frmAktifRandevu fr = new frmAktifRandevu();
            fr.tc = tc;
            fr.Show();
        }

        private void BilgileriDuzenleMenu_Click(object sender, EventArgs e)
        {
            frmBilgileriDuzenle fr = new frmBilgileriDuzenle();
            fr.tcNo = tc;
            fr.Show();
        }

        private void CikisMenu_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            frmRandevuAtama fr = new frmRandevuAtama();
            fr.Show();
        }
    }
}

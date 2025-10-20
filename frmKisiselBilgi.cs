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
    public partial class frmKisiselBilgi : Form
    {
        public frmKisiselBilgi()
        {
            InitializeComponent();
        }
        public string tcNo;
        sqlbaglantisi bgl = new sqlbaglantisi();

        private void frmKisiselBilgi_Load(object sender, EventArgs e)
        {
            LblTC.Text = tcNo;
            //ad Soyad Çekme
            SqlCommand komut = new SqlCommand("Select HastaAd,HastaSoyad From Tbl_Hastalar where HastaTC=@p1", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", LblTC.Text);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                string ad = dr[0].ToString().ToUpper(); // Adı büyük harflere çevir
                string soyad = dr[1].ToString().ToUpper(); // Soyadı büyük harflere çevir
                LblAdSoyad.Text = ad + " " + soyad;
            }
            bgl.baglanti().Close();
        }

        private void BtnKisiselBilgiKapat_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}

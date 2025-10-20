using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HastaneRandevu
{
    public partial class frmRandevuAtama : Form
    {
        public frmRandevuAtama()
        {
            InitializeComponent();
        }
        sqlbaglantisi bgl = new sqlbaglantisi();

        private void frmRandevuAtama_Load(object sender, EventArgs e)
        {
            SqlCommand komut1 = new SqlCommand("Select RandevuTarihAd From Tbl_RandevuTarihi", bgl.baglanti());
            SqlDataReader dr1 = komut1.ExecuteReader();
            while (dr1.Read())
            {
                cmbTarih.Items.Add(dr1[0]);
            }
            bgl.baglanti().Close();

            SqlCommand komut2 = new SqlCommand("Select BransAd from Tbl_Branslar", bgl.baglanti());
            SqlDataReader dr2 = komut2.ExecuteReader();
            while (dr2.Read())
            {
                CmbBrans.Items.Add(dr2[0]);

            }
            bgl.baglanti().Close();
        }

        private void cmbTarih_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbSaat.Items.Clear();

            SqlCommand komut3 = new SqlCommand("Select RandevuSaatAd From Tbl_RandevuSaati where RandevuTarih=@p1 ", bgl.baglanti());
            komut3.Parameters.AddWithValue("@p1", cmbTarih.Text);
            komut3.Parameters.AddWithValue("@p2", txtDoktorTC.Text);
            SqlDataReader dr3 = komut3.ExecuteReader();
            while (dr3.Read())
            {
                cmbSaat.Items.Add(dr3[0]);
            }
            bgl.baglanti().Close();
        }

        private void cmbSaat_SelectedIndexChanged(object sender, EventArgs e)
        {
           

        }

        private void CmbBrans_SelectedIndexChanged(object sender, EventArgs e)
        {
            CmbDoktor.Items.Clear();
            SqlCommand komut = new SqlCommand("Select DoktorAd,DoktorSoyad From Tbl_Doktorlar Where DoktorBrans=@p1", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", CmbBrans.Text);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                CmbDoktor.Items.Add(dr[0] + " " + dr[1]);
            }
            bgl.baglanti().Close();
        }

        private void CmbDoktor_SelectedIndexChanged(object sender, EventArgs e)
        {
            string[] doktorAdSoyad = CmbDoktor.Text.Split(' ');
            SqlCommand komut = new SqlCommand("Select DoktorTC From Tbl_Doktorlar Where DoktorAd =@p1 and DoktorSoyad=@p2", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", doktorAdSoyad[0]);
            komut.Parameters.AddWithValue("@p2", doktorAdSoyad[1]);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                txtDoktorTC.Text = dr[0].ToString();
            }
        }

        private void btnRandevuAtama_Click(object sender, EventArgs e)
        {


            // Belirtilen tarih, saat, branş ve doktor kombinasyonuna sahip randevuları sorgula
            SqlCommand kontrolKomutu = new SqlCommand("SELECT COUNT(*) FROM Tbl_Randevular WHERE RandevuTarih = @r1 AND RandevuSaat = @r2 AND RandevuBrans = @r3 AND RandevuDoktor = @r4", bgl.baglanti());
            kontrolKomutu.Parameters.AddWithValue("@r1", cmbTarih.Text.ToString());
            kontrolKomutu.Parameters.AddWithValue("@r2", cmbSaat.Text.ToString());
            kontrolKomutu.Parameters.AddWithValue("@r3", CmbBrans.Text);
            kontrolKomutu.Parameters.AddWithValue("@r4", CmbDoktor.Text);

            int randevuSayisi = (int)kontrolKomutu.ExecuteScalar();

            // Eğer randevu sayısı 0'dan büyükse, yani o tarih, saat, branş ve doktora zaten randevu alınmışsa
            if (randevuSayisi > 0)
            {
                MessageBox.Show("Seçilen tarih, saat, branş ve doktora ait randevu doludur. Lütfen başka bir zaman dilimi seçiniz.");
            }
            else
            {
                // Randevu ekleme kodu
                SqlCommand komutkaydet = new SqlCommand("INSERT INTO Tbl_Randevular (RandevuTarih, RandevuSaat, RandevuBrans, RandevuDoktor) VALUES (@r1, @r2, @r3, @r4)", bgl.baglanti());
                komutkaydet.Parameters.AddWithValue("@r1", cmbTarih.Text.ToString());
                komutkaydet.Parameters.AddWithValue("@r2", cmbSaat.Text.ToString());
                komutkaydet.Parameters.AddWithValue("@r3", CmbBrans.Text);
                komutkaydet.Parameters.AddWithValue("@r4", CmbDoktor.Text);
                komutkaydet.ExecuteNonQuery();
                bgl.baglanti().Close();
                MessageBox.Show("Randevu Oluşturuldu.");
            }


        }
    }
    
}

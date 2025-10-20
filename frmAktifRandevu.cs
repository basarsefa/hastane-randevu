using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HastaneRandevu
{
    public partial class frmAktifRandevu : Form
    {
        public frmAktifRandevu()
        {
            InitializeComponent();
        }
        public string tc;
        public string randevu_id;
       
        
        sqlbaglantisi bgl = new sqlbaglantisi();

        private void frmAktifRandevu_Load(object sender, EventArgs e)
        {


            


            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("Select * From Tbl_Randevular where HastaTC=" + tc, bgl.baglanti());
            da.Fill(dt);
            dataGridView1.DataSource = dt;

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;
           txtid.Text = dataGridView1.Rows[secilen].Cells[0].Value.ToString();
           
        }

     

        private void BtnRandevuSil_Click_1(object sender, EventArgs e)
        {
            SqlCommand komut = new SqlCommand("Update Tbl_Randevular Set RandevuDurum=0,HastaTC = NULL  where Randevuid=@p1", bgl.baglanti());

            komut.Parameters.AddWithValue("@p1", txtid.Text);
            komut.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Randevu İptal Edilmiştir.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            this.Hide();
        }
    }
}

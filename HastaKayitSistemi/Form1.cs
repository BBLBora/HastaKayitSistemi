using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HastaKayitSistemi
{
    public partial class Form1: Form
    {
        bool karanlikMod = true;
        // sqlite veritabanı bağlantı cümlesi 
        string connectionString = "Data Source=HastaKayit.db;Version=3;";
        public Form1()
        {
            InitializeComponent();
        }
        private void VeritabaniniVeTabloyuOlustur()
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = @"CREATE TABLE IF NOT EXISTS Hastalar (
                                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                AdSoyad TEXT NOT NULL,
                                TcNo TEXT NOT NULL,
                                Doktor TEXT,
                                Tarih TEXT,
                                Notlar TEXT)";
                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // veritabanındaki verileri datagridview e çeker
        private void Listele()
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Hastalar";
                using (SQLiteDataAdapter da = new SQLiteDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTcNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAdSoyad.Text) || string.IsNullOrWhiteSpace(txtTcNo.Text))
            {
                MessageBox.Show("Ad Soyad ve TC No boş bırakılamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = "INSERT INTO Hastalar (AdSoyad, TcNo, Doktor, Tarih, Notlar) VALUES (@ad, @tc, @doktor, @tarih, @notlar)";
                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ad", txtAdSoyad.Text);
                    cmd.Parameters.AddWithValue("@tc", txtTcNo.Text);
                    cmd.Parameters.AddWithValue("@doktor", cmbDoktorlar.Text);
                    cmd.Parameters.AddWithValue("@tarih", dtpRandevuTarihi.Value.ToShortDateString());
                    cmd.Parameters.AddWithValue("@notlar", rtbMuayeneNotu.Text);
                    cmd.ExecuteNonQuery();
                }
            }
            Listele();
            Temizle();
            MessageBox.Show("Hasta başarıyla eklendi.", "Bilgi");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);
                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    string sql = "UPDATE Hastalar SET AdSoyad=@ad, TcNo=@tc, Doktor=@doktor, Tarih=@tarih, Notlar=@notlar WHERE Id=@id";
                    using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@ad", txtAdSoyad.Text);
                        cmd.Parameters.AddWithValue("@tc", txtTcNo.Text);
                        cmd.Parameters.AddWithValue("@doktor", cmbDoktorlar.Text);
                        cmd.Parameters.AddWithValue("@tarih", dtpRandevuTarihi.Value.ToShortDateString());
                        cmd.Parameters.AddWithValue("@notlar", rtbMuayeneNotu.Text);
                        cmd.ExecuteNonQuery();
                    }
                }
                Listele();
                MessageBox.Show("Kayıt başarıyla güncellendi.", "Bilgi");
            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            VeritabaniniVeTabloyuOlustur();
            Listele();

            // combobox'a doktor ekleme
            cmbDoktorlar.Items.AddRange(new string[] { "Dr. Ali Yılmaz", "Dr. Ayşe Demir", "Dr. Mehmet Kaya" });

            zentroObsidian();

        }

        private void zentroObsidian()
        {
            Color formArkaplan, aracArkaplan, metinRenk, butonRenk, butonHover;

            if (karanlikMod)
            {
                // zentro obsidian (karanlık tema)
                formArkaplan = Color.FromArgb(30, 30, 46);
                aracArkaplan = Color.FromArgb(40, 42, 54);
                metinRenk = Color.White;
                butonRenk = Color.FromArgb(114, 137, 218);
                butonHover = Color.FromArgb(90, 110, 190);
                btnTema.Text = "☀️ Light";
                btnTema.BackColor = Color.FromArgb(241, 196, 15); // güneş sarısı
                btnTema.ForeColor = Color.Black;
            }
            else
            {
                // zentro obsidian (aydınlık tema)
                formArkaplan = Color.FromArgb(240, 242, 245);
                aracArkaplan = Color.White;
                metinRenk = Color.FromArgb(44, 62, 80);
                butonRenk = Color.FromArgb(52, 152, 219); // açık mavi
                butonHover = Color.FromArgb(41, 128, 185);
                btnTema.Text = "🌙 Dark";
                btnTema.BackColor = Color.FromArgb(44, 62, 80); // gece mavisi
                btnTema.ForeColor = Color.White;
            }

            this.BackColor = formArkaplan;
            this.ForeColor = metinRenk;

            foreach (Control arac in this.Controls)
            {
                if (arac is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;

                    if (btn.Name == "btnKapat")
                    {
                        btn.BackColor = Color.Crimson;
                        btn.ForeColor = Color.White;
                    }
                    else if (btn.Name != "btnTema")
                    {
                        btn.BackColor = butonRenk;
                        btn.ForeColor = Color.White;
                        btn.FlatAppearance.MouseOverBackColor = butonHover;
                    }
                }
                else if (arac is TextBox txt)
                {
                    txt.BackColor = aracArkaplan;
                    txt.ForeColor = metinRenk;
                    txt.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (arac is RichTextBox rtb)
                {
                    rtb.BackColor = aracArkaplan;
                    rtb.ForeColor = metinRenk;
                    rtb.BorderStyle = karanlikMod ? BorderStyle.None : BorderStyle.FixedSingle;
                }
                else if (arac is ComboBox cmb)
                {
                    cmb.BackColor = aracArkaplan;
                    cmb.ForeColor = metinRenk;
                    cmb.FlatStyle = FlatStyle.Flat;
                }
                else if (arac is Label lbl)
                {
                    lbl.ForeColor = metinRenk;
                    lbl.BackColor = Color.Transparent;
                }
            }

            // datagridview Teması
            dataGridView1.BackgroundColor = formArkaplan;
            dataGridView1.DefaultCellStyle.BackColor = aracArkaplan;
            dataGridView1.DefaultCellStyle.ForeColor = metinRenk;
            dataGridView1.DefaultCellStyle.SelectionBackColor = butonRenk;
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;

            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = butonRenk;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridView1.EnableHeadersVisualStyles = false;
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);
                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    string sql = "DELETE FROM Hastalar WHERE Id=@id";
                    using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                Listele();
                MessageBox.Show("Kayıt başarıyla silindi.", "Bilgi");
            }

        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                txtAdSoyad.Text = dataGridView1.CurrentRow.Cells["AdSoyad"].Value.ToString();
                txtTcNo.Text = dataGridView1.CurrentRow.Cells["TcNo"].Value.ToString();
                cmbDoktorlar.Text = dataGridView1.CurrentRow.Cells["Doktor"].Value.ToString();
                rtbMuayeneNotu.Text = dataGridView1.CurrentRow.Cells["Notlar"].Value.ToString();
            }
        }
        private void Temizle()
        {
            txtAdSoyad.Clear();
            txtTcNo.Clear();
            cmbDoktorlar.SelectedIndex = -1;
            rtbMuayeneNotu.Clear();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void dataGridView1_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                txtAdSoyad.Text = dataGridView1.CurrentRow.Cells["AdSoyad"].Value.ToString();
                txtTcNo.Text = dataGridView1.CurrentRow.Cells["TcNo"].Value.ToString();
                cmbDoktorlar.Text = dataGridView1.CurrentRow.Cells["Doktor"].Value.ToString();
                rtbMuayeneNotu.Text = dataGridView1.CurrentRow.Cells["Notlar"].Value.ToString();
            }
        }

        private void btnTema_Click(object sender, EventArgs e)
        {
            karanlikMod = !karanlikMod; 
            zentroObsidian();
        }
    }
}

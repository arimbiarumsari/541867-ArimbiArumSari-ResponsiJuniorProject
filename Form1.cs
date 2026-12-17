using Npgsql;
using System.Data;

namespace responsi_junpro
{
    public partial class Form1 : Form
    {

        string connStr = "Host=localhost; Port=5432;Username=postgres;Password=usti;Database=db_responsi";

        int id = 0;
        public Form1()
        {
            InitializeComponent();
        }

        DataTable Ambil(string sql)
        {
            using var conn = new NpgsqlConnection(connStr);
            conn.Open();
            using var cmd = new NpgsqlCommand(sql, conn);
            DataTable dt = new DataTable();
            return dt;
        }

        Developer Buat()
        {
            Developer d;
            if (cbStatus.Text == "Fulltime") d = new Fulltime();
            else d = new Freelance();
            d.Nama = tbNama.Text;
            d.Fitur = (int)numFitur.Value;
            d.Bug = (int)numBug.Value;
            return d;
        }

        void Jalankan(string sql, params NpgsqlParameter[] parameters)
        {
            try
            {
                using var conn = new NpgsqlConnection(connStr);
                conn.Open();
                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddRange(parameters);
                int hasil = Convert.ToInt32(cmd.ExecuteScalar());
                if (hasil == 1) MessageBox.Show("Berhasil");
                else MessageBox.Show("Data tidak ditemukan");
                dgvData.DataSource = Ambil("SELECT * FROM dev_select()");
                id = 0;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cbProyek.DataSource = Ambil("SELECT * FROM proyek");
            cbProyek.DisplayMember = "nama_proyek";
            cbStatus.SelectedIndex = 0;
            dgvData.DataSource = Ambil("SELECT * FROM dev_select()");
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            Developer d = Buat();
            Jalankan("SELECT dev_insert(:_nama,:_proyek,:_status:_fitur,:_bug)",
                new NpgsqlParameter("_nama", d.Nama),
                new NpgsqlParameter("_proyek", Convert.ToInt32(cbProyek.SelectedValue)),
                new NpgsqlParameter("_status", cbStatus.Text),
                new NpgsqlParameter("fitur_", d.Fitur),
                new NpgsqlParameter("_bug", d.Bug));

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Developer d = Buat();
            Jalankan("SELECT dev_update(:_id,:_nama,:_proyek,:_status:_fitur,:_bug)",
                new NpgsqlParameter("_id", id),
                new NpgsqlParameter("_nama", d.Nama),
                new NpgsqlParameter("_proyek", Convert.ToInt32(cbProyek.SelectedValue)),
                new NpgsqlParameter("_status", cbStatus.Text),
                new NpgsqlParameter("fitur_", d.Fitur),
                new NpgsqlParameter("_bug", d.Bug));

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Jalankan("SELECT dev_delete(:_id)",
                new NpgsqlParameter("_id", id));
        }

        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvData.Rows[e.RowIndex];
            id = Convert.ToInt32(row.Cells[0].Value);
            tbNama.Text = row.Cells[1].Value.ToString();
            cbProyek.SelectedValue = row.Cells[2].Value;
            cbStatus.Text = row.Cells[4].Value.ToString();
            numFitur.Value = Convert.ToInt32(row.Cells[5].Value);
            numBug.Value = Convert.ToInt32(row.Cells[6].Value);
            lblSkor.Text = "Skor: " + Buat().HitungSkor();
            lblGaji.Text = "Gaji: Rp" + Buat().HitungGaji();
        }
    }
}

using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ChiHan_1150080014_BTTuan9
{
    public partial class Form1 : Form
    {
        private readonly string strCon =
            @"Data Source=LAPTOP-4I2HH9TV\MSSQLSERVER123;Initial Catalog=QuanLyThuVien;Integrated Security=True;TrustServerCertificate=True";

        private SqlConnection sqlCon = null;
        private SqlDataAdapter adapter = null;
        private SqlCommandBuilder builder = null;
        private DataSet ds = null;
        private int vt = -1;

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        private void MoKetNoi()
        {
            if (sqlCon == null) sqlCon = new SqlConnection(strCon);
            if (sqlCon.State == ConnectionState.Closed) sqlCon.Open();
        }
        private void DongKetNoi()
        {
            if (sqlCon != null && sqlCon.State == ConnectionState.Open) sqlCon.Close();
        }

        private void HienThiDuLieu()
        {
            try
            {
                MoKetNoi();

                string query = "SELECT MaXB, TenXB, DiaChi FROM NhaXuatBan";
                adapter = new SqlDataAdapter(query, sqlCon);
                builder = new SqlCommandBuilder(adapter);

                if (ds == null) ds = new DataSet();
                else ds.Clear();

                adapter.Fill(ds, "NhaXuatBan");

                var tbl = ds.Tables["NhaXuatBan"];
                if (tbl.PrimaryKey == null || tbl.PrimaryKey.Length == 0)
                    tbl.PrimaryKey = new[] { tbl.Columns["MaXB"] };

                dgvDanhSach.DataSource = tbl;
                vt = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị: " + ex.Message);
            }
            finally { DongKetNoi(); }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            HienThiDuLieu();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaXB.Text) ||
                string.IsNullOrWhiteSpace(txtTenXB.Text))
            {
                MessageBox.Show("MaXB và TenXB không được để trống!");
                return;
            }

            try
            {
                if (ds == null || ds.Tables["NhaXuatBan"] == null)
                {
                    MessageBox.Show("Chưa có dữ liệu. Hãy bấm Hiển thị trước.");
                    return;
                }

                var tbl = ds.Tables["NhaXuatBan"];
                string ma = txtMaXB.Text.Trim();

                if (tbl.Rows.Find(ma) != null)
                {
                    MessageBox.Show("MaXB đã tồn tại.");
                    return;
                }

                DataRow row = tbl.NewRow();
                row["MaXB"] = ma;
                row["TenXB"] = txtTenXB.Text.Trim();
                row["DiaChi"] = txtDiaChi.Text.Trim();
                tbl.Rows.Add(row);

                if (builder == null) builder = new SqlCommandBuilder(adapter);
                int kq = adapter.Update(ds.Tables["NhaXuatBan"]);
                if (kq > 0)
                {
                    MessageBox.Show("Thêm thành công!");
                    HienThiDuLieu();
                    XoaForm();
                }
                else MessageBox.Show("Thêm không thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (vt == -1)
            {
                MessageBox.Show("Bạn chưa chọn dòng để sửa!");
                return;
            }

            try
            {
                var drv = dgvDanhSach.Rows[vt].DataBoundItem as DataRowView;
                if (drv == null)
                {
                    MessageBox.Show("Không tìm thấy dòng được chọn.");
                    return;
                }

                var tbl = ds.Tables["NhaXuatBan"];
                string maMoi = txtMaXB.Text.Trim();
                string maCu = drv.Row["MaXB"].ToString().Trim();

                if (!maMoi.Equals(maCu, StringComparison.OrdinalIgnoreCase)
                    && tbl.Rows.Find(maMoi) != null)
                {
                    MessageBox.Show("MaXB mới đã tồn tại.");
                    return;
                }

                drv.BeginEdit();
                drv["MaXB"] = maMoi;
                drv["TenXB"] = txtTenXB.Text.Trim();
                drv["DiaChi"] = txtDiaChi.Text.Trim();
                drv.EndEdit();

                if (builder == null) builder = new SqlCommandBuilder(adapter);
                int kq = adapter.Update(ds.Tables["NhaXuatBan"]);
                if (kq > 0)
                {
                    MessageBox.Show("Sửa thành công!");
                    HienThiDuLieu();
                    XoaForm();
                }
                else MessageBox.Show("Sửa không thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (vt == -1)
            {
                MessageBox.Show("Bạn chưa chọn dữ liệu để xoá!");
                return;
            }

            var confirm = MessageBox.Show(
                "Bạn có thực sự muốn xoá bản ghi này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                var drv = dgvDanhSach.Rows[vt].DataBoundItem as DataRowView;
                if (drv == null)
                {
                    MessageBox.Show("Không tìm thấy dòng được chọn.");
                    return;
                }

                drv.Row.Delete();

                if (builder == null) builder = new SqlCommandBuilder(adapter);
                int kq = adapter.Update(ds.Tables["NhaXuatBan"]);
                if (kq > 0)
                {
                    MessageBox.Show("Xoá thành công!");
                    HienThiDuLieu();
                    XoaForm();
                }
                else MessageBox.Show("Xoá không thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xoá: " + ex.Message);
            }
        }

        private void dgvDanhSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            vt = e.RowIndex;

            var drv = dgvDanhSach.Rows[vt].DataBoundItem as DataRowView;
            if (drv == null) return;

            var row = drv.Row;
            txtMaXB.Text = row["MaXB"].ToString();
            txtTenXB.Text = row["TenXB"].ToString();
            txtDiaChi.Text = row["DiaChi"]?.ToString();
        }

        private void btnHienThi_Click(object sender, EventArgs e)
        {
            HienThiDuLieu();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            XoaForm();
            dgvDanhSach.ClearSelection();
            vt = -1;
        }

        private void XoaForm()
        {
            txtMaXB.Clear();
            txtTenXB.Clear();
            txtDiaChi.Clear();
            txtMaXB.Focus();
        }
    }
}

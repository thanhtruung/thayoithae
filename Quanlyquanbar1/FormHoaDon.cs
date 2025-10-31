using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Quanlyquanbar
{
    public partial class FormHoaDon : Form
    {
        // Danh sách lưu tạm các hóa đơn (chưa kết nối SQL)
        private List<HoaDon> danhSachHoaDon = new List<HoaDon>();

        public FormHoaDon()
        {
            InitializeComponent();
        }

        private void FormHoaDon_Load(object sender, EventArgs e)
        {
            // Cấu hình DataGridView
            dgvHoaDon.AutoGenerateColumns = false;
            dgvHoaDon.ColumnCount = 4;

            dgvHoaDon.Columns[0].Name = "MaHoaDon";
            dgvHoaDon.Columns[0].HeaderText = "Mã hóa đơn";
            dgvHoaDon.Columns[0].DataPropertyName = "MaHoaDon";

            dgvHoaDon.Columns[1].Name = "NgayLap";
            dgvHoaDon.Columns[1].HeaderText = "Ngày lập";
            dgvHoaDon.Columns[1].DataPropertyName = "NgayLap";

            dgvHoaDon.Columns[2].Name = "NhanVienLap";
            dgvHoaDon.Columns[2].HeaderText = "Nhân viên lập";
            dgvHoaDon.Columns[2].DataPropertyName = "NhanVienLap";

            dgvHoaDon.Columns[3].Name = "TongTien";
            dgvHoaDon.Columns[3].HeaderText = "Tổng tiền (VNĐ)";
            dgvHoaDon.Columns[3].DataPropertyName = "TongTien";

            // Gán dữ liệu ban đầu (rỗng)
            dgvHoaDon.DataSource = new BindingSource() { DataSource = danhSachHoaDon };
        }

        // Nút Thêm
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaHoaDon.Text) ||
                string.IsNullOrWhiteSpace(txtNhanVienLap.Text) ||
                string.IsNullOrWhiteSpace(txtTongTien.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            HoaDon hd = new HoaDon()
            {
                MaHoaDon = txtMaHoaDon.Text,
                NgayLap = dtpNgayLap.Value,
                NhanVienLap = txtNhanVienLap.Text,
                TongTien = decimal.TryParse(txtTongTien.Text, out decimal t) ? t : 0
            };

            danhSachHoaDon.Add(hd);
            CapNhatDataGrid();
            MessageBox.Show("Đã thêm hóa đơn!", "Thông báo");

            // Xóa trắng ô nhập
            txtMaHoaDon.Clear();
            txtNhanVienLap.Clear();
            txtTongTien.Clear();
        }

        // Nút Lưu (hiện tại chưa lưu vào SQL)
        private void btnLuu_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Dữ liệu hiện đang được lưu tạm trong bộ nhớ.\nSau này sẽ lưu vào SQL Server!", "Thông báo");
        }

        // Nút Xóa hóa đơn đang chọn
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.CurrentRow != null)
            {
                int index = dgvHoaDon.CurrentRow.Index;
                danhSachHoaDon.RemoveAt(index);
                CapNhatDataGrid();
                MessageBox.Show("Đã xóa hóa đơn!", "Thông báo");
            }
            else
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần xóa!", "Thông báo");
            }
        }

        // Nút Thoát
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Cập nhật lại DataGridView
        private void CapNhatDataGrid()
        {
            dgvHoaDon.DataSource = null;
            dgvHoaDon.DataSource = danhSachHoaDon;
        }
    }

    // Lớp mô tả Hóa Đơn
    public class HoaDon
    {
        public string MaHoaDon { get; set; }
        public DateTime NgayLap { get; set; }
        public string NhanVienLap { get; set; }
        public decimal TongTien { get; set; }
    }
}

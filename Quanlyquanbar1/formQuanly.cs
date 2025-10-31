using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Quanlyquanbar
{
    public partial class FormQuanLy : Form
    {
        // Danh sách lưu tạm đồ uống
        private List<DoUong> danhSachDoUong = new List<DoUong>();

        public FormQuanLy()
        {
            InitializeComponent();
        }

        private void FormQuanLy_Load(object sender, EventArgs e)
        {
            // Tạo cột cho DataGridView
            dgvDoUong.AutoGenerateColumns = false;
            dgvDoUong.ColumnCount = 4;

            dgvDoUong.Columns[0].Name = "MaDoUong";
            dgvDoUong.Columns[0].HeaderText = "Mã đồ uống";
            dgvDoUong.Columns[0].DataPropertyName = "MaDoUong";

            dgvDoUong.Columns[1].Name = "TenDoUong";
            dgvDoUong.Columns[1].HeaderText = "Tên đồ uống";
            dgvDoUong.Columns[1].DataPropertyName = "TenDoUong";

            dgvDoUong.Columns[2].Name = "LoaiDoUong";
            dgvDoUong.Columns[2].HeaderText = "Loại đồ uống";
            dgvDoUong.Columns[2].DataPropertyName = "LoaiDoUong";

            dgvDoUong.Columns[3].Name = "DonGia";
            dgvDoUong.Columns[3].HeaderText = "Đơn giá";
            dgvDoUong.Columns[3].DataPropertyName = "DonGia";

            dgvDoUong.DataSource = new BindingSource() { DataSource = danhSachDoUong };
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDoUong.Text) ||
                string.IsNullOrWhiteSpace(txtTenDoUong.Text))
            {
                MessageBox.Show("⚠️ Vui lòng nhập đầy đủ thông tin đồ uống!");
                return;
            }

            DoUong d = new DoUong()
            {
                MaDoUong = txtMaDoUong.Text.Trim(),
                TenDoUong = txtTenDoUong.Text.Trim(),
                LoaiDoUong = txtLoaiDoUong.Text.Trim(),
                DonGia = decimal.TryParse(txtDonGia.Text, out decimal g) ? g : 0
            };

            danhSachDoUong.Add(d);
            CapNhatDataGrid();
            MessageBox.Show("✅ Đã thêm đồ uống thành công!");
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            MessageBox.Show("💾 Chức năng lưu SQL sẽ được bổ sung sau!");
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CapNhatDataGrid()
        {
            dgvDoUong.DataSource = null;
            dgvDoUong.DataSource = danhSachDoUong;
        }
    }

    // Lớp mô tả đồ uống
    public class DoUong
    {
        public string MaDoUong { get; set; }
        public string TenDoUong { get; set; }
        public string LoaiDoUong { get; set; }
        public decimal DonGia { get; set; }
    }
}

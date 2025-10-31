namespace Quanlyquanbar
{
    partial class FormQuanLy
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelMa = new System.Windows.Forms.Label();
            this.labelTen = new System.Windows.Forms.Label();
            this.labelLoai = new System.Windows.Forms.Label();
            this.labelDonGia = new System.Windows.Forms.Label();
            this.txtMaDoUong = new System.Windows.Forms.TextBox();
            this.txtTenDoUong = new System.Windows.Forms.TextBox();
            this.txtLoaiDoUong = new System.Windows.Forms.TextBox();
            this.txtDonGia = new System.Windows.Forms.TextBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.dgvDoUong = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoUong)).BeginInit();
            this.SuspendLayout();
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.labelTitle.ForeColor = System.Drawing.Color.DarkRed;
            this.labelTitle.Location = new System.Drawing.Point(220, 20);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(270, 37);
            this.labelTitle.Text = "QUẢN LÝ ĐỒ UỐNG";
            // 
            // labelMa
            // 
            this.labelMa.AutoSize = true;
            this.labelMa.Location = new System.Drawing.Point(70, 90);
            this.labelMa.Name = "labelMa";
            this.labelMa.Size = new System.Drawing.Size(94, 20);
            this.labelMa.Text = "Mã đồ uống:";
            // 
            // labelTen
            // 
            this.labelTen.AutoSize = true;
            this.labelTen.Location = new System.Drawing.Point(70, 130);
            this.labelTen.Name = "labelTen";
            this.labelTen.Size = new System.Drawing.Size(98, 20);
            this.labelTen.Text = "Tên đồ uống:";
            // 
            // labelLoai
            // 
            this.labelLoai.AutoSize = true;
            this.labelLoai.Location = new System.Drawing.Point(70, 170);
            this.labelLoai.Name = "labelLoai";
            this.labelLoai.Size = new System.Drawing.Size(99, 20);
            this.labelLoai.Text = "Loại đồ uống:";
            // 
            // labelDonGia
            // 
            this.labelDonGia.AutoSize = true;
            this.labelDonGia.Location = new System.Drawing.Point(70, 210);
            this.labelDonGia.Name = "labelDonGia";
            this.labelDonGia.Size = new System.Drawing.Size(67, 20);
            this.labelDonGia.Text = "Đơn giá:";
            // 
            // txtMaDoUong
            // 
            this.txtMaDoUong.Location = new System.Drawing.Point(190, 90);
            this.txtMaDoUong.Name = "txtMaDoUong";
            this.txtMaDoUong.Size = new System.Drawing.Size(200, 27);
            // 
            // txtTenDoUong
            // 
            this.txtTenDoUong.Location = new System.Drawing.Point(190, 130);
            this.txtTenDoUong.Name = "txtTenDoUong";
            this.txtTenDoUong.Size = new System.Drawing.Size(200, 27);
            // 
            // txtLoaiDoUong
            // 
            this.txtLoaiDoUong.Location = new System.Drawing.Point(190, 170);
            this.txtLoaiDoUong.Name = "txtLoaiDoUong";
            this.txtLoaiDoUong.Size = new System.Drawing.Size(200, 27);
            // 
            // txtDonGia
            // 
            this.txtDonGia.Location = new System.Drawing.Point(190, 210);
            this.txtDonGia.Name = "txtDonGia";
            this.txtDonGia.Size = new System.Drawing.Size(200, 27);
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(430, 90);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(100, 30);
            this.btnThem.Text = "Thêm";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Location = new System.Drawing.Point(430, 130);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(100, 30);
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.Location = new System.Drawing.Point(430, 170);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(100, 30);
            this.btnThoat.Text = "Thoát";
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // dgvDoUong
            // 
            this.dgvDoUong.Location = new System.Drawing.Point(50, 270);
            this.dgvDoUong.Name = "dgvDoUong";
            this.dgvDoUong.Size = new System.Drawing.Size(600, 250);
            this.dgvDoUong.RowHeadersWidth = 51;
            this.dgvDoUong.RowTemplate.Height = 29;
            // 
            // FormQuanLy
            // 
            this.ClientSize = new System.Drawing.Size(720, 550);
            this.Controls.Add(this.dgvDoUong);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.txtDonGia);
            this.Controls.Add(this.txtLoaiDoUong);
            this.Controls.Add(this.txtTenDoUong);
            this.Controls.Add(this.txtMaDoUong);
            this.Controls.Add(this.labelDonGia);
            this.Controls.Add(this.labelLoai);
            this.Controls.Add(this.labelTen);
            this.Controls.Add(this.labelMa);
            this.Controls.Add(this.labelTitle);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản Lý Đồ Uống";
            this.Load += new System.EventHandler(this.FormQuanLy_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoUong)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelMa;
        private System.Windows.Forms.Label labelTen;
        private System.Windows.Forms.Label labelLoai;
        private System.Windows.Forms.Label labelDonGia;
        private System.Windows.Forms.TextBox txtMaDoUong;
        private System.Windows.Forms.TextBox txtTenDoUong;
        private System.Windows.Forms.TextBox txtLoaiDoUong;
        private System.Windows.Forms.TextBox txtDonGia;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.DataGridView dgvDoUong;
    }
}

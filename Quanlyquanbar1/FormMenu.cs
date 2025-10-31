using Quanlyquanbar1;
using System;
using System.Windows.Forms;

namespace Quanlyquanbar
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();
        }

        // Khi bấm "Quản lý"
        private void quảnLýToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormQuanLy f = new FormQuanLy();
            f.ShowDialog();
        }

        // Khi bấm "Hóa đơn"
        private void hóaĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormHoaDon f = new FormHoaDon();
            f.ShowDialog();
        }

        // Khi bấm "Thoát"
        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

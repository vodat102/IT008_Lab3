using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cau8
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            SetupListView();
        }
        private void SetupListView()
        {
            listViewTaiKhoan.View = View.Details;
            listViewTaiKhoan.FullRowSelect = true; // Chọn cả dòng
            listViewTaiKhoan.Columns.Add("STT", 50, HorizontalAlignment.Center);
            listViewTaiKhoan.Columns.Add("Mã tài khoản", 100, HorizontalAlignment.Left);
            listViewTaiKhoan.Columns.Add("Tên khách hàng", 150, HorizontalAlignment.Left);
            listViewTaiKhoan.Columns.Add("Địa chỉ", 200, HorizontalAlignment.Left);
            listViewTaiKhoan.Columns.Add("Số tiền", 100, HorizontalAlignment.Right);
        }
        private void btnThemCapNhat_Click(object sender, EventArgs e)
        {
            //b1. thuc hien kiem tra xem đã nhap đủ thông tin chưa
            if (string.IsNullOrWhiteSpace(txtSoTaiKhoan.Text) ||
                string.IsNullOrWhiteSpace(txtTenKhachHang.Text) ||
                string.IsNullOrWhiteSpace(txtDiaChi.Text) ||
                string.IsNullOrWhiteSpace(txtSoTien.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!decimal.TryParse(txtSoTien.Text, out decimal soTienMoi) || soTienMoi < 0)
            {
                MessageBox.Show("Số tiền không hợp lệ. Vui lòng nhập số (>= 0).", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string soTaiKhoanMoi = txtSoTaiKhoan.Text.Trim();

            ListViewItem itemTonTai = null;

            // b2. kiem tra so tai khoan da ton tai chua
            foreach (ListViewItem item in listViewTaiKhoan.Items)
            {
                if (item.SubItems[1].Text.Equals(soTaiKhoanMoi, StringComparison.OrdinalIgnoreCase))
                {
                    itemTonTai = item;
                    break; 
                }
            }

            if (itemTonTai != null)
            {
                // thuc hien cap nhat du lieu
                itemTonTai.SubItems[2].Text = txtTenKhachHang.Text.Trim();
                itemTonTai.SubItems[3].Text = txtDiaChi.Text.Trim();
                itemTonTai.SubItems[4].Text = soTienMoi.ToString();

                MessageBox.Show("Cập nhật dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                // thuc hien them moi du lieu
                ListViewItem newItem = new ListViewItem(new string[]
                {
            "", // [0] STT (Sẽ được cập nhật sau)
            soTaiKhoanMoi,
            txtTenKhachHang.Text.Trim(), 
            txtDiaChi.Text.Trim(), 
            soTienMoi.ToString() 
                });

                listViewTaiKhoan.Items.Add(newItem);
                MessageBox.Show("Thêm mới dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            // thuc hien cap nhat giao dien
            TinhTongTien(); 
            CapNhatSTT();  
        }
        private void TinhTongTien()
        {
            decimal tongTien = 0;

            foreach (ListViewItem item in listViewTaiKhoan.Items)
            {
                string soTienText = item.SubItems[4].Text;

                if (decimal.TryParse(soTienText, out decimal soTien))
                {
                    tongTien += soTien;
                }
            }

            TongTien.Text = tongTien.ToString("N0") + " VNĐ";
        }
        private void CapNhatSTT()
        {
            for (int i = 0; i < listViewTaiKhoan.Items.Count; i++)
            {
                listViewTaiKhoan.Items[i].SubItems[0].Text = (i + 1).ToString();
            }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            // Lấy số tài khoản cần xóa từ ô nhập liệu 
            string soTaiKhoanCanXoa = txtSoTaiKhoan.Text.Trim();

            // 1. Kiểm tra nếu ô nhập liệu rỗng 
            if (string.IsNullOrWhiteSpace(soTaiKhoanCanXoa))
            {
                MessageBox.Show("Vui lòng nhập Số tài khoản cần xóa vào ô nhập liệu!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ListViewItem itemCanXoa = null;

            // 2. Tìm kiếm số tài khoản cần xóa trong ListView
            foreach (ListViewItem item in listViewTaiKhoan.Items)
            {
                if (item.SubItems.Count > 1 && item.SubItems[1].Text.Equals(soTaiKhoanCanXoa, StringComparison.OrdinalIgnoreCase))
                {
                    itemCanXoa = item;
                    break; 
                }
            }

            if (itemCanXoa != null)
            {
                DialogResult result = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa tài khoản **{soTaiKhoanCanXoa}** không?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    listViewTaiKhoan.Items.Remove(itemCanXoa); 
                    TinhTongTien(); 
                    CapNhatSTT();  
                    txtSoTaiKhoan.Clear();
                    txtTenKhachHang.Clear();
                    txtDiaChi.Clear();
                    txtSoTien.Clear();

                    MessageBox.Show("Xóa tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Không tìm thấy số tài khoản cần xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát khỏi chương trình Quản lý Thông tin Tài khoản không?", "Xác nhận thoát", MessageBoxButtons.YesNo,  MessageBoxIcon.Question); 

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
        private void listViewTaiKhoan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listViewTaiKhoan.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = listViewTaiKhoan.SelectedItems[0];

                if (selectedItem.SubItems.Count >= 5)
                {

                    txtSoTaiKhoan.Text = selectedItem.SubItems[1].Text;

                    txtTenKhachHang.Text = selectedItem.SubItems[2].Text;

                    txtDiaChi.Text = selectedItem.SubItems[3].Text;

                    txtSoTien.Text = selectedItem.SubItems[4].Text;
                }
            }
        }
    }
}

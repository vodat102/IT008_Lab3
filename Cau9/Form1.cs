using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cau9
{
    public partial class Form1 : Form
    {
        private List<SinhVien> danhSachSinhVien = new List<SinhVien>();

        public Form1()
        {
            InitializeComponent();
            SetupDataGridView();
        }
        public class SinhVien
        {
            public string MaSV { get; set; }
            public string HoTen { get; set; }
            public string ChuyenNganh { get; set; }
            public string GioiTinh { get; set; }
            public int SoMon { get; set; }
        }
        private void SetupDataGridView()
        {
            // Xóa cột mặc định nếu có
            dgvSinhVien.Columns.Clear();

            // Thêm cột theo cấu trúc
            dgvSinhVien.Columns.Add("colMSSV", "MSSV");
            dgvSinhVien.Columns.Add("colHoTen", "Họ Tên");
            dgvSinhVien.Columns.Add("colChuyenNganh", "Chuyên Ngành");
            dgvSinhVien.Columns.Add("colGioiTinh", "Giới Tính");
            dgvSinhVien.Columns.Add("colSoMon", "Số Môn");

            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }
        private void btnChon_Click(object sender, EventArgs e)
        {
            // Chuyển các mục được chọn từ ListBox trái sang ListBox phải
            if (lstMonHocChuaChon.SelectedItems.Count > 0)
            {
                // Tạo danh sách tạm để lưu các mục sẽ chuyển
                List<object> itemsToMove = new List<object>();

                // Phải lặp ngược nếu xóa mục trong khi lặp
                for (int i = lstMonHocChuaChon.SelectedItems.Count - 1; i >= 0; i--)
                {
                    itemsToMove.Add(lstMonHocChuaChon.SelectedItems[i]);
                    // Xóa mục khỏi ListBox trái
                    lstMonHocChuaChon.Items.Remove(lstMonHocChuaChon.SelectedItems[i]);
                }

                // Thêm mục vào ListBox phải
                foreach (var item in itemsToMove)
                {
                    lstMonHocDaChon.Items.Add(item);
                }
            }
        }

        private void btnBoChon_Click(object sender, EventArgs e)
        {
            // Chuyển các mục được chọn từ ListBox phải sang ListBox trái
            if (lstMonHocDaChon.SelectedItems.Count > 0)
            {
                List<object> itemsToMove = new List<object>();

                for (int i = lstMonHocDaChon.SelectedItems.Count - 1; i >= 0; i--)
                {
                    itemsToMove.Add(lstMonHocDaChon.SelectedItems[i]);
                    lstMonHocDaChon.Items.Remove(lstMonHocDaChon.SelectedItems[i]);
                }

                foreach (var item in itemsToMove)
                {
                    lstMonHocChuaChon.Items.Add(item);
                }
            }
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSV.Text) || string.IsNullOrWhiteSpace(txtHoTen.Text) || cboChuyenNganh.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã Sinh Viên, Họ Tên và Chuyên Ngành.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SinhVien sv = new SinhVien();
            sv.MaSV = txtMaSV.Text.Trim();
            sv.HoTen = txtHoTen.Text.Trim();
            sv.ChuyenNganh = cboChuyenNganh.SelectedItem.ToString();

            if (radNam.Checked)
            {
                sv.GioiTinh = "Nam";
            }
            else if (radNu.Checked)
            {
                sv.GioiTinh = "Nữ";
            }
            else
            {
                sv.GioiTinh = "Không xác định"; 
            }

            // Lấy Số Môn đã chọn
            sv.SoMon = lstMonHocDaChon.Items.Count;

            danhSachSinhVien.Add(sv);
            ThemVaoDataGridView(sv);
            ResetForm();
            MessageBox.Show($"Đã lưu thông tin sinh viên {sv.HoTen} thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ThemVaoDataGridView(SinhVien sv)
        {
            // them mot bộ mới vào DataGridView
            dgvSinhVien.Rows.Add(sv.MaSV, sv.HoTen, sv.ChuyenNganh, sv.GioiTinh, sv.SoMon);
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void ResetForm()
        {
            // Xóa nội dung các TextBox
            txtMaSV.Clear();
            txtHoTen.Clear();
            // Đặt lại ComboBox về trạng thái chưa chọn
            cboChuyenNganh.SelectedIndex = -1;
            // Bỏ chọn các RadioButton 
            radNam.Checked = false;
            radNu.Checked = false;
            // Chuyển tất cả môn học đã chọn về ListBox chưa chọn
            while (lstMonHocDaChon.Items.Count > 0)
            {
                // Chuyển mục đầu tiên từ phải sang trái
                object item = lstMonHocDaChon.Items[0];
                lstMonHocDaChon.Items.RemoveAt(0);
                lstMonHocChuaChon.Items.Add(item);
            }

            // Đưa con trỏ về trường MSSV
            txtMaSV.Focus();
        }

    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Cau7
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Gán sự kiện click cho tất cả các button ghế
            foreach (Control c in groupBoxGhe.Controls)
            {
                if (c is Button btn && btn.Name.StartsWith("btnGhe"))
                {
                    btn.BackColor = Color.White; // đảm bảo màu nền ban đầu là trắng
                }
            }
        }

        private int TinhTien(int soGhe)
        {
            if (soGhe >= 1 && soGhe <= 5)
                return 5000;
            else if (soGhe >= 6 && soGhe <= 10)
                return 6500;
            else
                return 8000;
        }

        private void Ghe_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            string ten = btn.Name; 
            int soGhe = int.Parse(ten.Substring(6));

            if (btn.BackColor == Color.Yellow)
            {
                MessageBox.Show($"Ghế {soGhe} đã được bán!", "Thông báo");
            }
            else if (btn.BackColor == Color.Blue)
            {
                btn.BackColor = Color.White;
            }
            // Nếu là Trắng hoặc bất kỳ màu nào khác (Mặc định/Chưa bán)
            else
            {
                btn.BackColor = Color.Blue; 
            }
        }
        private void btnChon_Click(object sender, EventArgs e)
        {
            long tongTien = 0; 

            foreach (Button btn in groupBoxGhe.Controls.OfType<Button>())
            {
                if (btn.BackColor == Color.Blue)
                {
                    btn.BackColor = Color.Yellow; 
                }

                if (btn.BackColor == Color.Yellow)
                {
                    int soGhe = int.Parse(btn.Text);
                    tongTien += TinhTien(soGhe);
                }
            }

            txtThanhTien.Text = tongTien.ToString("N0") + " VNĐ";
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            foreach (Button btn in groupBoxGhe.Controls.OfType<Button>())
            {
                if (btn.BackColor == Color.Blue)
                {
                    btn.BackColor = Color.White; 
                }
            }

            txtThanhTien.Text = "0";
        }

        private void btnKetThuc_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //hihi nếu thầy đọc được dòng này thì chúc thầy một ngày tốt lành :D
        }
    }
}

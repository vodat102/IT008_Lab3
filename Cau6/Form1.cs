using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
namespace Cau6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }
        double result = 0; // Biến lưu trữ toán tử đang chờ xử lý (+, -, *, /)
        double memory = 0;
        string operation = string.Empty; // Biến cờ (flag) để kiểm tra xem có phải là lần nhập số mới sau khi nhấn toán tử/kết quả không
        bool isOperationPerformed = false;
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button_Number_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            // Xử lý khi nhấn dấu thập phân (chỉ cho phép 1 dấu chấm)
            if (button.Text == ".")
            {
                if (!textBox1.Text.Contains("."))
                {
                    textBox1.Text += ".";
                }
                return;
            }

            // Nếu đang là số 0 hoặc sau khi thực hiện phép toán, xóa và bắt đầu số mới
            if ((textBox1.Text == "0") || (isOperationPerformed))
            {
                textBox1.Text = button.Text;
            }
            else
            {
                textBox1.Text += button.Text;
            }

            isOperationPerformed = false;
        }

        private void button_Operator_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            if (result != 0)
            {
                // Nếu đã có phép toán chờ, thực hiện phép toán trước (Tương tự như nút =)
                button_Equal.PerformClick();
                operation = button.Text;
            }
            else
            {
                // Sử dụng InvariantCulture để đảm bảo dấu chấm là dấu thập phân
                result = Double.Parse(textBox1.Text, CultureInfo.InvariantCulture);
                operation = button.Text;
            }

            isOperationPerformed = true;
        }

        private void button_Equal_Click(object sender, EventArgs e)
        {
            // Cờ kiểm tra tránh thực hiện phép toán nhiều lần liên tiếp khi nhấn =
            if (isOperationPerformed) return;

            // Sử dụng InvariantCulture để đảm bảo dấu chấm là dấu thập phân
            double currentValue = Double.Parse(textBox1.Text, CultureInfo.InvariantCulture);

            switch (operation)
            {
                case "+":
                    result = result + currentValue;
                    break;
                case "-":
                    result = result - currentValue;
                    break;
                case "x": 
                    result = result * currentValue;
                    break;
                case "/":
                    if (currentValue != 0)
                    {
                        result = result / currentValue;
                    }
                    else
                    {
                        textBox1.Text = "Lỗi: Chia cho 0";
                        return;
                    }
                    break;
            }

            textBox1.Text = result.ToString();
            operation = string.Empty; // Xóa phép toán chờ
            isOperationPerformed = true; // Đặt cờ để lần nhấn số tiếp theo sẽ bắt đầu số mới
        }

        private void Xoa_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";
            result = 0;
            operation = string.Empty;
            isOperationPerformed = false;
        }

        private void XoaCE_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";
        }

        private void Sqrt_Click(object sender, EventArgs e)
        {
            double currentValue = Double.Parse(textBox1.Text, CultureInfo.InvariantCulture);
            if (currentValue >= 0)
            {
                textBox1.Text = Math.Sqrt(currentValue).ToString();
            }
            else
            {
                textBox1.Text = "Lỗi";
            }
            isOperationPerformed = true;
        }

        private void BackSpace_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem textbox có nội dung để xóa không
            if (textBox1.Text.Length > 0)
            {
                // Xóa ký tự cuối cùng
                textBox1.Text = textBox1.Text.Remove(textBox1.Text.Length - 1, 1);
            }

            // Nếu sau khi xóa mà textbox rỗng, đặt lại thành "0"
            if (textBox1.Text == "")
            {
                textBox1.Text = "0";
            }
        }

        private void DoiDau_Click(object sender, EventArgs e)
        {
            if (Double.TryParse(textBox1.Text, out double currentValue))
            {
                currentValue = currentValue * -1;
                textBox1.Text = currentValue.ToString();
            }
        }

        private void NghichDao_Click(object sender, EventArgs e)
        {
            if (Double.TryParse(textBox1.Text, out double currentValue))
            {
                if (currentValue != 0)
                {
                    textBox1.Text = (1 / currentValue).ToString();
                }
                else
                {
                    textBox1.Text = "Lỗi: Chia cho 0";
                }
                isOperationPerformed = true;
            }
        }

        private void PhanTram_Click(object sender, EventArgs e)
        {
            if (Double.TryParse(textBox1.Text, out double currentValue))
            {
                if (operation == string.Empty)
                {
                    result = currentValue / 100;
                    textBox1.Text = result.ToString();
                }
                isOperationPerformed = true;
            }
        }

        private void MS_Click(object sender, EventArgs e)
        {
            if (Double.TryParse(textBox1.Text, out double currentValue))
            {
                memory = currentValue; 
            }
            isOperationPerformed = true;
        }

        private void MemoryRecall_Click(object sender, EventArgs e)
        {
            textBox1.Text = memory.ToString();
            isOperationPerformed = true;
        }

        private void MemoryClear_Click(object sender, EventArgs e)
        {
            memory = 0;
            isOperationPerformed = true;
        }

        private void MAdd_Click(object sender, EventArgs e)
        {
            if (Double.TryParse(textBox1.Text, out double currentValue))
            {
                memory += currentValue;
            }
            isOperationPerformed = true;
        }
    }
}

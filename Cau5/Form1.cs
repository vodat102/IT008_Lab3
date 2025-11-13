using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cau5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //thuc hien lay noi dung trong textbox1 + textbox2 va hien thi ket qua trong textbox3
            string text1 = textBox1.Text;
            double num1;
            while (!double.TryParse(text1, out num1))
            {
                MessageBox.Show("Vui lòng nhập một số hợp lệ trong TextBox1.");
                return;
            }
            string text2 = textBox2.Text;
            double num2;
            while (!double.TryParse(text2, out num2))
            {
                MessageBox.Show("Vui lòng nhập một số hợp lệ trong TextBox2.");
                return;
            }
            double sum = num1 + num2;
            textBox3.Text = sum.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string text1 = textBox1.Text;
            double num1;
            while (!double.TryParse(text1, out num1))
            {
                MessageBox.Show("Vui lòng nhập một số hợp lệ trong TextBox1.");
                return;
            }
            string text2 = textBox2.Text;
            double num2;
            while (!double.TryParse(text2, out num2))
            {
                MessageBox.Show("Vui lòng nhập một số hợp lệ trong TextBox2.");
                return;
            }
            double sum = num1 - num2;
            textBox3.Text = sum.ToString();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            string text1 = textBox1.Text;
            double num1;
            while (!double.TryParse(text1, out num1))
            {
                MessageBox.Show("Vui lòng nhập một số hợp lệ trong TextBox1.");
                return;
            }
            string text2 = textBox2.Text;
            double num2;
            while (!double.TryParse(text2, out num2))
            {
                MessageBox.Show("Vui lòng nhập một số hợp lệ trong TextBox2.");
                return;
            }
            double sum = num1 * num2;
            textBox3.Text = sum.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string text1 = textBox1.Text;
            double num1;
            while (!double.TryParse(text1, out num1))
            {
                MessageBox.Show("Vui lòng nhập một số hợp lệ trong TextBox1.");
                return;
            }
            string text2 = textBox2.Text;
            double num2;
            while (!double.TryParse(text2, out num2) || num2 == 0)
            {
                MessageBox.Show("Vui lòng nhập một số hợp lệ trong TextBox2.");
                return;
            }
            double sum = num1 / num2;
            textBox3.Text = sum.ToString();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cau2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //thuc hien ve lai chuoi 'Paint Event' tai vi tri ngau nhien tren form, dong thoi xoa toan bo noi dung da ve truoc do
            Random rand = new Random();
            Graphics g = this.CreateGraphics();
            g.Clear(this.BackColor);
            int x = rand.Next(0, this.ClientSize.Width - 100);
            int y = rand.Next(0, this.ClientSize.Height - 20);
            g.DrawString("Paint Event", new Font("Arial", 16), Brushes.Black, x, y); 

        }
    }
}

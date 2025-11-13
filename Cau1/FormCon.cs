using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace Cau1
{
    public partial class FormCon : Form
    {
        private Form1 formCha;
        public FormCon(Form1 form1)
        {
            InitializeComponent();
            formCha = form1;

            // Đảm bảo Form2_Load được gán
            this.Load += FormCon_Load;

            this.Activated += FormCon_Activated;
            this.Shown += FormCon_Shown;
            this.Deactivate += FormCon_Deactivate;
            this.Closing += FormCon_Closing;
            this.FormClosed += FormCon_Closed;

            // Gán sự kiện cho nút đóng Form Con (giả sử tên là btnDongFormCon)
            this.btnDongFormCon.Click += new EventHandler(this.btnDongFormCon_Click);
        }

        private void GhiSuKien(string TenSuKien)
        {
            string ThoiGian = DateTime.Now.ToString("HH:mm:ss");
            //  đặt Modifiers là Public
            formCha.listBox1.Items.Add($"{ThoiGian} - {TenSuKien}");
        }
        private void FormCon_Load(object sender, EventArgs e) =>  GhiSuKien("FormCon_Load");
        private void FormCon_Activated(object sender, EventArgs e) => GhiSuKien("FormCon_Activated");
        private void FormCon_Shown(object sender, EventArgs e) => GhiSuKien("FormCon_Shown");
        private void FormCon_Deactivate(object sender, EventArgs e) => GhiSuKien("FormCon_Deactivate");
        private void FormCon_Closing(object sender, CancelEventArgs e) => GhiSuKien("FormCon_Closing");
        private void FormCon_Closed(object sender, EventArgs e) =>  GhiSuKien("FormCon_Closed");
        private void btnDongFormCon_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

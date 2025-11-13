namespace Cau1
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.btnMoFormCon = new System.Windows.Forms.Button();
            this.btnDongForm = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 16;
            this.listBox1.Location = new System.Drawing.Point(105, 59);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(455, 324);
            this.listBox1.TabIndex = 0;
            // 
            // btnMoFormCon
            // 
            this.btnMoFormCon.Location = new System.Drawing.Point(622, 107);
            this.btnMoFormCon.Name = "btnMoFormCon";
            this.btnMoFormCon.Size = new System.Drawing.Size(113, 64);
            this.btnMoFormCon.TabIndex = 1;
            this.btnMoFormCon.Text = "Mở form con";
            this.btnMoFormCon.UseVisualStyleBackColor = true;
            this.btnMoFormCon.Click += new System.EventHandler(this.btnMoFormCon_Click);
            // 
            // btnDongForm
            // 
            this.btnDongForm.Location = new System.Drawing.Point(622, 220);
            this.btnDongForm.Name = "btnDongForm";
            this.btnDongForm.Size = new System.Drawing.Size(113, 64);
            this.btnDongForm.TabIndex = 2;
            this.btnDongForm.Text = "Đóng form";
            this.btnDongForm.UseVisualStyleBackColor = true;
            this.btnDongForm.Click += new System.EventHandler(this.btnDongForm_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnDongForm);
            this.Controls.Add(this.btnMoFormCon);
            this.Controls.Add(this.listBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnMoFormCon;
        private System.Windows.Forms.Button btnDongForm;
        public System.Windows.Forms.ListBox listBox1;
    }
}


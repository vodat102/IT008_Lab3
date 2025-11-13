namespace Cau1
{
    partial class FormCon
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
            this.btnDongFormCon = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnDongFormCon
            // 
            this.btnDongFormCon.Location = new System.Drawing.Point(319, 237);
            this.btnDongFormCon.Name = "btnDongFormCon";
            this.btnDongFormCon.Size = new System.Drawing.Size(159, 56);
            this.btnDongFormCon.TabIndex = 0;
            this.btnDongFormCon.Text = "Đóng form con";
            this.btnDongFormCon.UseVisualStyleBackColor = true;
            this.btnDongFormCon.Click += new System.EventHandler(this.btnDongFormCon_Click);
            // 
            // FormCon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnDongFormCon);
            this.Name = "FormCon";
            this.Text = "FormCon";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnDongFormCon;
    }
}
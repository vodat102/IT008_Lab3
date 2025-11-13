namespace cau4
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.formatToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.colorDialogToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.đỏToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.vàngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.xanhToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.đenToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.trắngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.formatToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // formatToolStripMenuItem
            // 
            this.formatToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.colorDialogToolStripMenuItem});
            this.formatToolStripMenuItem.Name = "formatToolStripMenuItem";
            this.formatToolStripMenuItem.Size = new System.Drawing.Size(70, 24);
            this.formatToolStripMenuItem.Text = "Format";
            // 
            // colorDialogToolStripMenuItem
            // 
            this.colorDialogToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.đỏToolStripMenuItem,
            this.vàngToolStripMenuItem,
            this.xanhToolStripMenuItem,
            this.đenToolStripMenuItem,
            this.trắngToolStripMenuItem});
            this.colorDialogToolStripMenuItem.Name = "colorDialogToolStripMenuItem";
            this.colorDialogToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.colorDialogToolStripMenuItem.Text = "Color Dialog";
            // 
            // đỏToolStripMenuItem
            // 
            this.đỏToolStripMenuItem.Name = "đỏToolStripMenuItem";
            this.đỏToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.đỏToolStripMenuItem.Text = "Đỏ";
            this.đỏToolStripMenuItem.Click += new System.EventHandler(this.đỏToolStripMenuItem_Click);
            // 
            // vàngToolStripMenuItem
            // 
            this.vàngToolStripMenuItem.Name = "vàngToolStripMenuItem";
            this.vàngToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.vàngToolStripMenuItem.Text = "Vàng";
            this.vàngToolStripMenuItem.Click += new System.EventHandler(this.vàngToolStripMenuItem_Click);
            // 
            // xanhToolStripMenuItem
            // 
            this.xanhToolStripMenuItem.Name = "xanhToolStripMenuItem";
            this.xanhToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.xanhToolStripMenuItem.Text = "Xanh";
            this.xanhToolStripMenuItem.Click += new System.EventHandler(this.xanhToolStripMenuItem_Click);
            // 
            // đenToolStripMenuItem
            // 
            this.đenToolStripMenuItem.Name = "đenToolStripMenuItem";
            this.đenToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.đenToolStripMenuItem.Text = "Đen";
            this.đenToolStripMenuItem.Click += new System.EventHandler(this.đenToolStripMenuItem_Click);
            // 
            // trắngToolStripMenuItem
            // 
            this.trắngToolStripMenuItem.Name = "trắngToolStripMenuItem";
            this.trắngToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.trắngToolStripMenuItem.Text = "Trắng";
            this.trắngToolStripMenuItem.Click += new System.EventHandler(this.trắngToolStripMenuItem_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem formatToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem colorDialogToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem đỏToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem vàngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem xanhToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem đenToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem trắngToolStripMenuItem;
    }
}


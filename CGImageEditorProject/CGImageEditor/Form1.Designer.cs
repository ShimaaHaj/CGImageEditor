
namespace ImageEditor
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
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.filtersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.negativeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.blackWhiteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contrastToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.constrastToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.blurToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.shiftRightToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.drawToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.m_freeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.colorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.m_myPicture = new System.Windows.Forms.PictureBox();
            this.m_openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.m_saveFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.سؤال4أToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.سؤال4بToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.سؤال4الحلToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.m_myPicture)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.filtersToolStripMenuItem,
            this.drawToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(600, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openToolStripMenuItem,
            this.saveToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.Size = new System.Drawing.Size(103, 22);
            this.openToolStripMenuItem.Text = "Open";
            this.openToolStripMenuItem.Click += new System.EventHandler(this.openToolStripMenuItem_Click);
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(103, 22);
            this.saveToolStripMenuItem.Text = "Save";
            this.saveToolStripMenuItem.Click += new System.EventHandler(this.saveToolStripMenuItem_Click);
            // 
            // filtersToolStripMenuItem
            // 
            this.filtersToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.negativeToolStripMenuItem,
            this.blackWhiteToolStripMenuItem,
            this.سؤال4أToolStripMenuItem,
            this.سؤال4بToolStripMenuItem,
            this.سؤال4الحلToolStripMenuItem,
            this.bToolStripMenuItem,
            this.cToolStripMenuItem,
            this.contrastToolStripMenuItem,
            this.constrastToolStripMenuItem,
            this.blurToolStripMenuItem,
            this.shiftRightToolStripMenuItem});
            this.filtersToolStripMenuItem.Name = "filtersToolStripMenuItem";
            this.filtersToolStripMenuItem.Size = new System.Drawing.Size(50, 20);
            this.filtersToolStripMenuItem.Text = "Filters";
            // 
            // negativeToolStripMenuItem
            // 
            this.negativeToolStripMenuItem.Name = "negativeToolStripMenuItem";
            this.negativeToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.negativeToolStripMenuItem.Text = "Negative";
            this.negativeToolStripMenuItem.Click += new System.EventHandler(this.negativeToolStripMenuItem_Click);
            // 
            // blackWhiteToolStripMenuItem
            // 
            this.blackWhiteToolStripMenuItem.Name = "blackWhiteToolStripMenuItem";
            this.blackWhiteToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.blackWhiteToolStripMenuItem.Text = "Black & White";
            this.blackWhiteToolStripMenuItem.Click += new System.EventHandler(this.blackWhiteToolStripMenuItem_Click);
            // 
            // bToolStripMenuItem
            // 
            this.bToolStripMenuItem.Name = "bToolStripMenuItem";
            this.bToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.bToolStripMenuItem.Text = "Brightness +";
            this.bToolStripMenuItem.Click += new System.EventHandler(this.brightnessPlusToolStripMenuItem_Click);
            // 
            // cToolStripMenuItem
            // 
            this.cToolStripMenuItem.Name = "cToolStripMenuItem";
            this.cToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.cToolStripMenuItem.Text = "Brighness -";
            this.cToolStripMenuItem.Click += new System.EventHandler(this.brightnessMinusToolStripMenuItem_Click);
            // 
            // contrastToolStripMenuItem
            // 
            this.contrastToolStripMenuItem.Name = "contrastToolStripMenuItem";
            this.contrastToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.contrastToolStripMenuItem.Text = "Contrast +";
            this.contrastToolStripMenuItem.Click += new System.EventHandler(this.contrastPlusToolStripMenuItem_Click);
            // 
            // constrastToolStripMenuItem
            // 
            this.constrastToolStripMenuItem.Name = "constrastToolStripMenuItem";
            this.constrastToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.constrastToolStripMenuItem.Text = "Stipple";
            this.constrastToolStripMenuItem.Click += new System.EventHandler(this.stippleToolStripMenuItem_Click);
            // 
            // blurToolStripMenuItem
            // 
            this.blurToolStripMenuItem.Name = "blurToolStripMenuItem";
            this.blurToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.blurToolStripMenuItem.Text = "Blur";
            this.blurToolStripMenuItem.Click += new System.EventHandler(this.blurToolStripMenuItem_Click);
            // 
            // shiftRightToolStripMenuItem
            // 
            this.shiftRightToolStripMenuItem.Name = "shiftRightToolStripMenuItem";
            this.shiftRightToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.shiftRightToolStripMenuItem.Text = "Shift Right";
            this.shiftRightToolStripMenuItem.Click += new System.EventHandler(this.shiftRightToolStripMenuItem_Click);
            // 
            // drawToolStripMenuItem
            // 
            this.drawToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.m_freeToolStripMenuItem,
            this.colorToolStripMenuItem});
            this.drawToolStripMenuItem.Name = "drawToolStripMenuItem";
            this.drawToolStripMenuItem.Size = new System.Drawing.Size(46, 20);
            this.drawToolStripMenuItem.Text = "Draw";
            this.drawToolStripMenuItem.Visible = false;
            // 
            // m_freeToolStripMenuItem
            // 
            this.m_freeToolStripMenuItem.Name = "m_freeToolStripMenuItem";
            this.m_freeToolStripMenuItem.Size = new System.Drawing.Size(103, 22);
            this.m_freeToolStripMenuItem.Text = "Free";
            // 
            // colorToolStripMenuItem
            // 
            this.colorToolStripMenuItem.Name = "colorToolStripMenuItem";
            this.colorToolStripMenuItem.Size = new System.Drawing.Size(103, 22);
            this.colorToolStripMenuItem.Text = "Color";
            // 
            // m_myPicture
            // 
            this.m_myPicture.Location = new System.Drawing.Point(9, 25);
            this.m_myPicture.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.m_myPicture.Name = "m_myPicture";
            this.m_myPicture.Size = new System.Drawing.Size(776, 407);
            this.m_myPicture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.m_myPicture.TabIndex = 1;
            this.m_myPicture.TabStop = false;
            // 
            // m_openFileDialog
            // 
            this.m_openFileDialog.FileName = "m_openFileDialog";
            // 
            // سؤال4أToolStripMenuItem
            // 
            this.سؤال4أToolStripMenuItem.Name = "سؤال4أToolStripMenuItem";
            this.سؤال4أToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.سؤال4أToolStripMenuItem.Text = "سؤال4(أ)";
            this.سؤال4أToolStripMenuItem.Click += new System.EventHandler(this.سؤال4أToolStripMenuItem_Click);
            // 
            // سؤال4بToolStripMenuItem
            // 
            this.سؤال4بToolStripMenuItem.Name = "سؤال4بToolStripMenuItem";
            this.سؤال4بToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.سؤال4بToolStripMenuItem.Text = "سؤال4(ب)";
            this.سؤال4بToolStripMenuItem.Click += new System.EventHandler(this.سؤال4بToolStripMenuItem_Click);
            // 
            // سؤال4الحلToolStripMenuItem
            // 
            this.سؤال4الحلToolStripMenuItem.Name = "سؤال4الحلToolStripMenuItem";
            this.سؤال4الحلToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.سؤال4الحلToolStripMenuItem.Text = "سؤال4(الحل)";
            this.سؤال4الحلToolStripMenuItem.Click += new System.EventHandler(this.سؤال4الحلToolStripMenuItem_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(600, 366);
            this.Controls.Add(this.m_myPicture);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.Name = "Form1";
            this.Text = "Computer Graphics Course";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.m_myPicture)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem filtersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem negativeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem bToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem drawToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem m_freeToolStripMenuItem;
        private System.Windows.Forms.PictureBox m_myPicture;
        private System.Windows.Forms.OpenFileDialog m_openFileDialog;
        private System.Windows.Forms.SaveFileDialog m_saveFileDialog;
        private System.Windows.Forms.ToolStripMenuItem blackWhiteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem colorToolStripMenuItem;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.ToolStripMenuItem contrastToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem constrastToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem blurToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem shiftRightToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem سؤال4أToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem سؤال4بToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem سؤال4الحلToolStripMenuItem;
    }
}


namespace InformationForm.MyWinFormsApp.Forms
{
    partial class LayoutForm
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
            menuStrip1 = new MenuStrip();
            studentsToolStripMenuItem = new ToolStripMenuItem();
            addStudentToolStripMenuItem = new ToolStripMenuItem();
            studentsListToolStripMenuItem = new ToolStripMenuItem();
            termToolStripMenuItem = new ToolStripMenuItem();
            addTermToolStripMenuItem = new ToolStripMenuItem();
            termsListToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.FromArgb(223, 213, 196);
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { studentsToolStripMenuItem, termToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(617, 53);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // studentsToolStripMenuItem
            // 
            studentsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { addStudentToolStripMenuItem, studentsListToolStripMenuItem });
            studentsToolStripMenuItem.Font = new Font("Times New Roman", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            studentsToolStripMenuItem.ForeColor = Color.MidnightBlue;
            studentsToolStripMenuItem.Name = "studentsToolStripMenuItem";
            studentsToolStripMenuItem.Size = new Size(180, 49);
            studentsToolStripMenuItem.Text = "Students";
            // 
            // addStudentToolStripMenuItem
            // 
            addStudentToolStripMenuItem.BackColor = Color.FromArgb(223, 213, 196);
            addStudentToolStripMenuItem.ForeColor = Color.MidnightBlue;
            addStudentToolStripMenuItem.Name = "addStudentToolStripMenuItem";
            addStudentToolStripMenuItem.Size = new Size(337, 50);
            addStudentToolStripMenuItem.Text = "Add Student";
            addStudentToolStripMenuItem.Click += addStudentToolStripMenuItem_Click;
            // 
            // studentsListToolStripMenuItem
            // 
            studentsListToolStripMenuItem.BackColor = Color.FromArgb(223, 213, 196);
            studentsListToolStripMenuItem.ForeColor = Color.MidnightBlue;
            studentsListToolStripMenuItem.Name = "studentsListToolStripMenuItem";
            studentsListToolStripMenuItem.Size = new Size(337, 50);
            studentsListToolStripMenuItem.Text = "Students List";
            studentsListToolStripMenuItem.Click += studentsListToolStripMenuItem_Click;
            // 
            // termToolStripMenuItem
            // 
            termToolStripMenuItem.BackColor = Color.FromArgb(223, 213, 196);
            termToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { addTermToolStripMenuItem, termsListToolStripMenuItem });
            termToolStripMenuItem.Font = new Font("Times New Roman", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            termToolStripMenuItem.ForeColor = Color.MidnightBlue;
            termToolStripMenuItem.Name = "termToolStripMenuItem";
            termToolStripMenuItem.Size = new Size(127, 49);
            termToolStripMenuItem.Text = "Term";
            // 
            // addTermToolStripMenuItem
            // 
            addTermToolStripMenuItem.BackColor = Color.FromArgb(223, 213, 196);
            addTermToolStripMenuItem.ForeColor = Color.MidnightBlue;
            addTermToolStripMenuItem.Name = "addTermToolStripMenuItem";
            addTermToolStripMenuItem.Size = new Size(300, 50);
            addTermToolStripMenuItem.Text = "Add Term";
            addTermToolStripMenuItem.Click += addTermToolStripMenuItem_Click;
            // 
            // termsListToolStripMenuItem
            // 
            termsListToolStripMenuItem.BackColor = Color.FromArgb(223, 213, 196);
            termsListToolStripMenuItem.ForeColor = Color.MidnightBlue;
            termsListToolStripMenuItem.Name = "termsListToolStripMenuItem";
            termsListToolStripMenuItem.Size = new Size(300, 50);
            termsListToolStripMenuItem.Text = "Terms List";
            termsListToolStripMenuItem.Click += termsListToolStripMenuItem_Click;
            // 
            // LayoutForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(223, 213, 196);
            BackgroundImage = Properties.Resources.studentForm_backGround;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(617, 544);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "LayoutForm";
            Text = "LayoutForm";
            WindowState = FormWindowState.Maximized;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem studentsToolStripMenuItem;
        private ToolStripMenuItem addStudentToolStripMenuItem;
        private ToolStripMenuItem studentsListToolStripMenuItem;
        private ToolStripMenuItem termToolStripMenuItem;
        private ToolStripMenuItem addTermToolStripMenuItem;
        private ToolStripMenuItem termsListToolStripMenuItem;
    }
}
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace InformationForm.MyWinFormsApp.Forms
{
    public partial class LayoutForm : Form
    {
        public LayoutForm()
        {
            InitializeComponent();
        }

        private void addStudentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddStudentForm addStudentForm = new AddStudentForm();
            addStudentForm.Show();
        }

        private void studentsListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StudentListForm studentListForm = new StudentListForm();
            studentListForm.Show();
        }

        private void addTermToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddTermForm addTermForm = new AddTermForm();
            addTermForm.Show();
        }

        private void termsListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TermListForm termsListForm = new TermListForm();
            termsListForm.Show();
        }
    }
}

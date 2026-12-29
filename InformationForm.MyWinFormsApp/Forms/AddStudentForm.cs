using InformationForm.BusinessLayer.Extensions;
using InformationForm.BusinessLayer.Validations;
using InformationForm.DataLayer.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.Json.Serialization;
using System.Windows.Forms;
using InformationForm.MyWinFormsApp.Forms;

namespace InformationForm.MyWinFormsApp.Forms
{
    public partial class AddStudentForm : Form
    {
        List<Student> students = new List<Student>();
        public AddStudentForm()
        {
            InitializeComponent();
        }

        private void addStudentButton_Click(object sender, EventArgs e)
        {
            string name = firstNameTextBox.Text;
            string lastName = lastNameTextBox.Text;
            string phoneNumber = phoneNumberTextBox.Text.ToPhoneFormat();
            if (!PhoneValidation.Validate(phoneNumber))
            {
                MessageBox.Show("Please enter your phone number correctly in 11 digits");
                return;
            }
            string nationalCode = nationalCodeTextBox.Text;
            Student st = new Student(name, lastName, phoneNumber, nationalCode);
            students.Add(st);

            studentDataGridView.DataSource = students;

            firstNameTextBox.Text = default;
            lastNameTextBox.Text = default;
            phoneNumberTextBox.Text = default;
            nationalCodeTextBox.Text = default;
        }

        private void showByMockButton_Click(object sender, EventArgs e)
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Files", "MockData", "students.json");
            string json = null;
            if(File.Exists(filePath))
            {
                json = File.ReadAllText(filePath);
            }
            else
            {
                MessageBox.Show("could not found mockdata file.");
                return;
            }
            List<Student>students=JsonConvert.DeserializeObject<List<Student>>(json);
            studentDataGridView.DataSource=students;
        }
    }
}

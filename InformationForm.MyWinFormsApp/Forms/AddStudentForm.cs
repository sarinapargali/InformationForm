using InformationForm.BusinessLayer.Extensions;
using InformationForm.BusinessLayer.Validations;
using InformationForm.BusinessLayer.Dtos;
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
using InformationForm.BusinessLayer.Businesses;

namespace InformationForm.MyWinFormsApp.Forms
{
    public partial class AddStudentForm : Form
    {
       
        public AddStudentForm()
        {
            InitializeComponent();
        }

        private void addStudentButton_Click(object sender, EventArgs e)
        {
            try
            {
                RegisterStudentByAdminDto dto = new RegisterStudentByAdminDto()
                {
                    name = firstNameTextBox.Text,
                    lastName = lastNameTextBox.Text,
                    phoneNumber = phoneNumberTextBox.Text.ToPhoneFormat(),
                    nationalCode = nationalCodeTextBox.Text,
                };

                if (!PhoneValidation.Validate(dto.phoneNumber))
                {
                    MessageBox.Show("Please enter your phone number correctly in 11 digits");
                    return;
                }

                StudentBusiness studentBusiness = new StudentBusiness();
                studentBusiness.RegisterByAdmin(dto);


                studentDataGridView.DataSource = studentBusiness.GetStudents();

                firstNameTextBox.Text = default;
                lastNameTextBox.Text = default;
                phoneNumberTextBox.Text = default;
                nationalCodeTextBox.Text = default;
            }
            catch (Exception ex)
            {
                MessageBox.Show("System error occurred.");
                return;
            }
            }
        
        private void showByMockButton_Click(object sender, EventArgs e)
        {
            StudentBusiness studentBusiness = new StudentBusiness();

            studentDataGridView.DataSource=studentBusiness.LoadStudentMockData();
        }
    }
}

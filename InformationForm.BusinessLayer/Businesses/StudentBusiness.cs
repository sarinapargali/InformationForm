using InformationForm.DataLayer.Models;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using System.Xml.Linq;
using InformationForm.BusinessLayer.Dtos;

namespace InformationForm.BusinessLayer.Businesses
{
    public partial class StudentBusiness
    {
        private static List<Student> students = new List<Student>();
        public bool Register(RegisterDto dto)
        {
            bool isSuccessfulRegister = false;

            Student st = new Student(dto.name, dto.lastName, dto.phoneNumber, dto.nationalCode);
            students.Add(st);
            isSuccessfulRegister = true;
            if (isSuccessfulRegister)
            {
                NotifyManager();
            }
            return isSuccessfulRegister;
        }
        private void NotifyManager()
        {

        }

        public List<Student> GetStudents()
        {
            return students;
        }

    }
}

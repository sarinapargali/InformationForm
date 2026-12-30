using InformationForm.BusinessLayer.Dtos;
using InformationForm.DataLayer.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
namespace InformationForm.BusinessLayer.Businesses
{
    public partial class StudentBusiness
    {
        public List<Student> LoadStudentMockData()
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Files", "MockData", "students.json");
            string json = null;
            if (File.Exists(filePath))
            {
                json = File.ReadAllText(filePath);
            }
            else
            {
                throw new Exception(message: "Could not finde the file");
            }
            List<Student> students = JsonConvert.DeserializeObject<List<Student>>(json);
            return students;
        }
        public bool RegisterByAdmin(RegisterStudentByAdminDto dto)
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
        
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace InformationForm.DataLayer.Models
{
    public class Student:User
    {
        public Student(): base("","","","")
        {

        }
        public Student(string  name,string lastName,string mobileNumber,string nationalCode):base(name, lastName, mobileNumber, nationalCode)
        {
            
        }
        public Student(string name, string lastName, string mobileNumber, string nationalCode,DateTime birthDate):this(name, lastName, mobileNumber, nationalCode)
        {
            if (birthDate==DateTime.MinValue)
            {
                throw new Exception("please enter your birth date correct and complete.");
                
            }
            BirthDate=birthDate;
        }
       
    }
}

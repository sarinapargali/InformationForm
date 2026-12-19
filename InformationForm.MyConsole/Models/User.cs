using System;
using System.Collections.Generic;
using System.Text;

namespace InformationForm.MyConsole.Models
{
    internal class User
    {
        public User(string name, string lastName, string mobileNumber, string nationalCode)
        {
            if (string.IsNullOrEmpty(mobileNumber) || string.IsNullOrEmpty(name) || string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(nationalCode))
            {
                throw new Exception("please enter all the informations completely.");
            }
            FirstName = name;
            LastName = lastName;
            MobileNumber = mobileNumber;
            NationalCode = nationalCode;
        }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MobileNumber { get; set; }
        public string NationalCode { get; set; }
        public DateTime BirthDate { get; set; }
    }
}

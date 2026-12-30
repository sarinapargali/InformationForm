using System;
using System.Collections.Generic;
using System.Text;

namespace InformationForm.DataLayer.Models
{
    public abstract class User
    {
        public User(string name, string lastName, string phoneNumber, string nationalCode)
        {
            //if (string.IsNullOrEmpty(mobileNumber) || string.IsNullOrEmpty(name) || string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(nationalCode))
            //{
            //    throw new Exception("please enter all the informations completely.");
            //}
           
            FirstName = name;
            LastName = lastName;
            PhoneNumber = phoneNumber;
            NationalCode = nationalCode;
        }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string NationalCode { get; set; }
        public DateTime BirthDate { get; set; }
    }
}

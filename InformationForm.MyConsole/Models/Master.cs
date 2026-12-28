using System;
using System.Collections.Generic;
using System.Text;

namespace InformationForm.MyConsole.Models
{
    internal class Master : User
    {
        public Master(string name, string lastName, string mobileNumber, string nationalCode) : base(name, lastName, mobileNumber, nationalCode)
        {

        }
        public string Card {  get; set; }
    }
}

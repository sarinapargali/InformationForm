using System;
using System.Collections.Generic;
using System.Text;

namespace InformationForm.DataLayer.Models
{
    public class Master : User
    {
        public Master(string name, string lastName, string mobileNumber, string nationalCode,string card) : base(name, lastName, mobileNumber, nationalCode)
        {
            Card = card;
        }
        public string Card {  get; set; }
    }
}

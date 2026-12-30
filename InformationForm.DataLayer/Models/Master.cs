using System;
using System.Collections.Generic;
using System.Text;

namespace InformationForm.DataLayer.Models
{
    public class Master : User
    {
        public Master(string name, string lastName, string phoneNumber, string nationalCode,string card) : base(name, lastName, phoneNumber, nationalCode)
        {
            Card = card;
        }
        public string Card {  get; set; }
    }
}

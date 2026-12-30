using System;
using System.Collections.Generic;
using System.Text;

namespace InformationForm.BusinessLayer.Dtos
{
    public sealed class RegisterDto
    {
        public string name { get; set; }
        public string lastName { get; set; }
        public string phoneNumber { get; set; }
        public string nationalCode { get; set; }
        public string LastDocument {  get; set; }
    }
}

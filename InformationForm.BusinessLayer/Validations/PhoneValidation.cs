using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace InformationForm.BusinessLayer.Validations
{
    public static class PhoneValidation
    {
        public static bool Validate(string phone)
        {
            if (phone == null)
                return false;
            phone=phone.Trim();
            if (phone.Length!=11)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

    }
}

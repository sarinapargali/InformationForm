using System;
using System.Collections.Generic;
using System.Text;

namespace InformationForm.BusinessLayer.Extensions
{
    public static class StringExtensions
    {
        public static string ToPhoneFormat(this string str)
        {
            str = str.Trim();
            if (str.StartsWith("+98"))
            {
                str = str.Replace("+98", "0");
            }
            if (str.Length==10&str.StartsWith("9"))
                {
                str = "0" + str;
            }
            return str;
        }
    }
}

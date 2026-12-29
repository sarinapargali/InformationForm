using InformationForm.DataLayer.Models;

namespace InformationForm.MyConsole
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, What is your name?");
            string name=Console.ReadLine();
            Console.WriteLine("Please enter your phone number.");
            string phoneNumber=Console.ReadLine();
            if (string.IsNullOrEmpty(phoneNumber))
            {
                return;
            }
            if (phoneNumber.StartsWith("+98"))
            {
                phoneNumber = phoneNumber.Replace("+98", "0");
            }
            if (phoneNumber.Length==10 & phoneNumber.StartsWith("9"))
            {
                phoneNumber = "0" + phoneNumber; 
            }
            Console.WriteLine($"{name}!your phone number is {phoneNumber}");
            try
            {
                DateTime date = DateTime.Now.AddYears(-21);
                Student s1 = new(name: name, lastName: "pargali", mobileNumber: phoneNumber, nationalCode: "0200565818");
                Student s2 = new(name: name, lastName: "pargali", mobileNumber: phoneNumber, nationalCode: "0200565818", birthDate: date);
            }
            catch (Exception ex)
            {
                throw;
            }
            
        }
    }
}

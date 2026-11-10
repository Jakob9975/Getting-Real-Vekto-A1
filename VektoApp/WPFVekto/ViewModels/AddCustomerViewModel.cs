using System;
using System.Collections.Generic;
using System.Text;
using WPFVekto.Models;

namespace WPFVekto.ViewModels
{
    public class AddCustomerViewModel(CustomerRepository customerRepo)
    {
        private CustomerRepository customerRepo = customerRepo;

        public bool EnterCustomerDetails(string name, string phoneNumber)
        {
            phoneNumber = NormalizePhoneNumber(phoneNumber);

            if (AllowSaving(name, phoneNumber))
            {
                customerRepo.CreateCustomer(name, phoneNumber);
                return true;
            }

            return false;
        }

        public bool IsPhoneNumberAvailable(string phoneNumber)
        {
            phoneNumber = NormalizePhoneNumber(phoneNumber);

            return !customerRepo.PhoneNumberExists(phoneNumber);
        }

        public bool IsValidPhoneNumber(string phoneNumber)
        {
            phoneNumber = NormalizePhoneNumber(phoneNumber);

            return (phoneNumber.All(Char.IsDigit)
                && phoneNumber.Length == 8
                && int.TryParse(phoneNumber, out int _));
        }

        public bool AllowSaving(string name, string phoneNumber)
        {
            return (name != ""
                && phoneNumber != ""
                && IsValidPhoneNumber(phoneNumber)
                && !IsPhoneNumberAvailable(phoneNumber));
        }

        private string NormalizePhoneNumber(string phoneNumber)
        {            
            return phoneNumber.Replace(" ", "");
        }


    }
}

using System;
using System.Collections.Generic;
using System.Text;
using VektoAppConsole.Domain;

namespace VektoAppConsole.Application
{
    public class CustomerController
    {
        private CustomerRepository customerRepo = new CustomerRepository();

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

        public bool IsUsedPhoneNumber(string phoneNumber)
        {
            phoneNumber = NormalizePhoneNumber(phoneNumber);

            if (customerRepo.CustomerList.Count == 0) return false;

            foreach (Customer customer in customerRepo.CustomerList)
            {
                if (customer.PhoneNumber == phoneNumber) return true;
            }

            return false;
        }

        public bool IsValidPhoneNumber(string phoneNumber)
        {
            phoneNumber = NormalizePhoneNumber(phoneNumber);

            if (phoneNumber.All(Char.IsDigit)
                && phoneNumber.Length == 8 
                && int.TryParse(phoneNumber, out int phoneNumberInt))
            {
                return true;
            }

            return false;
        }

        public bool AllowSaving(string name, string phoneNumber)
        {
            if (name != "" 
                && phoneNumber != "" 
                && IsValidPhoneNumber(phoneNumber) 
                && !IsUsedPhoneNumber(phoneNumber))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private string NormalizePhoneNumber(string phoneNumber)
        {            
            return phoneNumber.Replace(" ", "");
        }


    }
}

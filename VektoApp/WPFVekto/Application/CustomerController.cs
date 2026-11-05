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
            return customerRepo.IsUsedPhoneNumber(phoneNumber);
        }

        public bool IsValidPhoneNumber(string phoneNumber)
        {
            phoneNumber = NormalizePhoneNumber(phoneNumber);

            if (phoneNumber.Length == 8 && int.TryParse(phoneNumber, out int phoneNumberInt))
            {
                return true;
            }

            return false;
        }

        public bool AllowSaving(string name, string phoneNumber)
        {
            phoneNumber = NormalizePhoneNumber(phoneNumber);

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
            string normalized = "";

            foreach (char ch in phoneNumber)
            {
                if (ch >= '0' && ch <= '9')
                {
                    normalized += ch;
                }
            }

            return normalized;
        }


    }
}

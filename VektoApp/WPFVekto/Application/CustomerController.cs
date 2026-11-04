using System;
using System.Collections.Generic;
using System.Text;
using VektoAppConsole.Domain;

namespace VektoAppConsole.Application
{
    public class CustomerController
    {
        private CustomerRepository customerRepo = new CustomerRepository();

        public void EnterCustomerDetails(string name, string phoneNumber)
        {
            customerRepo.CreateCustomer(name, phoneNumber);
        }

        public bool IsUsedPhoneNumber(string phoneNumber)
        {
            phoneNumber = phoneNumber.Replace(" ", "");
            return customerRepo.IsUsedPhoneNumber(phoneNumber);
        }

        public bool IsValidPhoneNumber(string phoneNumber)
        {
            phoneNumber = phoneNumber.Replace(" ", "");

            if (phoneNumber.Length == 8 && int.TryParse(phoneNumber, out int phoneNumberInt))
            {
                return true;
            }

            return false;
        }

    }
}

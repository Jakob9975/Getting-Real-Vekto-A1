using System;
using System.Collections.Generic;
using System.Text;

namespace VektoAppConsole.Application
{
    public class CustomerController
    {
        private string? pendingName;
        private string? pendingPhoneNumber;

        private CustomerRepository customerRepo = new CustomerRepository();

        public void EnterCustomerDetails(string name, string phoneNumber)
        {
            pendingName = name;
            pendingPhoneNumber = phoneNumber;
        }

        public void ConfirmRegistration()
        {
            if (pendingName != null && pendingPhoneNumber != null)
            {
                customerRepo.CreateCustomer(pendingName, pendingPhoneNumber);
            }
        }
    }
}

using System.Windows.Input;
using WPFVekto.Commands;
using WPFVekto.Models;

namespace WPFVekto.ViewModels
{
    public class CustomerEditorViewModel : ViewModelBase
    {
        private CustomerRepository _customerRepo;
        private Customer? _originalCustomer;
        private string _name = "";
        private string _phoneNumber = "";
        private bool _canSave;
        private string _validationMessage = "";

        public string Name
        {
            get { return _name; }
            set
            {
                _name = value;
                OnPropertyChanged();
                Validate();
            }
        }

        public string PhoneNumber
        {
            get { return _phoneNumber; }
            set
            {
                _phoneNumber = value;
                OnPropertyChanged();
                Validate();
            }
        }

        public bool IsEditing
        {
            get { return _originalCustomer != null; }
        }

        public bool CanSave
        {
            get { return _canSave; }
            private set
            {
                _canSave = value;
                OnPropertyChanged();
            }
        }

        public string ValidationMessage
        {
            get { return _validationMessage; }
            private set
            {
                _validationMessage = value;
                OnPropertyChanged();
            }
        }

        public ICommand SaveCustomerCommand { get; } = new SaveCustomerCommand();

        public event Action? Saved;

        public CustomerEditorViewModel(CustomerRepository customerRepo, Customer? customer = null)
        {
            _customerRepo = customerRepo;
            _originalCustomer = customer;

            if (customer != null)
            {
                _name = customer.Name;
                _phoneNumber = customer.PhoneNumber;
                Validate();
            }
        }

        public bool Save()
        {
            Validate();

            if (!CanSave)
            {
                if (ValidationMessage == "")
                {
                    ValidationMessage = "Kunden kunne ikke gemmes.";
                }
                return false;
            }

            if (_originalCustomer == null)
            {
                _customerRepo.CreateCustomer(Name, PhoneNumber);
            }
            else
            {
                _customerRepo.UpdateCustomer(_originalCustomer, Name, PhoneNumber);
            }

            if (Saved != null)
            {
                Saved();
            }

            return true;
        }

        private void Validate()
        {
            string normalizedPhoneNumber = CustomerValidator.NormalizePhoneNumber(PhoneNumber);

            if (IsPhoneNumberTaken(normalizedPhoneNumber))
            {
                ValidationMessage = "Telefonnummer er allerede i brug.";
                CanSave = false;
            }
            else if (!CustomerValidator.IsValidPhoneNumber(normalizedPhoneNumber))
            {
                if (normalizedPhoneNumber.Length >= 8)
                {
                    ValidationMessage = "Ugyldigt telefonnummer skriv som '12 34 56 78' eller '12345678'";
                }
                else
                {
                    ValidationMessage = "";
                }
                CanSave = false;
            }
            else if (string.IsNullOrWhiteSpace(Name))
            {
                ValidationMessage = "Navn skal udfyldes.";
                CanSave = false;
            }
            else
            {
                ValidationMessage = "";
                CanSave = true;
            }
        }

        private bool IsPhoneNumberTaken(string normalizedPhoneNumber)
        {
            if (_originalCustomer != null && _originalCustomer.PhoneNumber == normalizedPhoneNumber)
            {
                return false;
            }

            return _customerRepo.PhoneNumberExists(normalizedPhoneNumber);
        }
    }
}

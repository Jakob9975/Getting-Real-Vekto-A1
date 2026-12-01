using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using WPFVekto.Models;

namespace WPFVekto.ViewModels
{
    public class EditCustomerViewModel : INotifyPropertyChanged
    {
        private CustomerRepository customerRepo;
        public event PropertyChangedEventHandler? PropertyChanged;

        private string statusFieldContent = "";
        private string statusFieldPhoneContent = "";
        private string textBoxName = "";
        private string textBoxPhone = "";
        private bool canSave = false;

        public string StatusFieldContent
        {
            get { return statusFieldContent; }
            set
            {
                statusFieldContent = value;
                OnPropertyChanged(nameof(StatusFieldContent));
            }
        }

        public string StatusFieldPhoneContent
        {
            get { return statusFieldPhoneContent; }
            set
            {
                statusFieldPhoneContent = value;
                OnPropertyChanged(nameof(StatusFieldPhoneContent));
            }
        }

        public string TextBoxName
        {
            get { return textBoxName; }
            set
            {
                textBoxName = value;
                OnPropertyChanged(nameof(TextBoxName));
                RefreshCanSave();
            }
        }

        public string TextBoxPhone
        {
            get { return textBoxPhone; }
            set
            {
                textBoxPhone = value;
                OnPropertyChanged(nameof(TextBoxPhone));
                UpdatePhoneStatus();   // replaces phoneTxtBox_TextChanged
                RefreshCanSave();
            }
        }

        public bool CanSave
        {
            get { return canSave; }
            set
            {
                canSave = value;
                OnPropertyChanged(nameof(CanSave));
            }
        }

        public bool EnterCustomerDetails(string name, string phoneNumber)
        {
            phoneNumber = NormalizePhoneNumber(phoneNumber);

            if (AllowSaving(name, phoneNumber))
            {
                customerRepo.CreateCustomer(name, phoneNumber);
                StatusFieldContent = "Gemt!";
                CanSave = false;
                return true;
            }

            StatusFieldContent = "Kunden kunne ikke gemmes.";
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
                && IsPhoneNumberAvailable(phoneNumber));   // was !IsPhoneNumberAvailable, see note below
        }

        private string NormalizePhoneNumber(string phoneNumber)
        {
            return phoneNumber.Replace(" ", "");
        }

        public void SetRepository(CustomerRepository customerRepository)
        {
            customerRepo = customerRepository;
        }

        // VIEW LOGIC

        private void UpdatePhoneStatus()
        {
            if (!IsPhoneNumberAvailable(TextBoxPhone))
            {
                StatusFieldPhoneContent = "Telefonnummer er allerede i brug.";
            }
            else if (!IsValidPhoneNumber(TextBoxPhone) && NormalizePhoneNumber(TextBoxPhone).Length >= 8)
            {
                StatusFieldPhoneContent = "Ugyldigt telefonnummer skriv som '12 34 56 78' eller '12345678'";
            }
            else
            {
                StatusFieldPhoneContent = "";
            }
        }

        private void RefreshCanSave()
        {
            CanSave = AllowSaving(TextBoxName, TextBoxPhone);
        }

        protected void OnPropertyChanged(string propertyName = null)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
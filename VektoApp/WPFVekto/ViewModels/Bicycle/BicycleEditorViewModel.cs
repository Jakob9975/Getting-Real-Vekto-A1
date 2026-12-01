using System.ComponentModel;
using System.Windows.Input;
using WPFVekto.Commands;
using WPFVekto.Models;

namespace WPFVekto.ViewModels
{
    public class BicycleEditorViewModel : ViewModelBase
    {
        private BicycleRepository _bicycleRepo;
        private Bicycle? _originalBicycle;
        private string _make = "";
        private string _model = "";
        private bool _canSave;
        private string _validationMessage = "";

        public CustomerListViewModel CustomerList { get; }

        public string Make
        {
            get { return _make; }
            set
            {
                _make = value;
                OnPropertyChanged();
                Validate();
            }
        }

        public string Model
        {
            get { return _model; }
            set
            {
                _model = value;
                OnPropertyChanged();
                Validate();
            }
        }

        public bool IsEditing
        {
            get { return _originalBicycle != null; }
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

        public ICommand SaveBicycleCommand { get; } = new SaveBicycleCommand();

        public event Action? Saved;

        public BicycleEditorViewModel(BicycleRepository bicycleRepo, CustomerRepository customerRepo, Bicycle? bicycle = null)
        {
            _bicycleRepo = bicycleRepo;
            _originalBicycle = bicycle;
            CustomerList = new CustomerListViewModel(customerRepo);

            if (bicycle != null)
            {
                _make = bicycle.Make;
                _model = bicycle.Model;
                SelectOwner(bicycle.Owner);
            }

            CustomerList.PropertyChanged += OnCustomerListChanged;

            Validate();
        }

        public bool Save()
        {
            Validate();

            if (!CanSave || CustomerList.SelectedCustomer == null)
            {
                return false;
            }

            Customer owner = CustomerList.SelectedCustomer.Customer;

            if (_originalBicycle == null)
            {
                _bicycleRepo.CreateBicycle(new Bicycle(Make, Model, owner));
            }
            else
            {
                _bicycleRepo.UpdateBicycle(_originalBicycle, Make, Model, owner);
            }

            if (Saved != null)
            {
                Saved();
            }

            return true;
        }

        private void SelectOwner(Customer? owner)
        {
            foreach (CustomerItemViewModel item in CustomerList.Customers)
            {
                if (item.Customer == owner)
                {
                    CustomerList.SelectedCustomer = item;
                }
            }
        }

        private void OnCustomerListChanged(object? sender, PropertyChangedEventArgs e)
        {
            Validate();
        }

        private void Validate()
        {
            if (string.IsNullOrWhiteSpace(Make) || string.IsNullOrWhiteSpace(Model))
            {
                ValidationMessage = "Udfyld mærke og model.";
                CanSave = false;
            }
            else if (CustomerList.SelectedCustomer == null)
            {
                ValidationMessage = "Vælg en ejer på listen.";
                CanSave = false;
            }
            else
            {
                ValidationMessage = "";
                CanSave = true;
            }
        }
    }
}

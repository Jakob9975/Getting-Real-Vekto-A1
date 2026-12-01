using System.Windows.Input;
using WPFVekto.ViewModels;

namespace WPFVekto.Commands
{
    public class EditCustomerCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object? parameter)
        {
            if (parameter is ViewCustomersViewModel vm)
            {
                return vm.CustomerList.SelectedCustomer != null;
            }
            return false;
        }

        public void Execute(object? parameter)
        {
            if (parameter is ViewCustomersViewModel vm && vm.CustomerList.SelectedCustomer != null)
            {
                vm.OpenCustomerEditor(vm.CustomerList.SelectedCustomer);
            }
        }
    }
}

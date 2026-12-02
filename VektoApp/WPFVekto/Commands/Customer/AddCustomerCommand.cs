using System.Windows.Input;
using WPFVekto.ViewModels;

namespace WPFVekto.Commands
{
    public class AddCustomerCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            if (parameter is ViewCustomersViewModel vm)
            {
                vm.OpenCustomerEditor();
            }
        }
    }
}

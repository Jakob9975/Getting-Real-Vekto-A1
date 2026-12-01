using System.Windows.Input;
using WPFVekto.ViewModels;

namespace WPFVekto.Commands
{
    public class SaveCustomerCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object? parameter)
        {
            if (parameter is CustomerEditorViewModel vm)
            {
                return vm.CanSave;
            }
            return false;
        }

        public void Execute(object? parameter)
        {
            if (parameter is CustomerEditorViewModel vm)
            {
                vm.Save();
            }
        }
    }
}

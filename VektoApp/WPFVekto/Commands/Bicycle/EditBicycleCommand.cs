using System.Windows.Input;
using WPFVekto.ViewModels;

namespace WPFVekto.Commands
{
    public class EditBicycleCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object? parameter)
        {
            if (parameter is ViewBicyclesViewModel vm)
            {
                return vm.BicycleList.SelectedBicycle != null;
            }
            return false;
        }

        public void Execute(object? parameter)
        {
            if (parameter is ViewBicyclesViewModel vm && vm.BicycleList.SelectedBicycle != null)
            {
                vm.OpenBicycleEditor(vm.BicycleList.SelectedBicycle);
            }
        }
    }
}

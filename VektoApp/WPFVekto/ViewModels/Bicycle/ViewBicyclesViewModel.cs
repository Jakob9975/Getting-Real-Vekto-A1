using System.Windows.Input;
using WPFVekto.Commands;
using WPFVekto.Models;

namespace WPFVekto.ViewModels
{
    public class ViewBicyclesViewModel : ViewModelBase
    {
        private BicycleRepository _bicycleRepo;

        private CustomerRepository _customerRepo;

        public BicycleListViewModel BicycleList { get; }

        public ICommand AddBicycleCommand { get; } = new AddBicycleCommand();
        public ICommand EditBicycleCommand { get; } = new EditBicycleCommand();
        public ICommand DeleteBicycleCommand { get; } = new DeleteBicycleCommand();

        // A publisher that the related winodws subscrive to
        public event Action<EditBicycleViewModel>? BicycleEditorRequested;

        public ViewBicyclesViewModel(BicycleRepository bicycleRepo, CustomerRepository customerRepo)
        {
            _bicycleRepo = bicycleRepo;
            _customerRepo = customerRepo;
            BicycleList = new BicycleListViewModel(bicycleRepo);
        }

        public EditBicycleViewModel CreateBicycleEditorViewModel(BicycleItemViewModel? bicycleItem = null)
        {
            if (bicycleItem == null)
            {
                return new EditBicycleViewModel(_bicycleRepo, _customerRepo);
            }

            EditBicycleViewModel editor = new EditBicycleViewModel(_bicycleRepo, _customerRepo, bicycleItem.Bicycle);

            // Subscrive the ItemViewModel Refresh method to the VM Saved event so the information inside the item gets updated on save
            editor.Saved += bicycleItem.Refresh;

            return editor;
        }

        // Called by AddBicycleCommand and EditBicycleCommand.
        // Creates the editor and raises BicycleEditorRequested
        public void OpenBicycleEditor(BicycleItemViewModel? bicycleItem = null)
        {
            EditBicycleViewModel editor = CreateBicycleEditorViewModel(bicycleItem);

            // Raising the event calls every subscribed method with the editor (ViewBicyclesWindow.OpenBicycleEditor).
            // The event is null when nobody has subscribed
            if (BicycleEditorRequested != null)
            {
                BicycleEditorRequested(editor);
            }
        }

        public void DeleteSelectedBicycle()
        {
            if (BicycleList.SelectedBicycle != null)
            {
                _bicycleRepo.DeleteBicycle(BicycleList.SelectedBicycle.Bicycle);
            }
        }
    }
}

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

        public event Action<BicycleEditorViewModel>? BicycleEditorRequested;

        public ViewBicyclesViewModel(BicycleRepository bicycleRepo, CustomerRepository customerRepo)
        {
            _bicycleRepo = bicycleRepo;
            _customerRepo = customerRepo;
            BicycleList = new BicycleListViewModel(bicycleRepo);
        }

        public BicycleEditorViewModel CreateBicycleEditorViewModel(BicycleItemViewModel? bicycleItem = null)
        {
            if (bicycleItem == null)
            {
                return new BicycleEditorViewModel(_bicycleRepo, _customerRepo);
            }

            BicycleEditorViewModel editor = new BicycleEditorViewModel(_bicycleRepo, _customerRepo, bicycleItem.Bicycle);

            editor.Saved += bicycleItem.Refresh;

            return editor;
        }

        public void OpenBicycleEditor(BicycleItemViewModel? bicycleItem = null)
        {
            BicycleEditorViewModel editor = CreateBicycleEditorViewModel(bicycleItem);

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

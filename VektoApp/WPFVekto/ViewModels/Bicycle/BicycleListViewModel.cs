using System.Collections.ObjectModel;
using System.Collections.Specialized;
using WPFVekto.Models;

namespace WPFVekto.ViewModels
{
    public class BicycleListViewModel : ViewModelBase
    {
        private BicycleRepository _bicycleRepo;
        private BicycleItemViewModel? _selectedBicycle;
        private string _bicycleSearch = "";

        public ObservableCollection<BicycleItemViewModel> Bicycles { get; }

        public BicycleItemViewModel? SelectedBicycle
        {
            get { return _selectedBicycle; }
            set
            {
                _selectedBicycle = value;
                OnPropertyChanged();
            }
        }

        public string BicycleSearch
        {
            get { return _bicycleSearch; }
            set
            {
                _bicycleSearch = value;
                OnPropertyChanged();
                FilterBicycles();
            }
        }

        public BicycleListViewModel(BicycleRepository bicycleRepo)
        {
            _bicycleRepo = bicycleRepo;
            Bicycles = new ObservableCollection<BicycleItemViewModel>();

            _bicycleRepo.BicycleList.CollectionChanged += OnBicyclesChanged;

            FilterBicycles();
        }

        private void OnBicyclesChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            FilterBicycles();
        }

        private void FilterBicycles()
        {
            Bicycles.Clear();
            SelectedBicycle = null;

            foreach (Bicycle bicycle in _bicycleRepo.FindBicycle(_bicycleSearch))
            {
                Bicycles.Add(new BicycleItemViewModel(bicycle));
            }
        }
    }
}

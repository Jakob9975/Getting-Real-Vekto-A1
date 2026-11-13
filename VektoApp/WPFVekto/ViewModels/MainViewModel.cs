using System.Collections.ObjectModel;
using System.ComponentModel;
using WPFVekto.Models;
using System.Timers;

namespace WPFVekto.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private CustomerRepository customerRepo = new();
        public CustomerRepository CustomerRepo { get { return customerRepo; } set; } 
        private BicycleRepository bicycleRepo = new();
        public BicycleRepository BicycleRepo { get { return bicycleRepo; } set; }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName = null)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        public ObservableCollection<Bicycle> Bicycles { get; }

        public MainViewModel()
        {
            Bicycles = bicycleRepo.BicycleList;
        }
    }
}

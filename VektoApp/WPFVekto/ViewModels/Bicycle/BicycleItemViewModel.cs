using WPFVekto.Models;

namespace WPFVekto.ViewModels
{
    public class BicycleItemViewModel : ViewModelBase
    {
        private Bicycle _bicycle;

        public string Make
        {
            get { return _bicycle.Make; }
        }

        public string Model
        {
            get { return _bicycle.Model; }
        }

        public string OwnerName
        {
            get
            {
                if (_bicycle.Owner == null)
                {
                    return "";
                }
                return _bicycle.Owner.Name;
            }
        }

        public string OwnerPhoneNumber
        {
            get
            {
                if (_bicycle.Owner == null)
                {
                    return "";
                }
                return _bicycle.Owner.PhoneNumber;
            }
        }

        public Bicycle Bicycle
        {
            get { return _bicycle; }
        }

        public BicycleItemViewModel(Bicycle bicycle)
        {
            _bicycle = bicycle;
        }

        public void Refresh()
        {
            OnPropertyChanged(nameof(Make));
            OnPropertyChanged(nameof(Model));
            OnPropertyChanged(nameof(OwnerName));
            OnPropertyChanged(nameof(OwnerPhoneNumber));
        }
    }
}

using System.Windows;
using WPFVekto.Models;
using WPFVekto.ViewModels;

namespace WPFVekto
{
    /// <summary>
    /// Interaction logic for AddBicycleWindow.xaml
    /// </summary>
    public partial class AddBicycleWindow : Window
    {

        AddBicycleViewModel mvm;

        public AddBicycleWindow(CustomerRepository customerRepository, BicycleRepository bicycleRepository)
        {
            InitializeComponent();
            mvm = new AddBicycleViewModel(customerRepository, bicycleRepository);
            DataContext = mvm;
        }

        private void saveBtn_Click(object sender, RoutedEventArgs e)
        {
            mvm.Save();
            Close();
            MessageBox.Show("Kunden er gemt!", "Gemt", MessageBoxButton.OK, MessageBoxImage.None);
            
        }
    }
}

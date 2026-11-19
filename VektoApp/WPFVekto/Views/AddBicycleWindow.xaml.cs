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

        public AddBicycleViewModel AddBicycleViewModel;

        public AddBicycleWindow()
        {
            InitializeComponent();
            AddBicycleViewModel = new AddBicycleViewModel();
            DataContext = AddBicycleViewModel;
        }

        private void saveBtn_Click(object sender, RoutedEventArgs e)
        {
            AddBicycleViewModel.Save();
            Close();
            MessageBox.Show("Kunden er gemt!", "Gemt", MessageBoxButton.OK, MessageBoxImage.None);
            
        }
    }
}

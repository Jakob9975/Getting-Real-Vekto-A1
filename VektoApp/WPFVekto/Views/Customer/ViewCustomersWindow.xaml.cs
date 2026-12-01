using System.Windows;
using WPFVekto.ViewModels;

namespace WPFVekto.Views
{
    /// <summary>
    /// Interaction logic for ViewCustomersWindow.xaml
    /// </summary>
    public partial class ViewCustomersWindow : Window
    {
        public ViewCustomersViewModel ViewCustomersViewModel;

        public ViewCustomersWindow()
        {
            InitializeComponent();
            ViewCustomersViewModel = new ViewCustomersViewModel();
            DataContext = ViewCustomersViewModel;
        }

        private void addCustomerButton_Click(object sender, RoutedEventArgs e)
        {
            AddCustomerWindow window = new();
            window.AddCustomerViewModel.SetRepository(ViewCustomersViewModel.CustomerRepo);

            if (window.ShowDialog() == false)
            {
                MessageBox.Show("Kunden er gemt!", "Gemt", MessageBoxButton.OK, MessageBoxImage.None);
            }
        }
    }
}

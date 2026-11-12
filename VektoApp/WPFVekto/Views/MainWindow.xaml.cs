using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WPFVekto.ViewModels;
using WPFVekto.Models;
using WPFVekto.Views;

namespace WPFVekto
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        CustomerRepository customerRepo;
        BicycleRepository bicycleRepo;

        public MainWindow(CustomerRepository customerRepository, BicycleRepository bicycleRepository)
        {
            customerRepo = customerRepository;
            bicycleRepo = bicycleRepository;

            InitializeComponent();
           
        }

        private void addCustomerBtn_Click(object sender, RoutedEventArgs e)
        {
            AddCustomerWindow window = new(customerRepo);
            window.ShowDialog();
        }

        private void addBicycleBtn_Click(object sender, RoutedEventArgs e)
        {
            AddBicycleWindow window = new(customerRepo, bicycleRepo);
            window.ShowDialog();
        }
    }
}
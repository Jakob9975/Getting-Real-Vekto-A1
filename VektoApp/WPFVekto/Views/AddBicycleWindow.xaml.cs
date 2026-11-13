using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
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
        }
    }
}

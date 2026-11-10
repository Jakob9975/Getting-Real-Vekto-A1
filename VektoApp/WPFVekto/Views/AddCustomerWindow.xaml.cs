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

namespace WPFVekto.Views
{
    /// <summary>
    /// Interaction logic for AddCustomerWindow.xaml
    /// </summary>
    public partial class AddCustomerWindow : Window
    {
        private AddCustomerViewModel viewModel;

        public AddCustomerWindow(CustomerRepository customerRepository)
        {
            InitializeComponent();
            viewModel = new AddCustomerViewModel(customerRepository);
            DataContext = viewModel;
        }

        private void saveBtn_Click(object sender, RoutedEventArgs e)
        {
            viewModel.EnterCustomerDetails(viewModel.TextBoxName, viewModel.TextBoxPhone);
        }
    }
}
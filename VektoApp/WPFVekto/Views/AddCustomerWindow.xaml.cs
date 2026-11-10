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
        AddCustomerViewModel mvm;
        private AddCustomerViewModel viewModel;

        public AddCustomerWindow(CustomerRepository customerRepository)
        {
            InitializeComponent();
            mvm = new AddCustomerViewModel(customerRepository);
            DataContext = mvm;
            saveBtn.IsEnabled = false;
        }

        private void RefreshButtonState()
        {
            saveBtn.IsEnabled = viewModel.AllowSaving(nameTxtBox.Text, phoneTxtBox.Text);
        }

        private void saveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (viewModel.EnterCustomerDetails(nameTxtBox.Text, phoneTxtBox.Text))
            {
                statusField.Content = "Gemt!";
                saveBtn.IsEnabled = false;
            }
            else
            {
                statusField.Content = "Kunden kunne ikke gemmes.";
                saveBtn.IsEnabled = true;
            }
        }

        private void phoneTxtBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!viewModel.IsPhoneNumberAvailable(phoneTxtBox.Text))
            {
                statusFieldPhone.Content = "Telefonnummer er allrede i brug.";
                RefreshButtonState();
            }
            else if (!viewModel.IsValidPhoneNumber(phoneTxtBox.Text) && phoneTxtBox.Text.Replace(" ", "").Count() >= 8)
            {
                statusFieldPhone.Content = "Ugyldigt telefonnummer skriv som '12 34 56 78' eller '12345678'";
                RefreshButtonState();
            }
            else
            {
                statusFieldPhone.Content = "";
                RefreshButtonState();
            }



        }

        private void nameTxtBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            RefreshButtonState();
        }
    }
}

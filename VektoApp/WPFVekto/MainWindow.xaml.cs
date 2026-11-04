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
using VektoAppConsole.Application;
using VektoAppConsole.Domain;

namespace WPFVekto
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private CustomerController controller;
        public MainWindow()
        {
            controller = new CustomerController();
            InitializeComponent();

            saveBtn.IsEnabled = false;
        }

        private void RefreshButtonState()
        {
            if (nameTxtBox.Text != "" && phoneTxtBox.Text != "" && controller.IsValidPhoneNumber(phoneTxtBox.Text))
            {
                saveBtn.IsEnabled = true;
            } else
            {
                saveBtn.IsEnabled = false;
            }
        }

        

        private void saveBtn_Click(object sender, RoutedEventArgs e)
        {
            string name = nameTxtBox.Text;
            string phone = phoneTxtBox.Text;

            controller.EnterCustomerDetails(name, phone);

            statusField.Content = "Gemt!";
            saveBtn.IsEnabled = false;
        }

        private void phoneTxtBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            TextBox textBox = (TextBox)sender;

            if (controller.IsUsedPhoneNumber(textBox.Text))
            {
                statusFieldPhone.Content = "Telefonnummer er allrede i brug.";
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
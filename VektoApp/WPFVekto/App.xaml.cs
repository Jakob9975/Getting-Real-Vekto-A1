using System.Configuration;
using System.Data;
using System.Windows;
using WPFVekto.Models;
using WPFVekto.ViewModels;
using WPFVekto.Views;

namespace WPFVekto
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {

        // Startup target method
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            // Global repo setup
            CustomerRepository customerRepo = new();
            BicycleRepository bicycleRepo = new();

            // Window creation
            MainWindow wnd = new MainWindow(customerRepo, bicycleRepo);

            // Do stuff here, e.g. to the window
            wnd.Title = "Something else";
            // Show the window
            wnd.Show();
        }
    }

}

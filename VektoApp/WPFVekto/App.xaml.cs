using System.Configuration;
using System.Data;
using System.Windows;
using WPFVekto.Models;
using WPFVekto.ViewModels;
using WPFVekto.Views;

namespace WPFVekto
{
    public partial class App : Application
    {

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            MainWindow wnd = new MainWindow();

            wnd.Title = "Vekto";
            wnd.Show();
        }
    }

}

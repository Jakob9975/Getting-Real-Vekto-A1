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
using WPFVekto.ViewModels;

namespace WPFVekto
{
    /// <summary>
    /// Interaction logic for AddBicycleWindow.xaml
    /// </summary>
    public partial class AddBicycleWindow : Window
    {

        AddBicycleViewModel mvm = new AddBicycleViewModel(new Models.CustomerRepository(), new Models.BicycleRepository());

        public AddBicycleWindow()
        {
            InitializeComponent();

            DataContext = mvm;
        }


    }
}

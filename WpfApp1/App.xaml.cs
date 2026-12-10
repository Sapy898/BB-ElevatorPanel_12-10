using System.Configuration;
using System.Data;
using System.Windows;
using WpfApp1.ViewModels;

namespace WpfApp1.ViewModels
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            ElevatorViewModel viewModel = new ElevatorViewModel();
            MainWindow window = new MainWindow();
            window.DataContext = viewModel;
            window.Show();
        }
    }

}

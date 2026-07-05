using Microsoft.Extensions.DependencyInjection;

namespace StackLayoutEjemplo33010702
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new StackLayout();
        }
    }
}
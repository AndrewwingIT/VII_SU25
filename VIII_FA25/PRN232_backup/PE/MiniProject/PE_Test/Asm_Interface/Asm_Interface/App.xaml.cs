using System.Configuration;
using System.Data;
using System.Windows;

namespace Asm_Interface
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : System.Windows.Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            // Initialize EPPlus license
            Service.ServiceInitializer.Initialize();
        }
    }

}

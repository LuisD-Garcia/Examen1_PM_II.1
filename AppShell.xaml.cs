using Examen1_PM_II.Views; 

namespace Examen1_PM_II
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            
            Routing.RegisterRoute(nameof(EmpleadoPage), typeof(EmpleadoPage));
        }
    }
}
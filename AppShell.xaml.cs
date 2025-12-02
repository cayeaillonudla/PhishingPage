using CyberSafeEdu.Views;

namespace CyberSafeEdu;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Ruta para la página de resultados del quiz
        Routing.RegisterRoute(nameof(ResultPage), typeof(ResultPage));
    }
}

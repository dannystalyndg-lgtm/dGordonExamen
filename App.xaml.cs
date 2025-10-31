using Microsoft.Maui;
using Microsoft.Maui.Controls;
using dGordonExamen.Views;

namespace dGordonExamen;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    // Patrón recomendado en .NET MAUI moderno
    protected override Window CreateWindow(IActivationState? activationState)
    {
        var root = new NavigationPage(new Login());
        return new Window(root);
    }
}

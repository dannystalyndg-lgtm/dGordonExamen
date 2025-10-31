using System;
using Microsoft.Maui.Controls;

namespace dGordonExamen.Views
{
    public partial class Login : ContentPage
    {
        // Matriz simple (usuario, contraseña)
        private readonly string[,] _cred = new string[,]
        {
            { "estudiante2025", "moviles" },
            { "uisrael",        "2025"    },
            { "sistemas",       "2025_1"  }
        };

        public Login()
        {
            InitializeComponent();

            // UX mínimo: Enter en usuario -> password; Enter en password -> iniciar
            txtUsuario.Completed += (_, __) => txtPassword.Focus();
            txtPassword.Completed += (_, __) => BtnIniciar_Clicked(this, EventArgs.Empty);
        }

        private bool EsValido(string user, string pass)
        {
            for (int i = 0; i < _cred.GetLength(0); i++)
            {
                if (string.Equals(user, _cred[i, 0], StringComparison.OrdinalIgnoreCase) &&
                    pass == _cred[i, 1])
                    return true;
            }
            return false;
        }

        private async void BtnIniciar_Clicked(object sender, EventArgs e)
        {
            var user = txtUsuario?.Text?.Trim() ?? string.Empty;
            var pass = txtPassword?.Text ?? string.Empty;

            if (EsValido(user, pass))
            {
                // Navega a REGISTRO pasando el usuario
                await Navigation.PushAsync(new Registro(user));

                // Si quieres mantener el alert, colócalo ANTES o DESPUÉS de navegar:
                // await DisplayAlert("Bienvenido", $"Hola, {user}", "OK");
                // await Navigation.PushAsync(new Registro(user));
            }
            else
            {
                await DisplayAlert("Dato incorrecto", "Usuario/Contraseña inválidos.", "Cerrar");
            }
        }

        private async void BtnAcercaDe_Clicked(object sender, EventArgs e)
        {
            var user = string.IsNullOrWhiteSpace(txtUsuario?.Text) ? "(sin sesión)" : txtUsuario.Text.Trim();
            await DisplayAlert("Acerca de", $"Estudiante: Danny Gordon\nUsuario conectado: {user}", "Cerrar");
        }
    }
}

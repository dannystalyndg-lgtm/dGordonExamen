using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace dGordonExamen.Views
{
    public partial class Resumen : ContentPage
    {
        // Constructor por defecto (por si llegas sin datos)
        public Resumen()
        {
            InitializeComponent();
            lblUsuario.Text = "Usuario conectado: -";
        }

        // Constructor típico: recibe todos los datos desde Registro
        public Resumen(
            string usuario,
            string nombre,
            string apellido,
            string va,
            DateTime fecha,
            string ciudad,
            double montoInicial,
            double cuotaMensual,
            double pagoTotal)
        {
            InitializeComponent();

            lblUsuario.Text = $"Usuario conectado: {usuario}";
            vNombre.Text = nombre;
            vApellido.Text = apellido;
            vVa.Text = va;
            vFecha.Text = fecha.ToString("dd/MM/yyyy");
            vCiudad.Text = ciudad;

            // Formateo numérico
            vMontoInicial.Text = montoInicial.ToString("0.00", CultureInfo.InvariantCulture);
            vCuotaMensual.Text = cuotaMensual.ToString("0.00", CultureInfo.InvariantCulture);
            vPagoTotal.Text = pagoTotal.ToString("0.00", CultureInfo.InvariantCulture);
        }

        private async void BtnCerrarSesion_Clicked(object sender, EventArgs e)
        {
            // Vuelve al Login (raíz del stack)
            await Navigation.PopToRootAsync();
        }
    }
}

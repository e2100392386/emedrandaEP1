namespace emedrandaEP1.Views;

using System;
using Microsoft.Maui.Controls;

public partial class Login : ContentPage
{
    private readonly string[,] usuarios = new string[3, 2]
       {
            { "estudiante2025", "moviles" },
            { "uisrael", "2025" },
            { "sistemas", "2025_1" }
       };
    public Login()
	{
		InitializeComponent();
    }

    private async void LoginButton_Clicked(object sender, EventArgs e)
    {
        string usuarioIngresado = UserEntry.Text?.Trim();
        string contrasenaIngresada = PassEntry.Text?.Trim();

        bool autenticado = false;

        for (int i = 0; i < usuarios.GetLength(0); i++)
        {
            string user = usuarios[i, 0];
            string pass = usuarios[i, 1];

            if (usuarioIngresado == user && contrasenaIngresada == pass)
            {
                autenticado = true;
                break;
            }
        }


        if (autenticado)
        {
            await DisplayAlert("Acceso correcto", $"Usuario conectado: {usuarioIngresado}", "Continuar");
            await Navigation.PushAsync(new Registro(usuarioIngresado));

        }
        else
        {
            await DisplayAlert("Error", "Dato incorrecto", "Aceptar");
        }
    }

    private void AcercaDeButton_Clicked(object sender, EventArgs e)
    {
        _ = DisplayAlert(
        "Acerca de",
        "Aplicación desarrollada por Elvis Medranda\nMateria: Aplicaciones Móviles\nInstitución: Universidad Israel\nAño: 2025",
        "Cerrar");
    }
}
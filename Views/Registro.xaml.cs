namespace emedrandaEP1.Views;

using Microsoft.Maui.Controls;
using System.Globalization;
public partial class Registro : ContentPage
{

    private const decimal COSTO_BASE = 300m;
    private const decimal PORC_INICIAL = 0.15m; // 15%
    private const decimal PORC_RECARGO = 0.05m; // 5% por cuota


    public Registro(string usuario)
    {
        InitializeComponent();
        UsuarioConectadoLabel.Text = $"Usuario conectado: {usuario}";

        SetMontoInicial();

    }
    public Registro()
    {
        InitializeComponent();
        SetMontoInicial();
    }

    private void SetMontoInicial()
    {
        var inicial = COSTO_BASE * PORC_INICIAL;
        MontoEntry.Text = inicial.ToString("F2", CultureInfo.InvariantCulture);
    }

    private void CalcularButton_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NombreEntry.Text))
        {
            _ = DisplayAlert("Atención", "Por favor, ingrese el nombre.", "Aceptar");
            return;
        }

        if (string.IsNullOrWhiteSpace(ApellidoEntry.Text))
        {
            _ = DisplayAlert("Atención", "Por favor, ingrese el apellido.", "Aceptar");
            return;
        }

        if (VaPicker.SelectedIndex == -1)
        {
            _ = DisplayAlert("Atención", "Por favor, seleccione un valor de VA.", "Aceptar");
            return;
        }

        if (CiudadPicker.SelectedIndex == -1)
        {
            _ = DisplayAlert("Atención", "Por favor, seleccione una ciudad.", "Aceptar");
            return;
        }
        var saldo = COSTO_BASE * (1 - PORC_INICIAL); // 255

        var cuotaBase = saldo / 3m;                  // 85

        var recargoPorCuota = COSTO_BASE * PORC_RECARGO; // 15

        var cuotaMensual = cuotaBase + recargoPorCuota;  // 100

        CuotaEntry.Text = cuotaMensual.ToString("F2", CultureInfo.InvariantCulture);
        ResumenButton.IsEnabled = true;
    }

    private void ResumenButton_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NombreEntry.Text) ||
        string.IsNullOrWhiteSpace(ApellidoEntry.Text) ||
        VaPicker.SelectedIndex == -1 ||
        CiudadPicker.SelectedIndex == -1 ||
        string.IsNullOrWhiteSpace(MontoEntry.Text) ||
        string.IsNullOrWhiteSpace(CuotaEntry.Text))
        {
            _ = DisplayAlert("Atención", "Completa todos los campos y calcula la cuota.", "Aceptar");
            return;
        }
        var usuario = UsuarioConectadoLabel.Text.Replace("Usuario conectado: ", "").Trim();
        var nombre = NombreEntry.Text.Trim();
        var apellido = ApellidoEntry.Text.Trim();
        var va = VaPicker.SelectedItem?.ToString() ?? "";
        var fecha = FechaPicker.Date;
        var ciudad = CiudadPicker.SelectedItem?.ToString() ?? "";
        var monto = decimal.Parse(MontoEntry.Text, CultureInfo.InvariantCulture);
        var cuota = decimal.Parse(CuotaEntry.Text, CultureInfo.InvariantCulture);

        _ = Navigation.PushAsync(new Resumen(
            usuario, nombre, apellido, va, fecha, ciudad, monto, cuota
        ));
    }
}
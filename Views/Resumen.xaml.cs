namespace emedrandaEP1.Views;

using Microsoft.Maui.Controls;
using System.Globalization;
public partial class Resumen : ContentPage
{
    private const decimal COSTO_BASE = 300m;
    private const decimal PORC_INICIAL = 0.15m; // 15%
    public Resumen()
	{
		InitializeComponent();
	}

    public Resumen(
            string usuarioConectado,
            string nombre,
            string apellido,
            string vaSeleccionado,
            DateTime fecha,
            string ciudad,
            decimal montoInicial,   // lo que muestras en Registro (ej. 255 o 45)
            decimal cuotaMensual    // 90 o 100 según tu lógica
        )
    {
        InitializeComponent();

        // Cabecera
        UsuarioConectadoLabel.Text = $"Usuario conectado: {usuarioConectado}";

        // Valores
        NombreValue.Text = nombre;
        ApellidoValue.Text = apellido;
        VaValue.Text = vaSeleccionado;
        FechaValue.Text = fecha.ToString("yyyy-MM-dd");
        CiudadValue.Text = ciudad;
        MontoInicialValue.Text = montoInicial.ToString("F2", CultureInfo.InvariantCulture);
        CuotaMensualValue.Text = cuotaMensual.ToString("F2", CultureInfo.InvariantCulture);

        // 🔢 Pago total = pago inicial real (15% de 300) + 3 * cuotaMensual
        var pagoInicialReal = COSTO_BASE * PORC_INICIAL;  // 45
        var pagoTotal = pagoInicialReal + (cuotaMensual * 3m);

        PagoTotalValue.Text = pagoTotal.ToString("F2", CultureInfo.InvariantCulture);

        // Eventos (sin async, usando fire-and-forget)
        CerrarSesionButton.Clicked += CerrarSesionButton_Clicked;
        AbrirLoginButton.Clicked += AbrirLoginButton_Clicked;
    }

    private void CerrarSesionButton_Clicked(object sender, EventArgs e)
    {
        _ = Navigation.PopToRootAsync();
    }

    private void AbrirLoginButton_Clicked(object sender, EventArgs e)
    {
        _ = Navigation.PushAsync(new Login());
    }
}
using System.Globalization;
using System.Windows;

using ComprobadorLoteria.Servicios;

namespace EjerciciosWPF.Ventanas;

public partial class LoteriaNavidad : Window
{
    private readonly LoteriaRssService _loteriaService = new();

    public LoteriaNavidad()
    {
        InitializeComponent();
    }

    private async void BtnComprobar_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (!decimal.TryParse(TxtImporte.Text.Trim().Replace(',', '.'),
                    NumberStyles.Any, CultureInfo.InvariantCulture, out decimal dineroJugado))
            {
                TxtResultado.Text = "El importe jugado no tiene un formato numérico válido.";
                return;
            }

            BtnComprobar.IsEnabled = false;
            var (documento, origen) = await _loteriaService.CargarFeedXmlAsync(TxtUrlRss.Text);
            var premios = _loteriaService.ExtraerPremiosNavidad(documento, out string tituloSorteo);
            var resultado = _loteriaService.ComprobarBoleto(premios, TxtNumero.Text, dineroJugado, tituloSorteo, origen);

            TxtResultado.Text = resultado.Premiado
                ? $"¡Premiado! {resultado.Categoria} (x{resultado.Multiplicador:N0}) → {resultado.ImportePremio:N2} €.
" +
                  $"Fuente: {resultado.OrigenDatos}."
                : $"Sin premio en {resultado.TituloSorteo}.
Fuente: { resultado.OrigenDatos}.";
        }
        catch (Exception ex)
        {
            TxtResultado.Text = $"Error al comprobar: {ex.Message}";
        }
        finally
        {
            BtnComprobar.IsEnabled = true;
        }
    }
}
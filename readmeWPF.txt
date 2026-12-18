Ejercicio resuelto - Lotería de Navidad
Acceso a datos · Práctica guiada 1 · WinForms o WPF (.NET 10)
Comprobador de premios de la Lotería de Navidad (22 de diciembre)
Consumo y limpieza de datos abiertos «sin masticar» (formato RSS/XML tipo SELAE): prototipo inicial sobre fichero de prueba local y conexión posterior a una fuente remota con HttpClient.

1. Enunciado y planteamiento en dos fases
En el mundo real, los datos abiertos rara vez vienen preparados exactamente con las etiquetas que nos gustarían.
Por ejemplo, los canales rss oficiales de Loterías y Apuestas del Estado (SELAE) publican un documento xml con elementos <item> donde los números premiados aparecen redactados dentro del texto <description> junto con etiquetas html y sin los multiplicadores separados en atributos.

Plan de trabajo en dos etapas (WPF o Windows Forms en .NET 10):

Fase 1 (prototipo controlado): leer un fichero xml local de prueba (Datos/feed_selae_prueba.xml) que imita fielmente la estructura real del canal RSS de SELAE (varios sorteos mezclados, bloque CDATA con HTML incrustado y números en texto libre).
Fase 2 (conexión remota real): una vez validado el parsing, permitir indicar una url externa (por ejemplo, el canal RSS de SELAE o un raw XML alojado en GitHub) usando HttpClient, manteniendo el fichero local como respaldo automático.
Interfaz y cálculo: pedir el número del boleto (normalizado a 5 cifras con ceros a la izquierda) y el dinero jugado en euros, identificar la categoría del premio y calcular el importe ganado aplicando los multiplicadores oficiales.
Tabla de multiplicadores de referencia (sobre el importe jugado):

Categoría del premio	Multiplicador del importe jugado	Ejemplo con 20 € jugados
Primer premio («el gordo»)	x 20.000	400.000 €
Segundo premio	x 6.250	125.000 €
Tercer premio	x 2.500	50.000 €
Cuartos premios (2 números)	x 1.000	20.000 €
Quintos premios (8 números)	x 300	6.000 €
Pedrea	x 5	100 €
2. Retos reales de «limpieza» del XML tipo RSS
Al analizar un feed RSS real como el de SELAE te encontrarás con tres problemas habituales en Acceso a datos:

Filtrado de registros: el canal RSS incluye varios sorteos distintos (sábado, jueves, Navidad). Primero debes localizar el elemento <item> cuyo título o descripción mencione Navidad o 22 de diciembre.
HTML dentro de XML (CDATA): la etiqueta <description> contiene etiquetas <p>, <ul> y <li> que conviene limpiar antes de analizar cada línea.
Extracción mediante expresiones regulares (Regex): dentro de cada línea de premio, usamos \d{5} para extraer únicamente los números de 5 cifras (ignorando cantidades como 4.000.000 €, que llevan puntos de miles) y asociarlos a su categoría y multiplicador.
3. Fichero XML de prueba para el prototipo (Datos/feed_selae_prueba.xml)
Guarda este archivo dentro de la carpeta Datos del proyecto con la propiedad Copiar en el directorio de salida: Copiar si es posterior:

Datos/feed_selae_prueba.xml
<?xml version="1.0" encoding="utf-8"?>
<rss version="2.0" xmlns:atom="http://www.w3.org/2005/Atom">
  <channel>
    <title>Loterías y Apuestas del Estado — Resultados Lotería Nacional (Muestra docente)</title>
    <link>https://www.loteriasyapuestas.es/es/loteria-nacional</link>
    <description>Canal RSS simulado con estructura real de SELAE para pruebas en Acceso a datos.</description>
    <language>es-es</language>
    <lastBuildDate>Tue, 22 Dec 2026 13:45:00 +0100</lastBuildDate>

    <item>
      <title>Sorteo Extraordinario de Navidad — 22 de diciembre</title>
      <link>https://www.loteriasyapuestas.es/es/loteria-nacional/resultados/sorteo-navidad-22-12</link>
      <guid isPermaLink="false">selae-ln-navidad-20261222</guid>
      <pubDate>Tue, 22 Dec 2026 13:30:00 +0100</pubDate>
      <description><![CDATA[
        <p><strong>Resumen oficial de premios mayores del Sorteo Extraordinario de Navidad (22 de diciembre):</strong></p>
        <ul>
          <li><strong>Primer premio (El Gordo):</strong> 72480 (4.000.000 € a la serie).</li>
          <li><strong>Segundo premio:</strong> 40014 (1.250.000 € a la serie).</li>
          <li><strong>Tercer premio:</strong> 11840 (500.000 € a la serie).</li>
          <li><strong>Cuartos premios:</strong> 41147 y 19485 (200.000 € a la serie).</li>
          <li><strong>Quintos premios:</strong> 88979, 01568, 86007, 57421, 37876, 45353, 88509 y 60682 (60.000 € a la serie).</li>
          <li><strong>Pedrea de muestra:</strong> 00428, 12345 y 54321 (1.000 € a la serie).</li>
        </ul>
        <p>Comprueba tu décimo indicando el número de cinco cifras y el importe jugado.</p>
      ]]></description>
    </item>

    <item>
      <title>Sorteo de Lotería Nacional del sábado — 19 de diciembre</title>
      <link>https://www.loteriasyapuestas.es/es/loteria-nacional/resultados/sorteo-sabado-19-12</link>
      <guid isPermaLink="false">selae-ln-sabado-20261219</guid>
      <pubDate>Sat, 19 Dec 2026 14:05:00 +0100</pubDate>
      <description><![CDATA[
        <p>Primer premio del sorteo ordinario del sábado: 63910. Segundo premio: 28405.</p>
      ]]></description>
    </item>
  </channel>
</rss>
4. Solución completa en C# (.NET 10)
Servicio de acceso y limpieza de datos (Servicios/LoteriaRssService.cs)

Servicios/LoteriaRssService.cs
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace ComprobadorLoteria.Servicios;

public record PremioDetectado(string Numero, string Categoria, decimal Multiplicador);

public record ResultadoComprobacion(
    bool Premiado,
    string Categoria,
    decimal Multiplicador,
    decimal ImportePremio,
    string TituloSorteo,
    string OrigenDatos);

public class LoteriaRssService
{
    private static readonly HttpClient _httpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(8)
    };

    public async Task<(XDocument Documento, string Origen)> CargarFeedXmlAsync(string? urlRss)
    {
        // Fase 2: si se indica una URL remota válida, intentamos descargarla primero
        if (!string.IsNullOrWhiteSpace(urlRss) && Uri.TryCreate(urlRss.Trim(), UriKind.Absolute, out Uri? uri))
        {
            try
            {
                string xmlRemoto = await _httpClient.GetStringAsync(uri);
                return (XDocument.Parse(xmlRemoto), $"Feed remoto ({uri.Host})");
            }
            catch
            {
                // Si no hay conexión o el servidor no responde, continuamos con el XML local
            }
        }

        // Fase 1: carga del prototipo local que simula la estructura RSS de SELAE
        string rutaLocal = Path.Combine(AppContext.BaseDirectory, "Datos", "feed_selae_prueba.xml");
        if (!File.Exists(rutaLocal))
        {
            throw new FileNotFoundException("No se encontró el fichero XML de prueba.", rutaLocal);
        }

        string xmlLocal = await File.ReadAllTextAsync(rutaLocal);
        return (XDocument.Parse(xmlLocal), "Fichero XML local (feed_selae_prueba.xml)");
    }

    public IReadOnlyList<PremioDetectado> ExtraerPremiosNavidad(XDocument rssDoc, out string tituloSorteo)
    {
        // 1. Localizamos el <item> del sorteo de Navidad dentro del canal RSS
        XElement? itemNavidad = rssDoc.Descendants("item")
            .FirstOrDefault(item =>
            {
                string titulo = (string?)item.Element("title") ?? string.Empty;
                return titulo.Contains("Navidad", StringComparison.OrdinalIgnoreCase)
                    || titulo.Contains("22 de diciembre", StringComparison.OrdinalIgnoreCase);
            });

        if (itemNavidad is null)
        {
            throw new InvalidOperationException("El feed XML consultado no contiene aún resultados del sorteo de Navidad.");
        }

        tituloSorteo = ((string?)itemNavidad.Element("title") ?? "Sorteo de Navidad").Trim();
        string descripcionHtml = (string?)itemNavidad.Element("description") ?? string.Empty;

        // 2. Separamos por bloques de lista (<li>) o saltos de línea y limpiamos etiquetas HTML
        string textoConSaltos = Regex.Replace(descripcionHtml, @"</li>|</p>|<br\s*/?>", "
", RegexOptions.IgnoreCase);
        string textoPlano = WebUtility.HtmlDecode(Regex.Replace(textoConSaltos, "<.*?>", " "));

        var premios = new List<PremioDetectado>();

        foreach (string lineaRaw in textoPlano.Split('
', StringSplitOptions.RemoveEmptyEntries))
        {
            string linea = lineaRaw.Trim();
            var infoCategoria = IdentificarCategoriaYMultiplicador(linea);
            if (infoCategoria is null)
            {
                continue;
            }

            // 3. Extraemos únicamente números de exactamente 5 dígitos (evita importes con puntos de miles)
            foreach (Match m in Regex.Matches(linea, @" \d{5} "))
            {
                premios.Add(new PremioDetectado(m.Value, infoCategoria.Value.Categoria, infoCategoria.Value.Multiplicador));
            }
        }

        return premios;
    }

    public ResultadoComprobacion ComprobarBoleto(
        IReadOnlyList<PremioDetectado> premios,
        string numeroEntrada,
        decimal dineroJugado,
        string tituloSorteo,
        string origenDatos)
    {
        if (dineroJugado <= 0)
        {
            throw new ArgumentException("El dinero jugado debe ser mayor que cero.", nameof(dineroJugado));
        }

        if (!int.TryParse(numeroEntrada.Trim(), out int numeroEntero) || numeroEntero < 0 || numeroEntero > 99999)
        {
            throw new ArgumentException("Introduce un número válido entre 00000 y 99999.", nameof(numeroEntrada));
        }

        string numeroNormalizado = numeroEntero.ToString("D5");

        // Si un número apareciera en varias categorías, nos quedamos con la de mayor multiplicador
        PremioDetectado? acierto = premios
            .Where(p => p.Numero == numeroNormalizado)
            .OrderByDescending(p => p.Multiplicador)
            .FirstOrDefault();

        if (acierto is null)
        {
            return new ResultadoComprobacion(false, "Sin premio", 0m, 0m, tituloSorteo, origenDatos);
        }

        decimal importeGanado = dineroJugado * acierto.Multiplicador;
        return new ResultadoComprobacion(true, acierto.Categoria, acierto.Multiplicador, importeGanado, tituloSorteo, origenDatos);
    }

    private static (string Categoria, decimal Multiplicador)? IdentificarCategoriaYMultiplicador(string linea)
    {
        if (linea.Contains("Primer premio", StringComparison.OrdinalIgnoreCase) || linea.Contains("Gordo", StringComparison.OrdinalIgnoreCase))
            return ("Primer premio (El Gordo)", 20000m);

        if (linea.Contains("Segundo premio", StringComparison.OrdinalIgnoreCase))
            return ("Segundo premio", 6250m);

        if (linea.Contains("Tercer premio", StringComparison.OrdinalIgnoreCase))
            return ("Tercer premio", 2500m);

        if (linea.Contains("Cuarto", StringComparison.OrdinalIgnoreCase))
            return ("Cuarto premio", 1000m);

        if (linea.Contains("Quinto", StringComparison.OrdinalIgnoreCase))
            return ("Quinto premio", 300m);

        if (linea.Contains("Pedrea", StringComparison.OrdinalIgnoreCase))
            return ("Pedrea", 5m);

        return null;
    }
}
Interfaz gráfica en WPF (MainWindow.xaml y MainWindow.xaml.cs)

MainWindow.xaml
<Window x:Class="ComprobadorLoteria.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Lotería de Navidad — Comprobador RSS/XML" Height="370" Width="500"
        WindowStartupLocation="CenterScreen">
    <StackPanel Margin="20">
        <TextBlock Text="URL del feed RSS/XML (vacía = usa el prototipo local feed_selae_prueba.xml):" FontSize="12" Margin="0,0,0,4" />
        <TextBox x:Name="TxtUrlRss" Height="28" Padding="4" Margin="0,0,0,12" />

        <TextBlock Text="Número del boleto (00000 - 99999):" FontWeight="SemiBold" Margin="0,0,0,4" />
        <TextBox x:Name="TxtNumero" Height="30" Padding="4" Margin="0,0,0,12" Text="72480" />

        <TextBlock Text="Dinero jugado (€):" FontWeight="SemiBold" Margin="0,0,0,4" />
        <TextBox x:Name="TxtImporte" Height="30" Padding="4" Margin="0,0,0,16" Text="20" />

        <Button x:Name="BtnComprobar" Content="Comprobar premio" Height="36" Click="BtnComprobar_Click" Margin="0,0,0,16" />

        <Border Background="#F8FAFC" BorderBrush="#CBD5E1" BorderThickness="1" CornerRadius="6" Padding="12">
            <TextBlock x:Name="TxtResultado" Text="Introduce un número y un importe para comprobar." TextWrapping="Wrap" FontSize="14" />
        </Border>
    </StackPanel>
</Window>
MainWindow.xaml.cs
using System.Globalization;
using System.Windows;
using ComprobadorLoteria.Servicios;

namespace ComprobadorLoteria;

public partial class MainWindow : Window
{
    private readonly LoteriaRssService _loteriaService = new();

    public MainWindow()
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
Fuente: {resultado.OrigenDatos}.";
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
Adaptación a Windows Forms: la clase LoteriaRssService y el XML Datos/feed_selae_prueba.xml se reutilizan sin modificar ni una línea. En el formulario solo necesitas los tres TextBox, un Button y un Label para mostrar TxtResultado.Text dentro de private async void btnComprobar_Click(object sender, EventArgs e).
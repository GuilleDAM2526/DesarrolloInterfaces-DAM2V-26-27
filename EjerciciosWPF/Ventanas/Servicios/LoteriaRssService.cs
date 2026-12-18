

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
        string textoConSaltos = Regex.Replace(descripcionHtml, @"</li>|</p>|<br\s*/?>", " ", RegexOptions.IgnoreCase);
        string textoPlano = WebUtility.HtmlDecode(Regex.Replace(textoConSaltos, "<.*?>", " "));

        var premios = new List<PremioDetectado>();

        foreach (string lineaRaw in textoPlano.Split(' ', StringSplitOptions.RemoveEmptyEntries))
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
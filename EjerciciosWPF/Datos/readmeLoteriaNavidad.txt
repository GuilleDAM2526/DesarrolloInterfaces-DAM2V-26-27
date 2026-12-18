Ejercicio resuelto - Lotería de Navidad
Acceso a datos · Práctica guiada 1 · WinForms o WPF (.NET 10)
Comprobador de premios de la Lotería de Navidad (22 de diciembre)
Consumo y limpieza de datos abiertos «sin masticar» (formato RSS/XML tipo SELAE): prototipo inicial sobre fichero de prueba local y conexión posterior a una fuente remota con HttpClient.


////////////////////////////////////////////////////////////////////////////////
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


///////////////////////////////////////////////////////////////////////////////
2. Retos reales de «limpieza» del XML tipo RSS
Al analizar un feed RSS real como el de SELAE te encontrarás con tres problemas habituales en Acceso a datos:

Filtrado de registros: el canal RSS incluye varios sorteos distintos (sábado, jueves, Navidad). Primero debes localizar el elemento <item> cuyo título o descripción mencione Navidad o 22 de diciembre.
HTML dentro de XML (CDATA): la etiqueta <description> contiene etiquetas <p>, <ul> y <li> que conviene limpiar antes de analizar cada línea.
Extracción mediante expresiones regulares (Regex): dentro de cada línea de premio, usamos \d{5} para extraer únicamente los números de 5 cifras (ignorando cantidades como 4.000.000 €, que llevan puntos de miles) y asociarlos a su categoría y multiplicador.



///////////////////////////////////////////////////////////////////////////////
3. Fichero XML de prueba para el prototipo (Datos/feed_selae_prueba.xml)
Guarda este archivo dentro de la carpeta Datos del proyecto con la propiedad Copiar en el directorio de salida: Copiar si es posterior:


//////////////////////////////////////////////////////////////////////////////////////



Adaptación a Windows Forms: la clase LoteriaRssService y el XML Datos/feed_selae_prueba.xml se reutilizan sin modificar ni una línea.
En el formulario solo necesitas los tres TextBox, un Button y un Label para mostrar TxtResultado.Text dentro de private async void btnComprobar_Click(object sender, EventArgs e).
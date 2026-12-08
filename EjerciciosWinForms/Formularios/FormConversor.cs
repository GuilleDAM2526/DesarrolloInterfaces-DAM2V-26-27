using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EjerciciosWinForms.Formularios
{
    /// <summary>
    /// Formulario que implementa un conversor de monedas con soporte para tooltips interactivos.
    /// Demuestra conceptos de: Timers, Diccionarios, Event Handlers, OwnerDraw en ComboBox
    /// y detección de eventos del ratón.
    /// </summary>
    public partial class FormConversorMonedas : Form
    {
        // ============ DATOS ESTÁTICOS ============

        /// <summary>
        /// Array con las monedas disponibles. El símbolo + código ISO facilita la identificación.
        /// Concepto: Las constantes readonly mejoran la mantenibilidad: cambiar monedas es fácil.
        /// </summary>
        private readonly String[] monedas = { "$ USD", "€ EUR", "£ GBP", "¥ JPY", "₽ RUB", "₹ INR", "¥ CNY", "₩ KRW", "$ AUD", "$ CAD", "$ MXN" };

        /// <summary>
        /// Diccionario que almacena las tasas de cambio respecto a USD (tasa base = 1.0).
        /// Concepto: Usar Dictionary es más eficiente que Array + búsqueda lineal.
        /// Acceso O(1) vs O(n). Clave: moneda, Valor: tasa.
        /// </summary>
        private readonly Dictionary<string, double> tasasDeCambio = new Dictionary<string, double>
        {
            { "$ USD", 1.0 },
            { "€ EUR", 0.85 },
            { "£ GBP", 0.75 },
            { "¥ JPY", 110.0 },
            { "₽ RUB", 74.0 },
            { "₹ INR", 73.5 },
            { "¥ CNY", 6.5 },
            { "₩ KRW", 1150.0 },
            { "$ AUD", 1.35 },
            { "$ CAD", 1.25 },
            { "$ MXN", 20.0 }
        };

        /// <summary>
        /// Diccionario que mapea códigos de moneda a descripciones legibles.
        /// Se muestra en El tooltip cuando el usuario detiene el ratón sobre una moneda.
        /// Concepto: Separar datos (códigos) de presentación (descripciones) mejora mantenibilidad.
        /// </summary>
        private readonly Dictionary<string, string> descripcionesMonedas = new()
        {
            { "$ USD", "Dólares de Estados Unidos" },
            { "€ EUR", "Euros de la Unión Europea" },
            { "£ GBP", "Libras esterlinas del Reino Unido" },
            { "¥ JPY", "Yenes de Japón" },
            { "₽ RUB", "Rublos de Rusia" },
            { "₹ INR", "Rupias de India" },
            { "¥ CNY", "Yuanes de China" },
            { "₩ KRW", "Wones de Corea del Sur" },
            { "$ AUD", "Dólares de Australia" },
            { "$ CAD", "Dólares de Canadá" },
            { "$ MXN", "Pesos de México" }
        };

        // ============ COMPONENTES DE UI ============

        private ToolTip toolTipMonedas = null!;

        /// <summary>
        /// Timer que espera después de detectar hover antes de mostrar el tooltip.
        /// Concepto: Usar Timers para crear delays evita bloquear el hilo principal.
        /// </summary>
        private System.Windows.Forms.Timer timerToolTipMonedas = null!;

        /// <summary>
        /// Timer que verifica periódicamente si el ratón está parado en la misma posición.
        /// Concepto: Event-driven UI requiere a menudo polling para detectar "inactividad".
        /// </summary>
        private System.Windows.Forms.Timer timerMouseHover = null!;

        // ============ VARIABLES DE ESTADO ============

        /// <summary>
        /// Referencia al ComboBox que actualmente tiene el cursor del ratón.
        /// Se usa para saber dónde mostrar el tooltip.
        /// Concepto: Nullable (?) permite distinguir entre "sin ComboBox" (null) y "con ComboBox".
        /// </summary>
        private ComboBox? comboBoxMonedaPendiente;

        /// <summary>
        /// Índice del elemento que está siendo "hovers" (ratón sobre él).
        /// Se usa para detectar si el ratón se movió a otro elemento.
        /// </summary>
        private int indiceHoverActual = -1;

        /// <summary>
        /// Texto que se mostrará en el tooltip cuando sea el momento.
        /// Se prepara aquí y se muestra cuando el timer finaliza.
        /// </summary>
        private string textoToolTipPendiente = string.Empty;

        // Campos obsoletos que pueden eliminarse
        private int indiceMonedaPendiente = -1;  // No se usa actualmente
        private Point ultimaPosicionRaton = Point.Empty;  // No se usa actualmente

        /// <summary>
        /// Constructor del formulario. Inicializa todos los componentes en orden lógico:
        /// 1. Componentes visuales (InitializeComponent)
        /// 2. Componentes interactivos (Tooltips, Timers)
        /// 3. Event handlers (conexión de eventos)
        /// 4. Configuración específica
        /// 5. Carga de datos
        /// 
        /// Concepto: Inicialización en fases evita dependencias circulares y mejora claridad.
        /// </summary>
        public FormConversorMonedas()
        {
            InitializeComponent();

            InicializarToolTip();
            InicializarTimers();
            InicializarEventHandlers();
            ConfigurarComboBoxes();
            CargarMondes();
        }

        /// <summary>
        /// Crea y configura el ToolTip que muestra información sobre cada moneda.
        /// Los parámetros de timing controlan cuándo aparece y desaparece.
        /// Concepto: ToolTip es un componente ligero que reutilizamos para múltiples controles.
        /// </summary>
        private void InicializarToolTip()
        {
            toolTipMonedas = new ToolTip(components)
            {
                AutoPopDelay = 5000,    // Desaparece después de 5 segundos
                InitialDelay = 1000,    // Espera 1 segundo antes de mostrar (usuario puede moverse)
                ReshowDelay = 100       // Si mueve a otro control, espera solo 100ms para mostrar
            };
        }

        /// <summary>
        /// Crea dos Timers con propósitos específicos:
        /// 1. timerMouseHover: Detecta si el ratón está parado cada 100ms
        /// 2. timerToolTipMonedas: Espera 500ms da mejor UX que mostrar instantáneamente
        /// 
        /// Concepto: Timers asincronos permiten event-driven UI sin bloquear el hilo principal.
        /// El Interval define la frecuencia de los ticks en milisegundos.
        /// </summary>
        private void InicializarTimers()
        {
            timerToolTipMonedas = new System.Windows.Forms.Timer(components)
            {
                Interval = 500
            };
            timerToolTipMonedas.Tick += timerToolTipMonedas_Tick;

            timerMouseHover = new System.Windows.Forms.Timer(components)
            {
                Interval = 100
            };
            timerMouseHover.Tick += timerMouseHover_Tick;
        }

        /// <summary>
        /// Registra todos los event handlers en un solo lugar.
        /// Concepto: Centralizar subscripciones a eventos facilita debugging y evitar memory leaks.
        /// Pattern: handler += EventName permite attachar el mismo handler a múltiples eventos.
        /// </summary>
        private void InicializarEventHandlers()
        {
            // Cambios de selección disparan recálculo
            cbxMonedaElegida.SelectedIndexChanged += cbxMonedaElegida_SelectedIndexChanged;
            cbxMonedaACambiar.SelectedIndexChanged += cbxMonedaACambiar_SelectedIndexChanged;

            // Cambios en cantidad disparan recálculo
            tbxCantidad.TextChanged += tbxCantidad_TextChanged;

            // Renderizado personalizado (OwnerDraw)
            cbxMonedaElegida.DrawItem += cbxMoneda_DrawItem;
            cbxMonedaACambiar.DrawItem += cbxMoneda_DrawItem;

            // Cierre del dropdown: limpiar tooltips
            cbxMonedaElegida.DropDownClosed += cbxMoneda_DropDownClosed;
            cbxMonedaACambiar.DropDownClosed += cbxMoneda_DropDownClosed;

            // Movimiento del ratón: detectar hover
            cbxMonedaElegida.MouseMove += cbxMoneda_MouseMove;
            cbxMonedaACambiar.MouseMove += cbxMoneda_MouseMove;
        }

        /// <summary>
        /// Configura propiedades visuales de los ComboBox.
        /// DrawMode.OwnerDrawFixed: Nosotros dibujamos los items (personalización).
        /// Concepto: OwnerDraw permite total control sobre la apariencia de cada item.
        /// </summary>
        private void ConfigurarComboBoxes()
        {
            // Activar renderizado personalizado
            cbxMonedaElegida.DrawMode = DrawMode.OwnerDrawFixed;
            cbxMonedaACambiar.DrawMode = DrawMode.OwnerDrawFixed;

            // Ancho del dropdown para que no sea demasiado estrecho
            cbxMonedaElegida.DropDownWidth = 140;
            cbxMonedaACambiar.DropDownWidth = 140;
        }

        /// <summary>
        /// Carga las monedas en ambos ComboBox y establece valores por defecto.
        /// Selecciona monedas diferentes (USD y EUR) para demostrar conversión.
        /// Concepto: Inicializar datos después de suscribir a eventos evita triggers accidentales.
        /// </summary>
        private void CargarMondes()
        {
            foreach (String moneda in monedas)
            {
                cbxMonedaElegida.Items.Add(moneda);
                cbxMonedaACambiar.Items.Add(moneda);
            }

            if (cbxMonedaElegida.Items.Count > 0)
                cbxMonedaElegida.SelectedIndex = 0;  // USD por defecto

            if (cbxMonedaACambiar.Items.Count > 1)
                cbxMonedaACambiar.SelectedIndex = 1;  // EUR por defecto (diferente para ver cambio)
        }

        // ============ EVENT HANDLERS DE CONVERSIÓN ============

        /// <summary>
        /// El usuario cambió la moneda origen o destino.
        /// Concepto: Múltiples eventos (SelectedIndexChanged, TextChanged) disparan el mismo handler.
        /// Esto es el patrón Publisher-Subscriber (Observer Pattern).
        /// </summary>
        private void cbxMonedaElegida_SelectedIndexChanged(object sender, EventArgs e)
            => CalcularConversion();

        private void cbxMonedaACambiar_SelectedIndexChanged(object sender, EventArgs e)
            => CalcularConversion();

        /// <summary>
        /// El usuario escribió/borró caracteres en la cantidad.
        /// Fire frecuentemente: por cada carácter. Por eso guardamos con double.TryParse.
        /// </summary>
        private void tbxCantidad_TextChanged(object sender, EventArgs e)
            => CalcularConversion();

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            tbxCantidad.Clear();
            lblResultado.Text = string.Empty;
        }

        /// <summary>
        /// Realiza la conversión de monedas usando la fórmula:
        /// resultado = cantidad * (tasa_destino / tasa_origen)
        /// 
        /// Concepto: TryParse es más robusto que Parse porque no lanza excepciones.
        /// Si el usuario entra "abc", simplemente mostramos mensaje de error, no crash.
        /// </summary>
        private void CalcularConversion()
        {
            // Validación: necesitamos ambas monedas seleccionadas
            if (cbxMonedaElegida.SelectedItem is not string monedaElegida ||
                cbxMonedaACambiar.SelectedItem is not string monedaACambiar)
            {
                return;
            }

            // Validación con TryParse: convierte string a double de forma segura
            if (double.TryParse(tbxCantidad.Text, out double cantidad))
            {
                // Obtiene las tasas del diccionario (O(1) en lugar de O(n))
                double tasaElegida = tasasDeCambio[monedaElegida];
                double tasaACambiar = tasasDeCambio[monedaACambiar];

                // Fórmula de conversión: normalizar a base (dividir por tasa origen)
                // luego convertir a destino (multiplicar por tasa destino)
                double resultado = cantidad * (tasaACambiar / tasaElegida);

                // Formatea con 2 decimales (F2 = fixed point, 2 decimals)
                lblResultado.Text = $"{resultado:F2} {monedaACambiar}";
            }
            else
            {
                // Si el usuario no ha escrito un número válido, mostrar hint
                lblResultado.Text = "Ingrese cantidad.";
            }
        }

        // ============ EVENT HANDLERS DE UI (TOOLTIPS) ============

        /// <summary>
        /// OwnerDraw: El evento DrawItem se dispara para cada item que necesita dibujarse.
        /// Nos permite controlar totalmente la apariencia de cada elemento del ComboBox.
        /// 
        /// Concepto: DrawItem es más eficiente que CreatingItemsPanel porque reutiliza recursos.
        /// </summary>
        private void cbxMoneda_DrawItem(object? sender, DrawItemEventArgs e)
        {
            // Validación básica
            if (e.Index < 0 || sender is not ComboBox comboBox)
                return;

            // Dibujar fondo (seleccionado o no)
            e.DrawBackground();

            // Obtener texto del item
            string moneda = comboBox.Items[e.Index]?.ToString() ?? string.Empty;

            // Dibujar el texto con el color apropiado
            using Brush pincel = new SolidBrush(e.ForeColor);
            e.Graphics.DrawString(moneda, e.Font, pincel, e.Bounds);

            // Dibujar rectángulo de foco alrededor del item seleccionado
            e.DrawFocusRectangle();
        }

        /// <summary>
        /// Detecta movimiento del ratón en el ComboBox cuando está abierto (DroppedDown).
        /// Si el dropdown está cerrado, no necesitamos procesar eventos de ratón.
        /// </summary>
        private void cbxMoneda_MouseMove(object? sender, MouseEventArgs e)
        {
            if (sender is not ComboBox comboBox || !comboBox.DroppedDown)
            {
                timerMouseHover.Stop();
                return;
            }

            ProcesarHoverRaton(comboBox, e);
        }

        /// <summary>
        /// Detecta si el ratón está parado sobre un item específico.
        /// Compara el índice anterior con el actual para ver si se movió.
        /// 
        /// Concepto: Calcular qué item está bajo el ratón dividiendo Y entre altura del item.
        /// Esto es más eficiente que usar HitTest para cada evento MouseMove.
        /// </summary>
        private void ProcesarHoverRaton(ComboBox comboBox, MouseEventArgs e)
        {
            int itemHeight = comboBox.ItemHeight;
            int indiceHover = e.Y / itemHeight;

            // Validar que el índice esté en rango
            if (indiceHover >= 0 && indiceHover < comboBox.Items.Count)
            {
                // Si el ratón cambió de item, reiniciar el timer
                if (indiceHover != indiceHoverActual)
                {
                    indiceHoverActual = indiceHover;
                    comboBoxMonedaPendiente = comboBox;  // Guardar referencia del ComboBox actual
                    ResetearTimersTooltip(comboBox);
                }
            }
            else
            {
                // El ratón salió del área de items válidos
                DetenerTooltips(comboBox);
            }
        }

        /// <summary>
        /// Reinicia los timers cuando el ratón se detiene en un nuevo item.
        /// Concepto: Los timers solo se inician aquí, no en MouseMove constante.
        /// Esto reduce el consumo de CPU comparado con iniciar en cada evento.
        /// </summary>
        private void ResetearTimersTooltip(ComboBox comboBox)
        {
            timerToolTipMonedas.Stop();     // Si había uno pendiente, cancelar
            toolTipMonedas.Hide(comboBox);  // Ocultar tooltip anterior
            timerMouseHover.Stop();         // Reiniciar contador
            timerMouseHover.Start();        // El usuario tiene 100ms para mover el ratón
        }

        /// <summary>
        /// Detiene todos los timers relacionados con tooltips.
        /// Se llama cuando el ratón sale del área válida.
        /// </summary>
        private void DetenerTooltips(ComboBox comboBox)
        {
            timerMouseHover.Stop();
            timerToolTipMonedas.Stop();
            toolTipMonedas.Hide(comboBox);
        }

        /// <summary>
        /// Timer que verifica si el ratón estuvo parado 100ms en la misma posición.
        /// Si es así, inicia el otro timer para esperar 500ms más antes de mostrar.
        /// 
        /// Concepto: Dos timers en cascada = mejor control sobre timing final.
        /// Así el usuario puede mover rápido el ratón sin triggear tooltips.
        /// </summary>
        private void timerMouseHover_Tick(object? sender, EventArgs e)
        {
            timerMouseHover.Stop();

            // Validar que el ComboBox siga abierto
            if (comboBoxMonedaPendiente is null || !comboBoxMonedaPendiente.DroppedDown)
                return;

            MostrarTooltipDePosicionHover();
        }

        /// <summary>
        /// Prepara los datos del tooltip y lanza el timer que lo mostrará.
        /// El tooltip se mostrará después de 500ms más (timerToolTipMonedas).
        /// </summary>
        private void MostrarTooltipDePosicionHover()
        {
            if (indiceHoverActual >= 0 && indiceHoverActual < comboBoxMonedaPendiente!.Items.Count)
            {
                // Obtener la moneda en la posición actual
                string moneda = comboBoxMonedaPendiente.Items[indiceHoverActual]?.ToString() ?? string.Empty;

                // Buscar su descripción en el diccionario
                if (descripcionesMonedas.TryGetValue(moneda, out string? descripcion))
                {
                    textoToolTipPendiente = descripcion;
                    timerToolTipMonedas.Start();  // Mostrar después de 500ms más
                }
            }
        }

        /// <summary>
        /// Finally, mostrar el tooltip.
        /// Este método se ejecuta después de que transcurrieron los 500ms.
        /// </summary>
        private void timerToolTipMonedas_Tick(object? sender, EventArgs e)
        {
            timerToolTipMonedas.Stop();

            if (comboBoxMonedaPendiente is null || !comboBoxMonedaPendiente.DroppedDown)
                return;

            MostrarTooltip();
        }

        /// <summary>
        /// Muestra el tooltip en la posición correcta (a la derecha del ComboBox).
        /// Utiliza AutoPopDelay para cerrarlo automáticamente después de 5 segundos.
        /// </summary>
        private void MostrarTooltip()
        {
            if (comboBoxMonedaPendiente is not null)
            {
                toolTipMonedas.Show(
                    textoToolTipPendiente,
                    comboBoxMonedaPendiente,
                    comboBoxMonedaPendiente.Width + 5,  // X: 5 píxeles a la derecha del ComboBox
                    0,                                    // Y: Alineado arriba
                    toolTipMonedas.AutoPopDelay);        // Duración: 5000ms
            }
        }

        /// <summary>
        /// Cuando el usuario cierra el dropdown, limpiar todos los recursos relacionados.
        /// Concepto: Limpieza en DropDownClosed evita memory leaks y comportamientos extraños.
        /// </summary>
        private void cbxMoneda_DropDownClosed(object? sender, EventArgs e)
        {
            LimpiarTooltips();

            if (sender is Control control)
                toolTipMonedas.Hide(control);
        }

        /// <summary>
        /// Detiene ambos timers y resetea las variables de estado.
        /// Concepto: Centralizar limpieza en un método único mejora mantenibilidad.
        /// Si olvidamos resetear una variable, habrá un único lugar para corregirlo.
        /// </summary>
        private void LimpiarTooltips()
        {
            timerMouseHover.Stop();
            timerToolTipMonedas.Stop();
            comboBoxMonedaPendiente = null;
            indiceHoverActual = -1;
            textoToolTipPendiente = string.Empty;
        }
    }
}

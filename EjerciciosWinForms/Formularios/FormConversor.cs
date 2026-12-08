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
    /// Formulario que implementa un conversor de monedas con tooltips.
    /// Demuestra conceptos de: Diccionarios, Event Handlers, OwnerDraw en ComboBox
    /// y ToolTip de WinForms.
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
        /// Se muestra en el tooltip de la moneda seleccionada.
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
        private System.Windows.Forms.Timer timerToolTipMoneda = null!;

        // Último elemento resaltado por el desplegable OwnerDraw.
        private ComboBox? comboBoxHover;
        private int indiceHover = -1;

        /// <summary>
        /// Constructor del formulario. Inicializa todos los componentes en orden lógico:
        /// 1. Componentes visuales (InitializeComponent)
        /// 2. Componentes interactivos (ToolTip)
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
            InicializarTimerToolTip();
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
                InitialDelay = 1000,    // Espera 1 segundo antes de mostrar
                ReshowDelay = 100
            };
        }

        /// <summary>
        /// Espera un segundo desde que DrawItem informa de una opción resaltada.
        /// </summary>
        private void InicializarTimerToolTip()
        {
            timerToolTipMoneda = new System.Windows.Forms.Timer(components)
            {
                Interval = 1000
            };
            timerToolTipMoneda.Tick += timerToolTipMoneda_Tick;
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

            // Gestionar el estado mientras se abre y se cierra cada lista.
            cbxMonedaElegida.DropDown += cbxMoneda_DropDown;
            cbxMonedaACambiar.DropDown += cbxMoneda_DropDown;
            cbxMonedaElegida.DropDownClosed += cbxMoneda_DropDownClosed;
            cbxMonedaACambiar.DropDownClosed += cbxMoneda_DropDownClosed;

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
        {
            CalcularConversion();
        }

        private void cbxMonedaACambiar_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalcularConversion();
        }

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

            // En OwnerDraw, el elemento resaltado se informa con DrawItemState.Selected.
            // Solo nos interesa mientras la lista está abierta (no el texto del ComboBox cerrado).
            if (comboBox.DroppedDown && (e.State & DrawItemState.Selected) != 0)
                ProgramarToolTip(comboBox, e.Index);
        }

        private void ProgramarToolTip(ComboBox comboBox, int indice)
        {
            if (comboBoxHover == comboBox && indiceHover == indice)
                return;

            timerToolTipMoneda.Stop();
            toolTipMonedas.Hide(comboBox);
            comboBoxHover = comboBox;
            indiceHover = indice;
            timerToolTipMoneda.Start();
        }

        private void timerToolTipMoneda_Tick(object? sender, EventArgs e)
        {
            timerToolTipMoneda.Stop();

            if (comboBoxHover is null || !comboBoxHover.DroppedDown ||
                indiceHover < 0 || indiceHover >= comboBoxHover.Items.Count)
            {
                return;
            }

            string moneda = comboBoxHover.Items[indiceHover]?.ToString() ?? string.Empty;
            if (descripcionesMonedas.TryGetValue(moneda, out string? descripcion))
            {
                toolTipMonedas.Show(
                    descripcion,
                    comboBoxHover,
                    comboBoxHover.Width + 5,
                    0,
                    toolTipMonedas.AutoPopDelay);
            }
        }

        private void cbxMoneda_DropDown(object? sender, EventArgs e)
        {
            LimpiarToolTipHover();
        }

        private void cbxMoneda_DropDownClosed(object? sender, EventArgs e)
        {
            LimpiarToolTipHover();
        }

        private void LimpiarToolTipHover()
        {
            timerToolTipMoneda.Stop();

            if (comboBoxHover is not null)
                toolTipMonedas.Hide(comboBoxHover);

            comboBoxHover = null;
            indiceHover = -1;
        }

    }
}

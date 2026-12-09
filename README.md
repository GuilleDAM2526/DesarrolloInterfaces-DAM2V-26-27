# DesarrolloInterfaces-DAM2V-26-27
 echo "# DesarrolloInterfaces-DAM2V-26-27" >> README.md
git init
git add README.md
git commit -m "first commit"
git branch -M main
git remote add origin https://github.com/GuilleDAM2526/DesarrolloInterfaces-DAM2V-26-27.git
git push -u origin main

…or push an existing repository from the command line

git remote add origin https://github.com/GuilleDAM2526/DesarrolloInterfaces-DAM2V-26-27.git
git branch -M main
git push -u origin main

Cómo organizar todos los ejercicios del curso en una sola solución
Guía de organización del curso · Visual Studio (.NET 10)
Cómo organizar todos los ejercicios del curso en una única solución
Estructura por carpetas lógicas de solución y lanzadores para consola, WinForms y WPF

1. ¿Por qué usar una única solución?
En lugar de crear decenas de soluciones sueltas a lo largo del curso, resulta mucho más limpio y profesional agrupar todos los ejercicios dentro de una sola solución de Visual Studio (por ejemplo, DesarrolloInterfaces-DAM2V-26-27.sln). De este modo tendrás todo tu código localizado en un único repositorio, podrás reutilizar clases y cambiar rápidamente de proyecto de inicio.

Regla clave en .NET: un solo punto de entrada por proyecto
Dentro de un mismo proyecto de C# no pueden coexistir varios métodos Main activos. Por eso, para no crear un proyecto distinto por cada pequeño ejercicio, centralizaremos cada tecnología en un proyecto lanzador que permita elegir qué actividad ejecutar.
2. Estructura recomendada de la solución
En el Explorador de soluciones de Visual Studio puedes crear carpetas de solución (clic derecho sobre la solución → Agregar → Nueva carpeta de soluciones) para clasificar tus proyectos por bloques tecnológicos:

Solución 'DesarrolloInterfaces-DAM2V-26-27'
├── 📁 01_Consola (carpeta de solución)
└── 💻 EjerciciosConsola (proyecto Aplicación de consola · un único Main)
├── Program.cs (menú selector de ejercicios)
└── Ejercicios/ (una clase estática por cada ejercicio)
├── 📁 02_WinForms (carpeta de solución)
└── 🖥️ EjerciciosWinForms (proyecto Aplicación de Windows Forms)
├── FormSelector.cs (formulario principal con ListBox)
└── Formularios/ (un Form por cada ejercicio)
└── 📁 03_WPF (carpeta de solución)
└── 🎨 EjerciciosWPF (proyecto Aplicación WPF)
├── MainWindow.xaml (ventana principal con ListBox)
└── Ventanas/ (una Window por cada actividad)
Consejo práctico: para ejecutar cualquiera de los tres bloques, haz clic derecho sobre el proyecto correspondiente (EjerciciosConsola, EjerciciosWinForms o EjerciciosWPF) y pulsa Establecer como proyecto de inicio.

3. Bloque 1: proyecto de consola con menú selector
En el proyecto EjerciciosConsola, cada ejercicio se escribe como una clase pública dentro de la carpeta Ejercicios con un método public static void Ejecutar() en lugar de Main.

Ejemplo de un ejercicio individual (Ejercicios/Ejercicio01.cs):

namespace EjerciciosConsola.Ejercicios;

public static class Ejercicio01
{
    public static void Ejecutar()
    {
        Console.WriteLine("--- Ejercicio 1: saludo personalizado ---");
        Console.Write("Introduce tu nombre: ");
        string? nombre = Console.ReadLine();
        Console.WriteLine($"Hola, {nombre}. ¡Bienvenido al curso!");
    }
}
Programa lanzador (Program.cs):

Utilizamos un diccionario que asocia cada número de opción con su descripción y el delegado Action que lanza el método Ejecutar(). Así, añadir un ejercicio nuevo consiste únicamente en agregar una línea al diccionario:

using EjerciciosConsola.Ejercicios;

var ejercicios = new Dictionary<int, (string Descripcion, Action Accion)>
{
    [1] = ("Tema 1 - Saludo personalizado", Ejercicio01.Ejecutar),
    [2] = ("Tema 1 - Cálculo de área", Ejercicio02.Ejecutar)
    // Añade aquí nuevos ejercicios siguiendo el mismo formato
};

int opcion;
do
{
    Console.Clear();
    Console.WriteLine("==========================================");
    Console.WriteLine("   SELECTOR DE EJERCICIOS DE CONSOLA");
    Console.WriteLine("==========================================");

    foreach (var item in ejercicios)
    {
        Console.WriteLine($"  {item.Key}. {item.Value.Descripcion}");
    }
    Console.WriteLine("  0. Salir");
    Console.Write("
Elige una opción: ");

    if (!int.TryParse(Console.ReadLine(), out opcion))
    {
        opcion = -1;
    }

    if (ejercicios.TryGetValue(opcion, out var ejercicioSeleccionado))
    {
        Console.Clear();
        ejercicioSeleccionado.Accion.Invoke();
        Console.WriteLine("
Pulsa cualquier tecla para volver al menú...");
        Console.ReadKey(true);
    }
    else if (opcion != 0)
    {
        Console.WriteLine("Opción no válida. Pulsa una tecla para reintentar...");
        Console.ReadKey(true);
    }

} while (opcion != 0);
4. Bloque 2: formulario lanzador en WinForms
En el proyecto EjerciciosWinForms, cada ejercicio se crea como un nuevo Formulario (Windows Forms) dentro de la carpeta Formularios. El formulario inicial (FormSelector) muestra un ListBox y un botón para abrir la ventana elegida.

Archivo de diseño (FormSelector.Designer.cs):

Define tres controles básicos con propiedades Anchor para que el selector se adapte si redimensionas la ventana: una etiqueta (lblTitulo), la lista (lstFormularios) y el botón (btnEjecutar).

namespace EjerciciosWinForms;

partial class FormSelector
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblTitulo = null!;
    private ListBox lstFormularios = null!;
    private Button btnEjecutar = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitulo = new Label();
        lstFormularios = new ListBox();
        btnEjecutar = new Button();
        SuspendLayout();

        // lblTitulo
        lblTitulo.AutoSize = true;
        lblTitulo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblTitulo.Location = new Point(16, 15);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Size = new Size(245, 19);
        lblTitulo.TabIndex = 0;
        lblTitulo.Text = "Selecciona un formulario para abrir:";

        // lstFormularios
        lstFormularios.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lstFormularios.Font = new Font("Segoe UI", 10F);
        lstFormularios.FormattingEnabled = true;
        lstFormularios.ItemHeight = 17;
        lstFormularios.Location = new Point(16, 44);
        lstFormularios.Name = "lstFormularios";
        lstFormularios.Size = new Size(412, 210);
        lstFormularios.TabIndex = 1;
        lstFormularios.DoubleClick += lstFormularios_DoubleClick;

        // btnEjecutar
        btnEjecutar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        btnEjecutar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnEjecutar.Location = new Point(16, 268);
        btnEjecutar.Name = "btnEjecutar";
        btnEjecutar.Size = new Size(412, 38);
        btnEjecutar.TabIndex = 2;
        btnEjecutar.Text = "Abrir formulario";
        btnEjecutar.UseVisualStyleBackColor = true;
        btnEjecutar.Click += btnEjecutar_Click;

        // FormSelector
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(444, 322);
        Controls.Add(btnEjecutar);
        Controls.Add(lstFormularios);
        Controls.Add(lblTitulo);
        MinimumSize = new Size(340, 260);
        Name = "FormSelector";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Selector de ejercicios WinForms";
        ResumeLayout(false);
        PerformLayout();
    }
}
Archivo de código (FormSelector.cs):

Usamos un record interno que guarda el título visible y una función fábrica (Func<Form>). Al guardar la función en lugar de la instancia, el formulario solo se crea en memoria cuando el usuario lo abre y puede abrirse tantas veces como se desee sin errores de objeto desechado (ObjectDisposedException).

using EjerciciosWinForms.Formularios;

namespace EjerciciosWinForms;

public partial class FormSelector : Form
{
    private record ElementoFormulario(string Titulo, Func<Form> CrearFormulario)
    {
        public override string ToString() => Titulo;
    }

    public FormSelector()
    {
        InitializeComponent();
        CargarFormularios();
    }

    private void CargarFormularios()
    {
        lstFormularios.Items.Add(new ElementoFormulario(
            "Tema 8 - Conversor de temperatura",
            () => new FormConversor()));

        lstFormularios.Items.Add(new ElementoFormulario(
            "Tema 9 - Gestión de lista de tareas",
            () => new FormTareas()));

        // Añade aquí nuevos formularios del curso

        if (lstFormularios.Items.Count > 0)
        {
            lstFormularios.SelectedIndex = 0;
        }
    }

    private void AbrirSeleccionado()
    {
        if (lstFormularios.SelectedItem is not ElementoFormulario item)
            return;

        using Form formulario = item.CrearFormulario();
        formulario.ShowDialog(this);
    }

    private void btnEjecutar_Click(object? sender, EventArgs e) => AbrirSeleccionado();

    private void lstFormularios_DoubleClick(object? sender, EventArgs e) => AbrirSeleccionado();
}
5. Bloque 3: ventana lanzadora en WPF
En el proyecto EjerciciosWPF se aplica exactamente la misma idea: la ventana inicial (MainWindow.xaml) contiene un ListBox enlazado a una lista de elementos con Func<Window>, y cada ejercicio se crea como una nueva Ventana (WPF) dentro de la carpeta Ventanas.

Buenas prácticas al añadir ejercicios nuevos
Nombres claros: nombra tus clases y ventanas con el número de tema y actividad (por ejemplo, T12_Actividad01Window).
Espacios de nombres coherentes: si creas subcarpetas dentro de un proyecto, Visual Studio añadirá el nombre de la carpeta al namespace; recuerda importarlo con using en el lanzador.
Sin puntos de entrada duplicados: nunca agregues un segundo Main en consola ni un segundo App.xaml en WPF.
6. Ampliación opcional: carga automática por reflexión en WinForms
Si prefieres no registrar cada nuevo formulario a mano en FormSelector.cs, puedes hacer que el selector detecte automáticamente todas las clases que hereden de Form dentro del ensamblado actual mediante reflexión (System.Reflection).

using System.Reflection;

namespace EjerciciosWinForms;

public partial class FormSelector : Form
{
    private record ElementoFormulario(string Titulo, Func<Form> CrearFormulario)
    {
        public override string ToString() => Titulo;
    }

    public FormSelector()
    {
        InitializeComponent();
        CargarFormulariosAutomaticamente();
    }

    private void CargarFormulariosAutomaticamente()
    {
        var tiposFormulario = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(t => typeof(Form).IsAssignableFrom(t)
                      && !t.IsAbstract
                      && t != typeof(FormSelector))
            .OrderBy(t => t.Name);

        foreach (Type tipo in tiposFormulario)
        {
            // Comprueba que tenga un constructor sin parámetros para poder instanciarlo
            if (tipo.GetConstructor(Type.EmptyTypes) is null)
                continue;

            string titulo = ObtenerTituloLegible(tipo);

            lstFormularios.Items.Add(new ElementoFormulario(
                titulo,
                () => (Form)Activator.CreateInstance(tipo)!));
        }

        if (lstFormularios.Items.Count > 0)
        {
            lstFormularios.SelectedIndex = 0;
        }
    }

    private static string ObtenerTituloLegible(Type tipo)
    {
        // Si tiene un atributo personalizado con título, lo usa; si no, usa el nombre de la clase
        var atributo = tipo.GetCustomAttribute<TituloEjercicioAttribute>();
        return atributo is not null ? atributo.Titulo : tipo.Name;
    }

    private void AbrirSeleccionado()
    {
        if (lstFormularios.SelectedItem is not ElementoFormulario item)
            return;

        using Form formulario = item.CrearFormulario();
        formulario.ShowDialog(this);
    }

    private void btnEjecutar_Click(object? sender, EventArgs e) => AbrirSeleccionado();

    private void lstFormularios_DoubleClick(object? sender, EventArgs e) => AbrirSeleccionado();
}

[AttributeUsage(AttributeTargets.Class)]
public sealed class TituloEjercicioAttribute(string titulo) : Attribute
{
    public string Titulo { get; } = titulo;
}
Con ese atributo opcional, puedes añadir un título descriptivo encima de cada clase de ejercicio (si no lo pones, el selector mostrará directamente el nombre de la clase):

namespace EjerciciosWinForms.Formularios;

[TituloEjercicio("Tema 8 - Conversor de temperatura")]
public partial class FormConversor : Form
{
    // Código del formulario
}
¿Cuándo conviene carga automática y cuándo manual?
Carga automática: ideal cuando creas muchos formularios independientes (FormT08_Ej01, FormT08_Ej02, etc.) y quieres que aparezcan solos sin modificar el selector. Solo requiere que cada formulario tenga un constructor público sin parámetros.
Carga manual: más sencilla al empezar el curso y recomendable si un ejercicio abre cuadros de diálogo o ventanas secundarias que no deben aparecer listados en el menú principal. Esta misma lógica puede aplicarse en WPF buscando clases que hereden de Window distintas de MainWindow.

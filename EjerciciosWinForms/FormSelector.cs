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
            "Tema 8 - Conversor de monedas",
            () => new FormConversorMonedas()));



        lstFormularios.Items.Add(new ElementoFormulario(
            "Tema 9 - Gestión de lista de tareas",
            () => new FormTareas()));


        lstFormularios.Items.Add(new ElementoFormulario(
            "Tema Libre - Vault 26",
            () => new FormVault26()));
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
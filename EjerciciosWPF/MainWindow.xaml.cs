using System.Windows;
using EjerciciosWPF.Ventanas;

namespace EjerciciosWPF;

public partial class MainWindow : Window
{
    private record ElementoVentana(string Titulo, Func<Window> CrearVentana);

    public MainWindow()
    {
        InitializeComponent();

       // lstVentanas.Items.Add(new ElementoVentana(
         //"Tema 8 - Conversor de monedas",
           // () => new VentanaConversorMonedas()));

//        lstVentanas.Items.Add(new ElementoVentana(
  //          "Tema 9 - Gestión de lista de tareas",
    //        () => new VentanaTareas()));

        if (lstVentanas.Items.Count > 0)
            lstVentanas.SelectedIndex = 0;
    }

    private void AbrirSeleccionada()
    {
        if (lstVentanas.SelectedItem is not ElementoVentana item)
            return;

        Window ventana = item.CrearVentana();
        ventana.Owner = this;
        ventana.ShowDialog();
    }

    private void btnEjecutar_Click(object sender, RoutedEventArgs e)
        => AbrirSeleccionada();

    private void lstVentanas_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        => AbrirSeleccionada();
}
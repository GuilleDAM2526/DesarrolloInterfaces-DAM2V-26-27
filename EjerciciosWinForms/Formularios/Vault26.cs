using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EjerciciosWinForms.Formularios
{
    public partial class FormVault26 : Form
    {
        // ////////////////////
        // DATOS Y ESTADO DEL FORMULARIO
        // ////////////////////
        private const int MaxExploradoresPorMision = 3;
        private bool ajustandoArmas;

        private string? archivoImagenSeleccionado;

        private List<string> exploradores = new List<string>
        {
            "Lucy MacLean",
            "Ma June",
            "Maximus",
            "Nick Valentine",
            "Piper Wright",
            "Preston Garvey",
            "The Ghoul",
            "Three Dog"
        };

        private List<string> exploradoresJubilados = new List<string>();

        // Relaciona el nombre visible del explorador con su archivo de imagen.
        private Dictionary<string, string> nombreImagen = new Dictionary<string, string>
        {
            { "Lucy MacLean", "Lucy.png" },
            { "Ma June", "Ma_June.png" },
            { "Maximus", "Maximus.png" },
            { "Nick Valentine", "Nick_Valentine.png" },
            { "Piper Wright", "Piper.png" },
            { "Preston Garvey", "Preston_Garvey.png" },
            { "The Ghoul", "The_Ghoul.png" },
            { "Three Dog", "Three_Dog.png" }
        };

        private List<string> misiones = new List<string>
        {
            "Explorar grandes Almacenes",
            "Explorar un Super-Duper Mart cercano",
            "Explorar una estacion de Red Rocket",
            "Explorar el Yermo",
            "Explorar un refugio",
            "Explorar un asentamiento",
            "Buscar a un superviviente",
            "Buscar suministros",
            "Buscar suministros médicos",
            "Buscar armas y munición",
            "Buscar comida y agua",
            "Buscar piezas de robot"
        };

        private readonly string[] estadosDeLaMision =
        {
            "Estado de la misión: Saliendo del refugio...",
            "Estado de la misión: En ruta a la misión...",
            "Estado de la misión: Explorando la zona...",
            "Estado de la misión: Regresando al refugio...",
            "Estado de la misión: Misión completada."
        };

        // ////////////////////
        // INICIALIZACIÓN
        // ////////////////////
        public FormVault26()
        {
            InitializeComponent();
            ConfigurarEventos();
            CargarDatosIniciales();
        }

        private void ConfigurarEventos()
        {
            modoNocturnoToolStripMenuItem.Click += modoNocturnoToolStripMenuItem_Click;
            modoDiurnoToolStripMenuItem.Click += modoDiurnoToolStripMenuItem_Click;
            modoFalloutToolStripMenuItem.Click += modoFalloutToolStripMenuItem_Click;
            cbxMisiones.SelectedIndexChanged += cbxMisiones_SelectedIndexChanged;
            rbtLigera.CheckedChanged += rbtArmadura_CheckedChanged;
            rbtMedia.CheckedChanged += rbtArmadura_CheckedChanged;
            rbtPesada.CheckedChanged += rbtArmadura_CheckedChanged;
            clbArmas.ItemCheck += clbArmas_ItemCheck;
            btnAnadirImagen.Click += btnAnadirImagen_Click;
            btnAnadirExplorador.Click += btnAnadirExplorador_Click;
            btnJubilarExplorador.Click += btnJubilarExplorador_Click;
            cbxExploradoresJubilados.SelectedIndexChanged += cbxExploradoresJubilados_SelectedIndexChanged;
            btnIniciarMision.Click += btnIniciarMision_Click;
            tkbVelocidad.Scroll += tkbVelocidad_Scroll;
        }

        private void CargarDatosIniciales()
        {
            tkbVelocidad.Minimum = 1;
            tkbVelocidad.Maximum = 10;
            tkbVelocidad.Value = 1;
            lblVelocidad.Text = $"{tkbVelocidad.Value}x";

            cbxMisiones.Items.Add("Elige misión");
            AnadirLista(misiones, cbxMisiones.Items);
            cbxMisiones.SelectedIndex = 0;
            cbxExploradoresJubilados.Items.Add("Elige jubilado");
            AnadirLista(exploradoresJubilados, cbxExploradoresJubilados.Items);
            cbxExploradoresJubilados.SelectedIndex = 0;
            AnadirLista(exploradores, lbxExploradores.Items);
            ActualizarImagenesExploradoresMision();
            ActualizarContadorExploradores();
            AjustarArmasAlEquipo();
        }
        // ////////////////////
        // EVENTOS DE BOTONES
        // ////////////////////
        private void btnAnadir_Click(object sender, EventArgs e)
        {
            MoverSeleccionado(lbxExploradores, lbxExploradoresMision);
        }

        private void btnAnadirVarios_Click(object sender, EventArgs e)
        {
            MoverVarios(lbxExploradores, lbxExploradoresMision);
        }

        private void btnRetirar_Click(object sender, EventArgs e)
        {
            MoverSeleccionado(lbxExploradoresMision, lbxExploradores);
        }

        private void btnRetirarVarios_Click(object sender, EventArgs e)
        {
            MoverTodos(lbxExploradoresMision, lbxExploradores);
        }

        private void btnJubilarExplorador_Click(object sender, EventArgs e)
        {
            if (lbxExploradores.SelectedItem == null)
            {
                MessageBox.Show("Selecciona un explorador para jubilar.");
                return;
            }

            string exploradorJubilado = lbxExploradores.SelectedItem.ToString() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(exploradorJubilado))
            {
                exploradores.Remove(exploradorJubilado);
                exploradoresJubilados.Add(exploradorJubilado);
                lbxExploradores.Items.Remove(exploradorJubilado);
                cbxExploradoresJubilados.Items.Add(exploradorJubilado);
                RegistrarAccion($"Explorador jubilado: {exploradorJubilado}");
            }
        }

        private void btnAnadirImagen_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Archivos de imagen (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg|Todos los archivos (*.*)|*.*";
                openFileDialog.Title = "Selecciona una imagen para el explorador";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string rutaArchivo = openFileDialog.FileName;
                    string nombreArchivo = Path.GetFileName(rutaArchivo);
                    string carpetaImagenes = Path.Combine(
                        AppContext.BaseDirectory, "Recursos", "Vault26");
                    Directory.CreateDirectory(carpetaImagenes);
                    string rutaDestino = Path.Combine(carpetaImagenes, nombreArchivo);

                    // Evita copiar un archivo sobre sí mismo si ya está en la carpeta de destino.
                    if (!string.Equals(
                        Path.GetFullPath(rutaArchivo),
                        Path.GetFullPath(rutaDestino),
                        StringComparison.OrdinalIgnoreCase))
                    {
                        File.Copy(rutaArchivo, rutaDestino, true);
                    }

                    // Conserva la imagen elegida hasta que se escriba el nombre del explorador.
                    archivoImagenSeleccionado = nombreArchivo;
                    lblImagenActual.Text = $"Imagen seleccionada: {nombreArchivo}";
                    RegistrarAccion($"Imagen seleccionada: {nombreArchivo}");
                }
            }
        }

        private void btnAnadirExplorador_Click(object sender, EventArgs e)
        {
            if (cbxExploradoresJubilados.SelectedIndex > 0 &&
                cbxExploradoresJubilados.SelectedItem is string exploradorJubilado)
            {
                exploradoresJubilados.Remove(exploradorJubilado);
                exploradores.Add(exploradorJubilado);
                lbxExploradores.Items.Add(exploradorJubilado);
                cbxExploradoresJubilados.Items.Remove(exploradorJubilado);
                cbxExploradoresJubilados.SelectedIndex = 0;

                RegistrarAccion($"Explorador reincorporado: {exploradorJubilado}");
                return;
            }

            string nombreExplorador = tbxNuevoExplorador.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombreExplorador))
            {
                MessageBox.Show("Escribe el nombre del explorador.");
                return;
            }

            if (lbxExploradores.Items.Contains(nombreExplorador))
            {
                MessageBox.Show("Ese explorador ya está en la lista.");
                return;
            }

            if (exploradoresJubilados.Contains(nombreExplorador))
            {
                MessageBox.Show("Selecciona al explorador jubilado en el desplegable para reincorporarlo.");
                return;
            }

            // Usa la imagen elegida o, si no se seleccionó ninguna, el retrato predeterminado.
            string archivoImagen = archivoImagenSeleccionado ?? "Vault_Boy.jpg";
            nombreImagen[nombreExplorador] = archivoImagen;
            exploradores.Add(nombreExplorador);
            lbxExploradores.Items.Add(nombreExplorador);

            RegistrarAccion($"Nuevo explorador añadido: {nombreExplorador}");
            tbxNuevoExplorador.Clear();
            lblImagenActual.Text = "Imagen actual:";
            archivoImagenSeleccionado = null;
        }

        private async void btnIniciarMision_Click(object sender, EventArgs e)
        {
            if (lbxExploradoresMision.Items.Count == 0)
            {
                MessageBox.Show("No hay exploradores asignados a la misión.");
                return;
            }
            if (!rbtLigera.Checked && !rbtMedia.Checked && !rbtPesada.Checked)
            {
                MessageBox.Show("Selecciona un tipo de armadura.");
                return;
            }
            if (clbArmas.CheckedItems.Count == 0)
            {
                MessageBox.Show("Selecciona al menos un arma por explorador");
                return;
            }
            if (cbxMisiones.SelectedIndex <= 0)
            {
                MessageBox.Show("Selecciona una misión.");
                return;
            }

            List<string> informe = CrearInformeMision();
            int velocidad = tkbVelocidad.Value;
            TimeSpan retrasoEntreEstados = TimeSpan.FromSeconds(20.0 / velocidad);

            lbxDatosMision.Items.Clear();
            pgbEstadoMision.Value = 0;
            lbxDatosMision.Items.AddRange(informe.Take(6).Cast<object>().ToArray());

            btnIniciarMision.Enabled = false;
            tkbVelocidad.Enabled = false;
            try
            {
                for (int i = 6; i < informe.Count; i++)
                {
                    await Task.Delay(retrasoEntreEstados);
                    lbxDatosMision.Items.Add(informe[i]);

                    int estadoActual = i - 5;
                    pgbEstadoMision.Value = estadoActual * 100 / estadosDeLaMision.Length;
                }

                RegistrarAccion("Misión completada");
            }
            finally
            {
                btnIniciarMision.Enabled = true;
                tkbVelocidad.Enabled = true;
            }
        }

        private void tkbVelocidad_Scroll(object sender, EventArgs e)
        {
            lblVelocidad.Text = $" {tkbVelocidad.Value}x";
            RegistrarAccion($"Velocidad de la misión ajustada a: {tkbVelocidad.Value}x");
        }

        private void btnGuardarInforme_Click(object sender, EventArgs e)
        {
            if (lbxDatosMision.Items.Count == 0)
            {
                MessageBox.Show("No hay informe de misión para guardar.");
                return;
            }
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Archivo de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*";
                saveFileDialog.Title = "Guardar informe de misión";
                saveFileDialog.FileName = "InformeMision.txt";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string rutaArchivo = saveFileDialog.FileName;
                    File.WriteAllLines(rutaArchivo, lbxDatosMision.Items.Cast<string>());
                    RegistrarAccion($"Informe de misión guardado en: {rutaArchivo}");
                    MessageBox.Show($"Informe de misión guardado en: {rutaArchivo}");
                }
            }
        }

        private void btnImprimirInforme_Click(object sender, EventArgs e)
        {
            if (lbxDatosMision.Items.Count == 0)
            {
                MessageBox.Show("No hay informe de misión para imprimir.");
                return;
            }
            //aqui vamos a guardar el informe en pdf
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Archivo PDF (*.pdf)|*.pdf|Todos los archivos (*.*)|*.*";
                saveFileDialog.Title = "Guardar informe de misión como PDF";
                saveFileDialog.FileName = "InformeMision.pdf";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string rutaArchivo = saveFileDialog.FileName;
                    // Aquí puedes implementar la lógica para generar un PDF con el informe.
                    // Por simplicidad, vamos a guardar el informe como texto en un archivo PDF.
                    File.WriteAllLines(rutaArchivo, lbxDatosMision.Items.Cast<string>());
                    MessageBox.Show($"Informe de misión guardado como PDF en: {rutaArchivo}");
                }

                RegistrarAccion("Informe de misión impreso.");
            }
        }
        private void modoNocturnoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AplicarTema(this, Color.FromArgb(35, 35, 35), Color.White);
        }

        private void modoDiurnoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AplicarTema(this, Color.White, Color.Black);
        }

        private void modoFalloutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AplicarTema(this, Color.Black, Color.FromArgb(106, 153, 85));
        }

        private void limpiarFormularioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Reinicia el formulario a su estado inicial.
            LimpiarFormulario();

        }
        private void deshacerTodosLosCambiosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                "¿Estás seguro de que deseas deshacer todos los cambios?",
                "Confirmar",
                MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                return;
            }

            LimpiarFormulario();

            while (cbxExploradoresJubilados.Items.Count > 1)
            {
                string explorador = cbxExploradoresJubilados.Items[1].ToString()!;
                cbxExploradoresJubilados.Items.RemoveAt(1);
                exploradoresJubilados.Remove(explorador);
                exploradores.Add(explorador);
                lbxExploradores.Items.Add(explorador);
            }

            cbxExploradoresJubilados.SelectedIndex = 0;
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        // ////////////////////
        // EVENTOS DE CAMBIO DE CONTROLES
        // ////////////////////
        private void cbxExploradoresJubilados_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxExploradoresJubilados.SelectedIndex > 0)
            {
                RegistrarAccion($"Explorador jubilado seleccionado: {cbxExploradoresJubilados.SelectedItem}");
            }
        }

        private void clbArmas_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (!ajustandoArmas &&
                e.NewValue == CheckState.Checked &&
                e.CurrentValue != CheckState.Checked &&
                clbArmas.CheckedItems.Count >= lbxExploradoresMision.Items.Count)
            {
                e.NewValue = e.CurrentValue;
                MessageBox.Show("No puedes seleccionar más armas que exploradores asignados.");
                return;
            }

            if (!ajustandoArmas)
            {
                // ItemCheck ocurre antes de que CheckedItems refleje el nuevo estado.
                BeginInvoke(new Action(ActualizarContadorArmas));
            }
            RegistrarAccion($"Arma {(e.NewValue == CheckState.Checked ? "seleccionada" : "deseleccionada")}: {clbArmas.Items[e.Index]}");
        }

        private void cbxMisiones_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxMisiones.SelectedIndex > 0)
            {
                RegistrarAccion($"Misión seleccionada: {cbxMisiones.SelectedItem}");
            }
        }

        private void rbtArmadura_CheckedChanged(object sender, EventArgs e)
        {
            if (sender is RadioButton radioButton && radioButton.Checked)
            {
                RegistrarAccion($"Armadura seleccionada: {radioButton.Text}");
            }
        }

        // ////////////////////
        // MÉTODOS AUXILIARES Y LÓGICA
        // ////////////////////


        private void LimpiarFormulario()
        {
            lbxDatosMision.Items.Clear();
            pgbEstadoMision.Value = 0;
            tkbVelocidad.Value = 1;
            clbArmas.ClearSelected();
            rbtLigera.Checked = false;
            rbtMedia.Checked = false;
            rbtPesada.Checked = false;
            cbxMisiones.SelectedIndex = 0;
            MoverTodos(lbxExploradoresMision, lbxExploradores);
            pbxExplorador1.Image = null;
            pbxExplorador2.Image = null;
            pbxExplorador3.Image = null;
            RegistrarAccion("Formulario reiniciado a estado inicial.");
        }
        private void MoverObjeto(object elemento, ListBox origen, ListBox destino)
        {
            destino.Items.Add(elemento);
            origen.Items.Remove(elemento);

            // Refresca los retratos siempre que cambia el equipo asignado.
            if (origen == lbxExploradoresMision || destino == lbxExploradoresMision)
            {
                ActualizarImagenesExploradoresMision();
                ActualizarContadorExploradores();
                AjustarArmasAlEquipo();
            }
        }
        private void MoverSeleccionado(ListBox origen, ListBox destino)
        {
            if (origen.SelectedItem == null)
                return;

            if (destino == lbxExploradoresMision &&
                destino.Items.Count >= MaxExploradoresPorMision)
            {
                MessageBox.Show("No puedes añadir más de 3 exploradores a la misión.");
                return;
            }

            object elemento = origen.SelectedItem;

            int indice = origen.SelectedIndex;

            MoverObjeto(elemento, origen, destino);

            if (origen.Items.Count > 0)
            {
                origen.SelectedIndex =
                    Math.Min(indice, origen.Items.Count - 1);
            }

            RegistrarAccion("Explorador movido");
        }

        private void MoverTodos(
            ListBox origen,
            ListBox destino)
        {
            if (origen.Items.Count == 0)
                return;

            while (origen.Items.Count > 0)
            {
                object elemento = origen.Items[0];

                MoverObjeto(elemento, origen, destino);
            }

            RegistrarAccion("Todos los exploradores movidos");
        }
        private void MoverVarios(
            ListBox origen, ListBox destino)
        {
            if (origen.SelectedItems.Count == 0)
            {
                MessageBox.Show("Selecciona Exploradores");
                return;
            }

            if (destino == lbxExploradoresMision &&
                origen.SelectedItems.Count > MaxExploradoresPorMision - destino.Items.Count)
            {
                MessageBox.Show("La selección supera el máximo de 3 exploradores por misión.");
                return;
            }

            var seleccionados = origen.SelectedItems.Cast<object>().ToList();

            foreach (object elemento in seleccionados)
            {
                MoverObjeto(elemento, origen, destino);
            }
        }

        private void AnadirLista(List<string> nombres, IList destino)
        {
            foreach (string nombre in nombres)
            {
                if (string.IsNullOrWhiteSpace(nombre))
                {
                    return;
                }
                destino.Add(nombre.Trim());
            }
        }

        // Sincroniza los tres retratos con los exploradores asignados a la misión.
        private void ActualizarImagenesExploradoresMision()
        {
            PictureBox[] pictureBoxes =
            {
                pbxExplorador1,
                pbxExplorador2,
                pbxExplorador3
            };

            for (int i = 0; i < pictureBoxes.Length; i++)
            {
                PictureBox pictureBox = pictureBoxes[i];

                // Libera la imagen anterior para evitar mantener archivos bloqueados.
                pictureBox.Image?.Dispose();
                pictureBox.Image = null;
                pictureBox.SizeMode = PictureBoxSizeMode.Zoom;

                // Si no hay explorador en esta posición, el retrato queda vacío.
                if (i >= lbxExploradoresMision.Items.Count)
                    continue;

                string nombreExplorador = lbxExploradoresMision.Items[i]?.ToString() ?? string.Empty;

                // Busca el archivo asociado al nombre que aparece en la lista.
                if (!nombreImagen.TryGetValue(nombreExplorador, out string? nombreArchivo))
                    continue;

                string ruta = Path.Combine(
                    AppContext.BaseDirectory, "Recursos", "Vault26", nombreArchivo);

                // Carga el retrato solo si el archivo está disponible en la ruta esperada.
                if (File.Exists(ruta))
                {
                    pictureBox.Image = Image.FromFile(ruta);
                }
            }
        }
        private void ActualizarContadorExploradores()
        {
            lblExploradoresMision.Text =
                $"Exploradores en misión ({lbxExploradoresMision.Items.Count}/{MaxExploradoresPorMision}) |";
        }

        private void AjustarArmasAlEquipo()
        {
            int maximoArmas = lbxExploradoresMision.Items.Count;

            if (clbArmas.CheckedItems.Count > maximoArmas)
            {
                // Al reducir el equipo, desmarca desde el final hasta cumplir el nuevo límite.
                ajustandoArmas = true;
                try
                {
                    for (int i = clbArmas.Items.Count - 1;
                         i >= 0 && clbArmas.CheckedItems.Count > maximoArmas;
                         i--)
                    {
                        if (clbArmas.GetItemChecked(i))
                            clbArmas.SetItemChecked(i, false);
                    }
                }
                finally
                {
                    ajustandoArmas = false;
                }
            }

            ActualizarContadorArmas();
        }


        private void ActualizarContadorArmas()
        {
            gbxArmas.Text =
                $"Elige armamento: ({clbArmas.CheckedItems.Count}/{lbxExploradoresMision.Items.Count})";
        }

        private List<string> CrearInformeMision()
        {
            string armaduraElegida = rbtLigera.Checked
                ? "Ligera"
                : rbtMedia.Checked
                    ? "Media"
                    : "Pesada";

            List<string> informe = new List<string>
            {
                "Exploradores elegidos para la misión:",
                string.Join(", ", lbxExploradoresMision.Items.Cast<string>()),
                $"Armadura elegida: {armaduraElegida}",
                $"Armas elegidas: {string.Join(", ", clbArmas.CheckedItems.Cast<string>())}",
                $"Misión elegida: {cbxMisiones.SelectedItem}",
                $"Velocidad de la misión: {tkbVelocidad.Value}x"
            };

            RegistrarAccion("En la misión");
            informe.AddRange(estadosDeLaMision);
            return informe;
        }

        private void RegistrarAccion(string accion)
        {
            lblEstadoAccion.Text = $"Última acción: {accion}";
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void AplicarTema(Control control, Color fondo, Color texto)
        {
            control.BackColor = fondo;
            control.ForeColor = texto;

            foreach (Control hijo in control.Controls)
            {
                AplicarTema(hijo, fondo, texto);
            }

            // ToolStripMenuItem no se incluye en Controls, así que se recorren por separado.
            if (control is MenuStrip menu)
            {
                AplicarTemaMenu(menu.Items, fondo, texto);
            }
        }

        private void AplicarTemaMenu(
            ToolStripItemCollection elementos,
            Color fondo,
            Color texto)
        {
            foreach (ToolStripItem elemento in elementos)
            {
                elemento.BackColor = fondo;
                elemento.ForeColor = texto;

                if (elemento is ToolStripMenuItem submenu)
                {
                    AplicarTemaMenu(submenu.DropDownItems, fondo, texto);
                }
            }
        }

        private void btnCambiarFuente_Click(object sender, EventArgs e)
        {
            using (FormEstilos dlgEstilo = new FormEstilos())
            {
                if (dlgEstilo.ShowDialog(this) == DialogResult.OK)
                {
                    lbxDatosMision.Font = new Font(
                        dlgEstilo.FuenteSeleccionada,
                        dlgEstilo.FuenteSeleccionada.Style);
                    lbxDatosMision.BackColor = dlgEstilo.ColorFondoSeleccionado;
                    lbxDatosMision.ForeColor = dlgEstilo.ColorTextoSeleccionado;
                    RegistrarAccion("Formato de informe actualizado.");
                }
            }
        }

    }
}

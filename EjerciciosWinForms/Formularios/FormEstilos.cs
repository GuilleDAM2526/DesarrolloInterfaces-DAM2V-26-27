using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EjerciciosWinForms.Formularios
{
    public partial class FormEstilos : Form
    {
        public Font FuenteSeleccionada { get; private set; } = SystemFonts.DefaultFont;
        public Color ColorFondoSeleccionado { get; private set; } = Color.White;
        public Color ColorTextoSeleccionado { get; private set; } = Color.Black;

        public FormEstilos()
        {
            InitializeComponent();
            Load += FormEstilos_Load;
            cbxFuente.SelectedIndexChanged += ControlesTicket_Changed;
            cbxEstilos.SelectedIndexChanged += ControlesTicket_Changed;
            cbxTamano.SelectedIndexChanged += ControlesTicket_Changed;
            clbEfectos.ItemCheck += clbEfectos_ItemCheck;
            btnAceptar.DialogResult = DialogResult.OK;
            btnCancelar.DialogResult = DialogResult.Cancel;
            AcceptButton = btnAceptar;
            CancelButton = btnCancelar;
        }

        private void FormEstilos_Load(object sender, EventArgs e)
        {
            // Cargar fuentes instaladas
            foreach (FontFamily familia in FontFamily.Families)
            {
                cbxFuente.Items.Add(familia.Name);
            }

            // Cargar estilos
            cbxEstilos.Items.Add("Regular");
            cbxEstilos.Items.Add("Negrita");
            cbxEstilos.Items.Add("Cursiva");
            cbxEstilos.Items.Add("Negrita y Cursiva");

            // Cargar tamaños pares de 8 a 18
            for (int i = 8; i <= 18; i += 2)
            {
                cbxTamano.Items.Add(i);
            }

            // Selección inicial por defecto
            if (cbxFuente.Items.Count > 0) cbxFuente.SelectedIndex = 0;
            cbxEstilos.SelectedIndex = 0;
            cbxTamano.SelectedIndex = 2; // Tamaño 12

            ActualizarMuestraTicket();
        }

        private void ControlesTicket_Changed(object sender, EventArgs e)
        {
            ActualizarMuestraTicket();
        }

        private void clbEfectos_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            BeginInvoke((MethodInvoker)ActualizarMuestraTicket);
        }

        private void ActualizarMuestraTicket()
        {
            if (cbxFuente.SelectedIndex == -1 || cbxTamano.SelectedIndex == -1) return;

            string nombreFuente = cbxFuente.SelectedItem.ToString();
            int tamano = Convert.ToInt32(cbxTamano.SelectedItem);
            FontStyle estilo = FontStyle.Regular;

            switch (cbxEstilos.SelectedIndex)
            {
                case 0: estilo = FontStyle.Regular; break;
                case 1: estilo = FontStyle.Bold; break;
                case 2: estilo = FontStyle.Italic; break;
                case 3: estilo = FontStyle.Bold | FontStyle.Italic; break;
            }

            if (clbEfectos.CheckedItems.Contains("Subrayado")) estilo |= FontStyle.Underline;
            if (clbEfectos.CheckedItems.Contains("Tachado")) estilo |= FontStyle.Strikeout;

            FuenteSeleccionada = new Font(nombreFuente, tamano, estilo);
            tbxMuestra.Font = FuenteSeleccionada;
        }

        private void btnColorFondoTicket_Click(object sender, EventArgs e)
        {
            colorDialogFondo.Color = ColorFondoSeleccionado;

            if (colorDialogFondo.ShowDialog() == DialogResult.OK)
            {
                ColorFondoSeleccionado = colorDialogFondo.Color;
                tbxMuestra.BackColor = ColorFondoSeleccionado;
            }
        }

        private void btnColorTextoTicket_Click(object sender, EventArgs e)
        {
            colorDialogTexto.Color = ColorTextoSeleccionado;

            if (colorDialogTexto.ShowDialog() == DialogResult.OK)
            {
                ColorTextoSeleccionado = colorDialogTexto.Color;
                tbxMuestra.ForeColor = ColorTextoSeleccionado;
            }
        }
    }
}

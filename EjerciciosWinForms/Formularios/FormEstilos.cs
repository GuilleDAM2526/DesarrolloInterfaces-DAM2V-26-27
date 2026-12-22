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
        public FormEstilos()
        {
            InitializeComponent();
            CargarDatos();
        }

        /// 
        /// Listas
        /// //////////////////
        /// 
        private List<String> estilos = new List<String>
        {
            "Arial",
            "Calibri",
            "Comic Sans MS",
            "Courier New",
            "Georgia",
            "Impact",
            "Verdana",
            "Times New Roman"
        };

        private void CargarDatos()
        {
            AnadirLista(estilos, cbxFuente.Items);
        }

        private void cbxFuente_SelectedIndexChanged(object sender, EventArgs e)
        {

            // Obtener el estilo seleccionado del ComboBox
            

            string estiloSeleccionado = cbxFuente.SelectedItem.ToString();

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
    }
}

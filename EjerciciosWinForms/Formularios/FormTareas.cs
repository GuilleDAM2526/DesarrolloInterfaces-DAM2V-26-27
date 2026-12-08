using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace EjerciciosWinForms.Formularios
{
    public partial class FormTareas : Form
    {
        private int tareasAbandonadas;
        private int tareasCompletadas;

        public FormTareas()
        {
            InitializeComponent();
        }

        private void btnAnadir_Click(object sender, EventArgs e)
        {
            /*Para añadir un elemento a la lista primero hago una comprobación de que hay algo escrito
            en el cuadro de texto, luego hago otra comprobación para ver si el elemento existe o no ya
            en la lista. Si ya existe muestro un mensaje y, en caso contrario, lo añado a la lista y
            actualizo la etiqueta con el número total de elementos.*/
            if (!string.IsNullOrWhiteSpace(tbxTarea.Text))
            {
                if (lbxTareas.Items.Contains(tbxTarea.Text))
                {
                    MessageBox.Show("La tarea ya existe en la lista");
                }
                else
                {
                    lbxTareas.Items.Add(tbxTarea.Text);
                    lblTareasPendientes.Text = $"Tareas pendientes: {lbxTareas.Items.Count}";
                    tbxTarea.Text = "";
                }
            }
        }

        private void lbxTareas_SelectedIndex(object sender, EventArgs e)
        {
            /*Cuando selecciono un elemento de lbxTareas, lo muestro en el cuadro de texto tbxTareaSeleccionada*/
            if (lbxTareas.SelectedItem != null)
            {
                tbxTareaSeleccionada.Text = lbxTareas.SelectedItem.ToString();
            }
            else
            {
                tbxTareaSeleccionada.Text = "Seleccione una tarea..";
            }
        }

        private void btnAbandonarTarea_Click(object sender, EventArgs e)
        {
            if (lbxTareas.SelectedItem == null)
            {
                MessageBox.Show("Seleccione una tarea de la lista para abandonarla");
            }
            else
            {
                lbxTareas.Items.Remove(lbxTareas.SelectedItem);
                tareasAbandonadas++;
                lblTareasAbandonadas.Text = $"Tareas Abandonadas: {tareasAbandonadas}";
                lblTareasPendientes.Text = $"Tareas pendientes: {lbxTareas.Items.Count}";
            }
        }

        private void btnCompletarTarea_Click(object sender, EventArgs e)
        {
            if (lbxTareas.SelectedItem == null)
            {
                MessageBox.Show("Seleccione una tarea de la lista para completarla");
            }
            else
            {
                lbxTareas.Items.Remove(lbxTareas.SelectedItem);
                tareasCompletadas++;
                lblTareasCompletadas.Text = $"Tareas Completadas: {tareasCompletadas}";
                lblTareasPendientes.Text = $"Tareas pendientes: {lbxTareas.Items.Count}";
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }



        //////////////
        ///
        //TAB 2
        private void btnInsertar_Click(object sender, EventArgs e)
        {
            if (clbMeses.CheckedItems.Count == 0)
            {
                MessageBox.Show("Marque al menos un mes de la lista");
                return;
            }

            foreach (var mes in clbMeses.CheckedItems)
            {
                if (!lbxInsertados.Items.Contains(mes))
                {
                    lbxInsertados.Items.Add(mes);
                }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (lbxInsertados.SelectedItem != null)
            {
                lbxInsertados.Items.Remove(lbxInsertados.SelectedItem);
            }
            else
            {
                MessageBox.Show("Seleccione un elemento de la lista para eliminarlo");
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionTareasPendientes.Class;

namespace GestionTareasPendientes
{
    public partial class Form1 : Form
    {
        public List<Tarea> tareas = new List<Tarea>();
        public Form1()
        {
            InitializeComponent();

            // Usabilidad: permitir Enter para agregar tarea
            this.AcceptButton = btnAgregarTarea;
        }

        private void btnAgregarTarea_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtTarea.Text))
            {
                MessageBox.Show("Por favor, ingrese una tarea");
                return;
            }
            else
            {

                Tarea nuevaTarea = new Tarea(txtTarea.Text.Trim());
                tareas.Add(nuevaTarea);

                lstTareas.Items.Add(nuevaTarea.GetInfo());
                txtTarea.Clear();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnEliminarTarea_Click(object sender, EventArgs e)
        {
            if(lstTareas.SelectedIndex != -1)
            {
                int tareaSeleccionada = lstTareas.SelectedIndex;
                lstTareas.Items.RemoveAt(tareaSeleccionada);
                tareas.RemoveAt(tareaSeleccionada);
            }
            else
            {
                MessageBox.Show("Por favor, seleccione una tarea para eliminarla");
            }
        }

        private void btnLimpiarLista_Click(object sender, EventArgs e)
        {
            tareas.Clear();
            lstTareas.Items.Clear();
        }

        private void txtTarea_TextChanged(object sender, EventArgs e)
        {

        }

        private void lstTareas_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

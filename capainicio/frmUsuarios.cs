using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace capainicio
{
    public partial class frmUsuarios : Form
    {
        public frmUsuarios()
        {
            InitializeComponent();
        }

        private void frmUsuarios_Load(object sender, EventArgs e)
        {
            // Ocultamos el panel de registro al iniciar para mostrar solo la tabla
            pnlRegistro.Visible = false;
        }

        // Evento al presionar el botón "Agregar Estudiante +"
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            // Mostramos el panel de formulario y preparamos el foco en el DNI
            pnlRegistro.Visible = true;
            //LimpiarCampos();
            txtDNI.Focus();
        }

        // Lógica de escaneo del DNI
        private void txtDNI_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string textoEscaneado = txtDNI.Text.Trim();

                // Detectamos si proviene del escáner PDF417 por la presencia de '@'
                if (textoEscaneado.Contains("@"))
                {
                    string[] datosDNI = textoEscaneado.Split('@');

                    if (datosDNI.Length >= 5)
                    {
                        // Rellenado automático de inputs
                        txtApellido.Text = datosDNI[1]; // Apellido
                        txtNombre.Text = datosDNI[2];   // Nombre
                        txtDNI.Text = datosDNI[4];      // DNI limpio

                        // Enfocamos directamente la carrera para la carga manual
                        cboCarrera.Focus();
                    }
                    else
                    {
                        MessageBox.Show("El formato del código escaneado no es válido.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }

                e.SuppressKeyPress = true; // Quita el sonido "beep" del Enter
            }
        }

        // Botón para cancelar la carga
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            //LimpiarCampos();
            //pnlRegistro.Visible = false;
        }

        // Método auxiliar para resetear las cajas de texto
        //private void LimpiarCampos()
        //{
        //    txtDNI.Clear();
        //    txtNombre.Clear();
        //    txtApellido.Clear();
        //    txtCorreo.Clear();
        //    if (cboCarrera.Items.Count > 0) cboCarrera.SelectedIndex = 0;
        //    if (cboRol.Items.Count > 0) cboRol.SelectedIndex = 0;
        //}
    }
}
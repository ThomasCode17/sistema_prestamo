using System;
using System.Collections.Generic;
using System.Windows.Forms;
using capaentidad;
using capanegocio;

namespace capainicio
{
    public partial class frmPrestamos : Form
    {
        private usuarios usuarioLogueado;
        private personas alumnoSeleccionado = null;
        private CN_Persona objCN_Persona = new CN_Persona();
        private CN_Prestamo objCN_Prestamo = new CN_Prestamo();

        public frmPrestamos()
        {
            InitializeComponent();
        }

        public frmPrestamos(usuarios usuario)
        {
            InitializeComponent();
            this.usuarioLogueado = usuario;
        }

        private void frmPrestamos_Load(object sender, EventArgs e)
        {
            CargarRecursosDisponibles();

            if (cboEstadoFisico.Items.Count == 0)
            {
                cboEstadoFisico.Items.Add("Bueno");
                cboEstadoFisico.Items.Add("Regular");
                cboEstadoFisico.Items.Add("Dañado");
                cboEstadoFisico.SelectedIndex = 0;
            }
        }

        private void CargarRecursosDisponibles()
        {
            List<recursos> lista = objCN_Prestamo.ObtenerRecursosDisponibles();
            cboRecursos.DataSource = lista;
            cboRecursos.DisplayMember = "tipo";
            cboRecursos.ValueMember = "id_recurso";
        }

        private void btnBuscarAlumno_Click(object sender, EventArgs e)
        {
            string mensaje;
            alumnoSeleccionado = objCN_Persona.BuscarPorDni(txtDniAlumno.Text.Trim(), out mensaje);

            if (alumnoSeleccionado != null)
            {
                lblNombreAlumno.Text = $"{alumnoSeleccionado.nombre} {alumnoSeleccionado.apellido}";
                CargarHistorialAlumno(alumnoSeleccionado.id_persona);
            }
            else
            {
                LimpiarDatosAlumno();
                MessageBox.Show(mensaje, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (alumnoSeleccionado == null)
            {
                MessageBox.Show("Seleccione un alumno válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboRecursos.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un recurso disponible.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idUsuarioLogueado = usuarioLogueado != null ? usuarioLogueado.id_usuario : 1;

            prestamos nuevoPrestamo = new prestamos()
            {
                id_persona = alumnoSeleccionado.id_persona,
                id_recurso = Convert.ToInt32(cboRecursos.SelectedValue),
                id_usuario = idUsuarioLogueado,
                observaciones = txtObservaciones != null ? txtObservaciones.Text.Trim() : ""
            };

            string mensaje;
            if (objCN_Prestamo.RegistrarPrestamo(nuevoPrestamo, out mensaje))
            {
                MessageBox.Show("Préstamo registrado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarRecursosDisponibles();
                CargarHistorialAlumno(alumnoSeleccionado.id_persona);
            }
            else
            {
                MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegistrarDevolucion_Click(object sender, EventArgs e)
        {
            if (dgvHistorialAlumno.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un préstamo de la tabla para registrar la devolución.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 1. Validar existencia de la columna de estado / fecha de devolución
            if (dgvHistorialAlumno.Columns.Contains("fecha_devolucion") &&
                dgvHistorialAlumno.CurrentRow.Cells["fecha_devolucion"].Value != null &&
                !string.IsNullOrEmpty(dgvHistorialAlumno.CurrentRow.Cells["fecha_devolucion"].Value.ToString()))
            {
                MessageBox.Show("Este recurso ya fue devuelto anteriormente.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 2. Obtener el ID del préstamo
            if (!dgvHistorialAlumno.Columns.Contains("id_prestamo") || dgvHistorialAlumno.CurrentRow.Cells["id_prestamo"].Value == null)
            {
                MessageBox.Show("No se encontró el identificador del préstamo en la tabla.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int idPrestamo = Convert.ToInt32(dgvHistorialAlumno.CurrentRow.Cells["id_prestamo"].Value);
            string estadoFisico = cboEstadoFisico.SelectedItem != null ? cboEstadoFisico.SelectedItem.ToString() : "Bueno";

            // 3. Crear el objeto historial
            historial nuevaDevolucion = new historial()
            {
                id_prestamo = idPrestamo,
                estado_devolucion = estadoFisico,
                observaciones = txtObservaciones != null ? txtObservaciones.Text.Trim() : ""
            };

            string mensaje;
            bool resultado = new CN_Prestamo().RegistrarDevolucion(nuevaDevolucion, out mensaje);

            if (resultado)
            {
                MessageBox.Show("Devolución registrada con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarHistorialAlumno(alumnoSeleccionado.id_persona);
            }
            else
            {
                MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarHistorialAlumno(int idPersona)
        {
            List<prestamos> lista = new CN_Prestamo().ObtenerHistorialPorAlumno(idPersona);

            // Limpiar filas y columnas previas para evitar desajustes
            dgvHistorialAlumno.DataSource = null;
            dgvHistorialAlumno.Columns.Clear();
            dgvHistorialAlumno.Rows.Clear();

            // Crear las 4 columnas necesarias
            dgvHistorialAlumno.Columns.Add("id_prestamo", "ID Préstamo");
            dgvHistorialAlumno.Columns["id_prestamo"].Visible = false; // Oculto para uso interno

            dgvHistorialAlumno.Columns.Add("id_recurso", "Recurso / Código");
            dgvHistorialAlumno.Columns.Add("fecha_prestamo", "Fecha Préstamo");
            dgvHistorialAlumno.Columns.Add("fecha_devolucion", "Fecha Devolución");
            dgvHistorialAlumno.Columns.Add("estado", "Estado");

            // Llenar las filas determinando el estado legible
            foreach (var item in lista)
            {
                string estadoTexto = string.IsNullOrEmpty(item.fecha_devolucion) ? "Pendiente" : "Devuelto";
                string fechaDev = string.IsNullOrEmpty(item.fecha_devolucion) ? "-" : item.fecha_devolucion;

                dgvHistorialAlumno.Rows.Add(
                    item.id_prestamo,
                    item.id_recurso,
                    item.fecha_prestamo,
                    fechaDev,
                    estadoTexto
                );
            }
        }

        private void LimpiarDatosAlumno()
        {
            alumnoSeleccionado = null;
            lblNombreAlumno.Text = "---";
            dgvHistorialAlumno.Rows.Clear();
        }
    }
}
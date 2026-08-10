using System;
using System.Data;
using System.Windows.Forms;
using capanegocio;

namespace capainicio
{
    public partial class frmMaquinas : Form
    {
        private CN_Recursos objCN_Recursos = new CN_Recursos();

        public frmMaquinas()
        {
            InitializeComponent();
        }

        private void frmMaquinas_Load(object sender, EventArgs e)
        {
            CargarMaquinas();
        }

        private void CargarMaquinas()
        {
            try
            {
                dgvMaquinas.Rows.Clear();

                DataTable dt = objCN_Recursos.ObtenerRecursosPorTipo("computadora");

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        dgvMaquinas.Rows.Add(new object[] {
                    row["id_recurso"],
                    row["id_recurso"],       // Código / Inventario
                    row["tipo_recurso"],     // Categoría (Computadora)
                    row["tipo"],             // <--- Ahora sí lee 'Notebook', 'Netbook', etc.
                    row["estado"]            // Estado
                });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar máquinas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string textoBusqueda = txtBuscar.Text.Trim().ToLower();

            foreach (DataGridViewRow row in dgvMaquinas.Rows)
            {
                if (row.Cells["tipo"].Value != null)
                {
                    string valorTipo = row.Cells["tipo"].Value.ToString().ToLower();

                    // Muestra la fila si coincide con la búsqueda, de lo contrario la oculta
                    row.Visible = valorTipo.Contains(textoBusqueda);
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();

            // Muestra nuevamente todas las filas
            foreach (DataGridViewRow row in dgvMaquinas.Rows)
            {
                row.Visible = true;
            }
        }

        private void cboFiltroEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Lógica al cambiar el combo box
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            // Lógica para registrar una nueva máquina (solo Administrador)
            MessageBox.Show("Registrar nueva máquina", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
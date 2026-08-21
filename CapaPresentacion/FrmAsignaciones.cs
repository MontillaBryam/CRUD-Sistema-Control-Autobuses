using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaEntidad;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FrmAsignaciones : Form
    {
        private readonly AsignacionService _service = new AsignacionService();

        public FrmAsignaciones()
        {
            InitializeComponent();
            CargarCombos();
            CargarAsignaciones();
        }

        private void CargarCombos()
        {
            // Choferes:
            var choferes = _service.ChoferesDisponibles();
            choferes.Insert(0, new Chofer { Id = 0, Nombre = "Seleccione un chofer..." });
            cmbChofer.DataSource = choferes;
            cmbChofer.DisplayMember = "Nombre";
            cmbChofer.ValueMember = "Id";
            cmbChofer.SelectedIndex = 0;

            // Autobuses:
            var autobuses = _service.AutobusesDisponibles();
            autobuses.Insert(0, new Autobus { Id = 0, Placa = "Seleccione un autobús..." });
            cmbAutobus.DataSource = autobuses;
            cmbAutobus.DisplayMember = "Placa";
            cmbAutobus.ValueMember = "Id";
            cmbAutobus.SelectedIndex = 0;

            // Rutas:
            var rutas = _service.RutasDisponibles();
            rutas.Insert(0, new Ruta { Id = 0, Nombre = "Seleccione una ruta..." });
            cmbRuta.DataSource = rutas;
            cmbRuta.DisplayMember = "Nombre";
            cmbRuta.ValueMember = "Id";
            cmbRuta.SelectedIndex = 0;
        }

        private void CargarAsignaciones()
        {
            dgvAsignaciones.DataSource = _service.Listar();

            // Columnas ocultas:
            if (dgvAsignaciones.Columns["IdChofer"] != null)
                dgvAsignaciones.Columns["IdChofer"].Visible = false;

            if (dgvAsignaciones.Columns["IdAutobus"] != null)
                dgvAsignaciones.Columns["IdAutobus"].Visible = false;

            if (dgvAsignaciones.Columns["IdRuta"] != null)
                dgvAsignaciones.Columns["IdRuta"].Visible = false;
        }

        private void btnAsignar_Click(object sender, EventArgs e)
        {
            if ((int)cmbChofer.SelectedValue == 0 ||
                (int)cmbAutobus.SelectedValue == 0 ||
                (int)cmbRuta.SelectedValue == 0)
            {
                MessageBox.Show("Debe seleccionar un chofer, un autobús y una ruta válidos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var asignacion = new Asignacion
            {
                IdChofer = (int)cmbChofer.SelectedValue,
                IdAutobus = (int)cmbAutobus.SelectedValue,
                IdRuta = (int)cmbRuta.SelectedValue
            };
            _service.Insertar(asignacion);
            CargarCombos();
            CargarAsignaciones();
        }

        private void dgvAsignaciones_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Permite finalizar una asignación activa con doble clic:
            if (e.RowIndex >= 0)
            {
                var row = dgvAsignaciones.Rows[e.RowIndex];
                int id = Convert.ToInt32(row.Cells["Id"].Value);
                bool activa = Convert.ToBoolean(row.Cells["Activa"].Value);
                if (activa)
                {
                    _service.Finalizar(id);
                    CargarCombos();
                    CargarAsignaciones();
                }
            }
        }
    }
}
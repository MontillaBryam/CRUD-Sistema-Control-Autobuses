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
    public partial class FrmChoferes : Form
    {
        private readonly ChoferService _service = new ChoferService();
        private int? _idSeleccionado = null;

        public FrmChoferes()
        {
            InitializeComponent();
            dtpFechaNacimiento.MaxDate = DateTime.Today.AddYears(-18);
            CargarChoferes();
        }

        private void CargarChoferes()
        {
            dgvChoferes.DataSource = _service.Listar();
            Limpiar();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            var chofer = new Chofer
            {
                Nombre = txtNombre.Text.Trim(),
                Apellido = txtApellido.Text.Trim(),
                FechaNacimiento = dtpFechaNacimiento.Value.Date,
                Cedula = txtCedula.Text.Trim()
            };
            _service.Insertar(chofer);
            CargarChoferes();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == null) return;
            var chofer = new Chofer
            {
                Id = _idSeleccionado.Value,
                Nombre = txtNombre.Text.Trim(),
                Apellido = txtApellido.Text.Trim(),
                FechaNacimiento = dtpFechaNacimiento.Value.Date,
                Cedula = txtCedula.Text.Trim()
            };
            _service.Actualizar(chofer);
            CargarChoferes();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == null) return;
            _service.Eliminar(_idSeleccionado.Value);
            CargarChoferes();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void Limpiar()
        {
            txtNombre.Text = "";
            txtApellido.Text = "";
            txtCedula.Text = "";
            dtpFechaNacimiento.Value = dtpFechaNacimiento.MaxDate;
            _idSeleccionado = null;
        }

        private void dgvChoferes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvChoferes.Rows[e.RowIndex];
                _idSeleccionado = Convert.ToInt32(row.Cells["Id"].Value);
                txtNombre.Text = row.Cells["Nombre"].Value?.ToString();
                txtApellido.Text = row.Cells["Apellido"].Value?.ToString();
                txtCedula.Text = row.Cells["Cedula"].Value?.ToString();
                dtpFechaNacimiento.Value = Convert.ToDateTime(row.Cells["FechaNacimiento"].Value);
            }
        }

        private void txtCedula_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

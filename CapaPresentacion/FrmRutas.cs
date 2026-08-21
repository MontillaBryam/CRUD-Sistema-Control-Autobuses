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
    public partial class FrmRutas : Form
    {
        private readonly RutaService _service = new RutaService();
        private int? _idSeleccionado = null;

        public FrmRutas()
        {
            InitializeComponent();
            CargarRutas();
        }

        private void CargarRutas()
        {
            dgvRutas.DataSource = _service.Listar();
            Limpiar();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            var ruta = new Ruta
            {
                Nombre = txtNombreRuta.Text.Trim()
            };
            _service.Insertar(ruta);
            CargarRutas();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == null) return;
            var ruta = new Ruta
            {
                Id = _idSeleccionado.Value,
                Nombre = txtNombreRuta.Text.Trim()
            };
            _service.Actualizar(ruta);
            CargarRutas();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == null) return;
            _service.Eliminar(_idSeleccionado.Value);
            CargarRutas();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void Limpiar()
        {
            txtNombreRuta.Text = "";
            _idSeleccionado = null;
        }

        private void dgvRutas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvRutas.Rows[e.RowIndex];
                _idSeleccionado = Convert.ToInt32(row.Cells["Id"].Value);
                txtNombreRuta.Text = row.Cells["Nombre"].Value?.ToString();
            }
        }
    }
}

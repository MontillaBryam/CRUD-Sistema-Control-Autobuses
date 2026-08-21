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
    public partial class FrmAutobuses : Form
    {
        private readonly AutobusService _service = new AutobusService();
        private int? _idSeleccionado = null;

        public FrmAutobuses()
        {
            InitializeComponent();
            nudAnio.Maximum = DateTime.Now.Year;
            CargarAutobuses();
        }

        private void CargarAutobuses()
        {
            dgvAutobuses.DataSource = _service.Listar();
            Limpiar();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            var autobus = new Autobus
            {
                Marca = txtMarca.Text.Trim(),
                Modelo = txtModelo.Text.Trim(),
                Placa = txtPlaca.Text.Trim(),
                Color = txtColor.Text.Trim(),
                Anio = (int)nudAnio.Value
            };
            _service.Insertar(autobus);
            CargarAutobuses();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == null) return;
            var autobus = new Autobus
            {
                Id = _idSeleccionado.Value,
                Marca = txtMarca.Text.Trim(),
                Modelo = txtModelo.Text.Trim(),
                Placa = txtPlaca.Text.Trim(),
                Color = txtColor.Text.Trim(),
                Anio = (int)nudAnio.Value
            };
            _service.Actualizar(autobus);
            CargarAutobuses();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == null) return;
            _service.Eliminar(_idSeleccionado.Value);
            CargarAutobuses();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void Limpiar()
        {
            txtMarca.Text = "";
            txtModelo.Text = "";
            txtPlaca.Text = "";
            txtColor.Text = "";
            nudAnio.Value = nudAnio.Minimum;
            _idSeleccionado = null;
        }

        private void dgvAutobuses_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvAutobuses.Rows[e.RowIndex];
                _idSeleccionado = Convert.ToInt32(row.Cells["Id"].Value);
                txtMarca.Text = row.Cells["Marca"].Value?.ToString();
                txtModelo.Text = row.Cells["Modelo"].Value?.ToString();
                txtPlaca.Text = row.Cells["Placa"].Value?.ToString();
                txtColor.Text = row.Cells["Color"].Value?.ToString();
                nudAnio.Value = Convert.ToInt32(row.Cells["Anio"].Value);
            }
        }
    }
}

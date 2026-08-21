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

namespace CapaPresentacion
{
    public partial class FrmPrincipal : Form
    {
        private Usuario _usuario;

        public FrmPrincipal(Usuario usuario)
        {
            InitializeComponent();
            _usuario = usuario;
            lblUsuario.Text = $"Bienvenido, {_usuario.UsuarioNombre} ({_usuario.TipoUsuario})";
            ConfigurarPermisos();
        }

        private void ConfigurarPermisos()
        {
            if (_usuario.TipoUsuario == "Generico")
            {
                btnChoferes.Enabled = false;
                btnAutobuses.Enabled = false;
                btnRutas.Enabled = false;
                btnAsignaciones.Enabled = true;

                // Cambia el color de fondo y texto para los botones deshabilitados:
                btnChoferes.BackColor = Color.LightGray;
                btnChoferes.ForeColor = Color.DarkGray;
                btnAutobuses.BackColor = Color.LightGray;
                btnAutobuses.ForeColor = Color.DarkGray;
                btnRutas.BackColor = Color.LightGray;
                btnRutas.ForeColor = Color.DarkGray;
            }
            else if (_usuario.TipoUsuario == "Administrador")
            {
                btnChoferes.Enabled = true;
                btnAutobuses.Enabled = true;
                btnRutas.Enabled = true;
                btnAsignaciones.Enabled = true;

                // Restablece colores si es necesario:
                btnChoferes.BackColor = SystemColors.MenuHighlight;
                btnChoferes.ForeColor = Color.White;
                btnAutobuses.BackColor = SystemColors.MenuHighlight;
                btnAutobuses.ForeColor = Color.White;
                btnRutas.BackColor = SystemColors.MenuHighlight;
                btnRutas.ForeColor = Color.White;
            }
        }

        private void btnChoferes_Click(object sender, EventArgs e)
        {
            FrmChoferes frm = new FrmChoferes();
            frm.ShowDialog();
        }

        private void btnAutobuses_Click(object sender, EventArgs e)
        {
            FrmAutobuses frm = new FrmAutobuses();
            frm.ShowDialog();
        }

        private void btnRutas_Click(object sender, EventArgs e)
        {
            FrmRutas frm = new FrmRutas();
            frm.ShowDialog();
        }

        private void btnAsignaciones_Click(object sender, EventArgs e)
        {
            FrmAsignaciones frm = new FrmAsignaciones();
            frm.ShowDialog();
        }
    }
}

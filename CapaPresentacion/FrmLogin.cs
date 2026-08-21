using CapaEntidad;
using CapaNegocio;
using CapaPresentacion;

namespace SistemaDeControlDeAutobuses
{
    public partial class FrmLogin : Form
    {
        private readonly UsuarioService _usuarioService = new UsuarioService();

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string clave = txtClave.Text.Trim();

            Usuario user = _usuarioService.Autenticar(usuario, clave);

            if (user != null)
            {
                // Abrir el formulario principal y pasar el usuario autenticado
                FrmPrincipal frm = new FrmPrincipal(user);
                frm.Show();
                this.Hide();
            }
            else
            {
                lblMensaje.Text = "Usuario o clave incorrectos.";
            }
        }
    }
}

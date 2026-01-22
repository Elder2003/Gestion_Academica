using Gestion_Academica.Capa_Controlador;
using Gestion_Academica.Capa_Modelo;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Gestion_Academica.Capa_Vista
{
    public partial class Login : Form
    {

        C_Usuario controlador = new C_Usuario();
        public static M_Usuario UsuarioSesion;
        public Login()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
string ci = textBox1.Text.Trim();
    string clave = textBox2.Text.Trim();
    if (ci == "" || ci == "USUARIO" || clave == "" || clave == "CONTRASEÑA")
    {
        MessageBox.Show("Por favor, ingresa tus datos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
    }

            try
            {
                M_Usuario usuarioEncontrado = controlador.Login(ci, clave);

                if (usuarioEncontrado != null)
                {
                    UsuarioSesion = usuarioEncontrado;
                    BienvenidaSistema(usuarioEncontrado);
                }
                else
                {
                    MessageBox.Show("Contraseña incorrecta.\nVerifica que tu CI y Fecha de Nacimiento sean correctos.", "Error de Acceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión: " + ex.Message);
            }
        }

        private void BienvenidaSistema(M_Usuario usuario)
        {
            MessageBox.Show($"¡Bienvenido {usuario.Nombre}!\nRol: {usuario.Rol}", "Acceso Correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);

            
            MenuPrincipal menu = new MenuPrincipal();
            menu.Show();
            this.Hide();
        }

        private void Login_Load(object sender, EventArgs e) { }
    }
}
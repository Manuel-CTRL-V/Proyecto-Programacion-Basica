using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_final
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            //txt_Contrasena.PasswordChar = '*';
        }

        public string UsuarioLogeado;

        private void btn_Registrar_Click(object sender, EventArgs e)
        {
            Registro registro = new Registro();
            registro.ShowDialog();
        }

        public static void CargarDatos(DataGridView dgv, string nombreTabla)
        {
            using (SqlConnection conexion = AccesoDatos.MiConexion())
            {
                string query = $"SELECT * FROM {nombreTabla}";
                SqlDataAdapter adaptador = new SqlDataAdapter(query, conexion);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);

                dgv.DataSource = tabla;
            }
        }


        public static bool ValidarUsuario(string nombreUsuario, string contrasena)
        {
            bool encontrado = false;

            using (SqlConnection conexion = AccesoDatos.MiConexion())
            {
                string query = "SELECT COUNT(*) FROM Usuario WHERE Nombre = @Nombre AND Contrasena = @Contrasena";
                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@Nombre", nombreUsuario);
                cmd.Parameters.AddWithValue("@Contrasena", contrasena);

                int cantidad = (int)cmd.ExecuteScalar();
                encontrado = cantidad > 0;
            }
            return encontrado;
        }

        private void btn_IniciarSesion_Click(object sender, EventArgs e)
        {
            //if (ValidarUsuario(txt_usuario.Text, txt_Contrasena.Text))
            //{
            //    UsuarioLogeado = txt_usuario.Text;
            //}
            //else
            //{
            //    MessageBox.Show("Usuario o contraseña incorrecto. ¿Estás registrado?");
            //}

            RegistroJuegos registroJuegos = new RegistroJuegos();
            registroJuegos.ShowDialog();
            this.Close();
        }
    }
}

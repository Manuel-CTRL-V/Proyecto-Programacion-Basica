using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_final
{
    public class Usuario
    {
        private int idUsuario { get; set; }
        public string nombre;
        public string contrasena;
        public string correo;
        public string fechaNacimiento;
        public string sexo;
        public string direccion;
        public string telefono;

        public static int AgregarUsuarioConProc(Usuario usuario)
        {
            int succes;
            using (SqlConnection conexion = AccesoDatos.MiConexion())
            {
                SqlCommand cmd = new SqlCommand("InsertarUsuario", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdSexo", usuario.sexo);
                cmd.Parameters.AddWithValue("@Nombre", usuario.nombre);
                cmd.Parameters.AddWithValue("@Contrasena", usuario.contrasena);
                cmd.Parameters.AddWithValue("@FechaNacimiento", usuario.fechaNacimiento); 
                cmd.Parameters.AddWithValue("@Direccion", usuario.direccion);
                cmd.Parameters.AddWithValue("@Telefono", usuario.telefono);
                cmd.Parameters.AddWithValue("@Email", usuario.correo);


                succes = cmd.ExecuteNonQuery();
            }
            return succes;
        }

        public static bool EliminarUsuario(string nombre)
        {
            bool eliminado = false;

            using (SqlConnection conexion = AccesoDatos.MiConexion())
            {
                string query = "DELETE FROM Usuario WHERE Nombre = @Nombre";
                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@Nombre", nombre);

                int filasAfectadas = cmd.ExecuteNonQuery();
                eliminado = filasAfectadas > 0;
            }

            return eliminado;
        }

    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_final
{
    internal class Juego
    {
        public string titulo;
        public string publicador;
        public string categoria;
        public string descripcion;
        public string tamano;
        public string imagen;
        public int copiasDisponibles;
        public int precio;

        public static int AgregarJuegoConProc(Juego juego)
        {
            int succes;
            using (SqlConnection conexion = AccesoDatos.MiConexion())
            {
                SqlCommand cmd = new SqlCommand("InsertarJuego", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Titulo",juego.titulo);
                cmd.Parameters.AddWithValue("@Publicador", juego.publicador);
                cmd.Parameters.AddWithValue("@Categoria", juego.categoria);
                cmd.Parameters.AddWithValue("@Descripcion", juego.descripcion);
                cmd.Parameters.AddWithValue("@Tamano", juego.tamano);
                cmd.Parameters.AddWithValue("@Imagen", juego.imagen);
                cmd.Parameters.AddWithValue("@CopiasDisponibles", juego.copiasDisponibles);
                cmd.Parameters.AddWithValue("@Precio", juego.precio);

                succes = cmd.ExecuteNonQuery();
            }
            return succes;
        }

        public static bool EliminarJuego(string nombre)
        {
            bool eliminado = false;

            using (SqlConnection conexion = AccesoDatos.MiConexion())
            {
                string query = "DELETE FROM Juego WHERE Titulo = @Titulo";
                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@Titulo", nombre);

                int filasAfectadas = cmd.ExecuteNonQuery();
                eliminado = filasAfectadas > 0;
            }

            return eliminado;
        }
    }
}

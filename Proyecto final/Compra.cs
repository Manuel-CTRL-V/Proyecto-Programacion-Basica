using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_final
{
    internal class Compra
    {
        public string nombreJuego;
        public string clienteNombre;
        public string clienteEmail;
        public DateTime fechaAlquiler;
        public DateTime fechaDevolucion;
        public int cantidadJuego;
        public int precioJuego;
        public int totalPagar = 0;

        public static int AgregarCompraConProc(Compra compra)
        {
            int succes;
            using (SqlConnection conexion = AccesoDatos.MiConexion())
            {
                SqlCommand cmd = new SqlCommand("InsertarCompra", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@totalPagar", compra.totalPagar);
                cmd.Parameters.AddWithValue("@nombreJuego", compra.nombreJuego);
                cmd.Parameters.AddWithValue("@ClienteNombre", compra.clienteNombre);
                cmd.Parameters.AddWithValue("@ClienteEmail", compra.clienteEmail);
                cmd.Parameters.AddWithValue("@FechaDevolucion", compra.fechaDevolucion);
                cmd.Parameters.AddWithValue("@FechaAlquiler", compra.fechaAlquiler);

                succes = cmd.ExecuteNonQuery();
            }
            return succes;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_final
{
    public class AccesoDatos
    {
        public static SqlConnection MiConexion()
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-N5RVN34;Initial Catalog=RegistroJuegos;Integrated Security=True");

            conn.Open();
            return conn;
        }
    }
}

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
    public partial class ReporteAlquileres : Form
    {
        public ReporteAlquileres()
        {
            InitializeComponent();
            Form1.CargarDatos(dataGridView1, "Compra");
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                button1.Enabled = true;
            }
        }
        public static bool DevolverAlquiler(int id )
        {
            bool eliminado = false;

            using (SqlConnection conexion = AccesoDatos.MiConexion())
            {
                string query = "DELETE FROM Compra WHERE CompraID = @CompraID";
                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@CompraID", id);

                int filasAfectadas = cmd.ExecuteNonQuery();
                eliminado = filasAfectadas > 0;
            }

            return eliminado;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow filaSeleccionada = dataGridView1.SelectedRows[0];
                DevolverAlquiler(Convert.ToInt32(filaSeleccionada.Cells["CompraID"].Value));
                button1.Enabled = false;
                AlquilerJuegos.SumarCopias(filaSeleccionada.Cells["NombreJuego"].Value.ToString(), Convert.ToInt32(filaSeleccionada.Cells["cantidadJuego"].Value));
            }
            Form1.CargarDatos(dataGridView1, "Compra");
        }

        private void ReporteAlquileres_Activated(object sender, EventArgs e)
        {
        }
    }
}

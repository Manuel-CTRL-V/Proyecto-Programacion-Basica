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
    public partial class AlquilerJuegos : Form, IEnviarDatos, IEnviarDatosJuego
    {
        public AlquilerJuegos()
        {
            InitializeComponent();
            CargarTitulos();
            //Form1.CargarDatos(dataGridView2, "Compra");
            //txt_TotalPagar.Text = null;
        }

        List<Compra> listaDeCompras = new List<Compra>();
        public int idJuego;
        public int idUsuario;

        private void CargarTitulos()
        {
            string query = "SELECT DISTINCT Titulo FROM Juego";

            using (SqlConnection conexion = AccesoDatos.MiConexion())
            {
                SqlCommand cmd = new SqlCommand(query, conexion);
                SqlDataReader reader = cmd.ExecuteReader();

                //txt_Juego.Items.Clear();

                //while (reader.Read())
                //{
                //    txt_Juego.Items.Add(reader["Titulo"].ToString());
                //}

                reader.Close();
            }
        }

        public void RecibirDatosCliente(int id)
        {
            txt_IdCliente.Text = id.ToString();

        }

        public void RecibirDatosJuego(string titulo)
        {
            txt_TituloJuego.Text = titulo;
        }

        private void comboBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            MostrarImagenJuego(txt_TituloJuego.Text);
            MostrarPrecioJuego(txt_TituloJuego.Text);
            
        }
        private void txt_IdCliente_TextChanged(object sender, EventArgs e)
        {
            MostrarNombreCliente(txt_IdCliente.Text);
            MostrarCorreoCliente(txt_IdCliente.Text);
        }

        private void MostrarImagenJuego(string tituloJuego)
        {
            string query = "SELECT Imagen FROM Juego WHERE Titulo = @titulo";

            using (SqlConnection conexion = AccesoDatos.MiConexion())
            {
                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@titulo", tituloJuego);

                object resultado = cmd.ExecuteScalar();

                if (resultado != null && resultado != DBNull.Value)
                {
                    pictureBox1.ImageLocation = resultado.ToString();
                }
            }
        }

        public void MostrarPrecioJuego(string tituloJuego)
        {
            string query = "SELECT Precio FROM Juego WHERE Titulo = @titulo";

            using (SqlConnection conexion = AccesoDatos.MiConexion())
            {
                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@titulo", tituloJuego);

                object resultado = cmd.ExecuteScalar();

                if (resultado != null && resultado != DBNull.Value)
                {
                    txt_Precio.Text = resultado.ToString();
                }
            }
        }

        public void MostrarNombreCliente(string IdPersona)
        {
            string query = "SELECT Nombre FROM Usuario WHERE IdPersona = @IdPersona";

            using (SqlConnection conexion = AccesoDatos.MiConexion())
            {
                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@IdPersona", IdPersona);

                object resultado = cmd.ExecuteScalar();

                if (resultado != null && resultado != DBNull.Value)
                {
                    txt_NombreUsuario.Text = resultado.ToString();
                }
            }
        }

        private void MostrarCorreoCliente(string idCliente)
        {
            string query = "SELECT Email FROM Usuario WHERE IdPersona = @IdPersona";

            using (SqlConnection conexion = AccesoDatos.MiConexion())
            {
                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@IdPersona", idCliente);

                object resultado = cmd.ExecuteScalar();

                if (resultado != null && resultado != DBNull.Value)
                {
                    txt_CorreoUsuario.Text = resultado.ToString();
                }
            }
        }

        private void btn_Alquilar_Click(object sender, EventArgs e)
        {
            Compra compra = new Compra();

            int totalPagar = Convert.ToInt32(txt_Cantidad.Text) * Convert.ToInt32(txt_Precio.Text);

            //compra.totalPagar = compra.totalPagar == 0 ? totalPagar : Convert.ToInt32(txt_TotalPagar.Text) + compra.totalPagar;

            // necesito estos valores para la funcion de restar copias
            //compra.nombreJuego = txt_Juego.Text;
            compra.cantidadJuego = Convert.ToInt32(txt_Cantidad.Text);
            listaDeCompras.Add(compra);

            Compra.AgregarCompraConProc(compra);

            //txt_Juego.Text = null;
            txt_Cantidad.Text = null;
            txt_Precio.Text = null;
            pictureBox1.ImageLocation = null;

            

        }
        private void btn_Alquilar_Click_1(object sender, EventArgs e)
        {
            using (SqlConnection conexion = AccesoDatos.MiConexion())
            {
                foreach (DataGridViewRow row in dataGridView2.Rows)
                {
                    if (row.IsNewRow) continue;

                    if (RestarCopias(row.Cells["NombreJuego"].Value.ToString(), Convert.ToInt32(row.Cells["cantidadJuego"].Value)))
                    {
                        using (SqlCommand cmd = new SqlCommand("InsertarCompra", conexion))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.AddWithValue("@totalPagar", row.Cells["totalPagar"].Value);
                            cmd.Parameters.AddWithValue("@cantidadJuego", row.Cells["cantidadJuego"].Value);
                            cmd.Parameters.AddWithValue("@nombreJuego", row.Cells["NombreJuego"].Value);
                            cmd.Parameters.AddWithValue("@fechaDevolucion", row.Cells["fechaDevolucion"].Value);
                            cmd.Parameters.AddWithValue("@fechaAlquiler", row.Cells["fechaAlquiler"].Value);
                            cmd.Parameters.AddWithValue("@ClienteNombre", row.Cells["ClienteNombre"].Value);
                            cmd.Parameters.AddWithValue("@ClienteEmail", row.Cells["ClienteEmail"].Value);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }
            dataGridView2.Rows.Clear(); // limpiar la tabla para nuevos alquileres
        }

        private void button1_Click(object sender, EventArgs e) // botón de devolver
        {
            //txt_TituloJuego.Text = null;
            //txt_Cantidad.Text = null;
            //txt_Precio.Text = null;
            //pictureBox1.ImageLocation = null;
        }


        public bool RestarCopias(string nombreJuego, int cantidadJuego)
        {
            using (SqlConnection conexion = AccesoDatos.MiConexion())
            {
                bool ret = true;
                SqlCommand cmd = new SqlCommand("RestarCopiasDisponibles", conexion);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Titulo", nombreJuego/* nombre juego*/);
                cmd.Parameters.AddWithValue("@Cantidad", cantidadJuego/* nombre juego*/);

                try
                {
                    cmd.ExecuteNonQuery();

                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message);
                    ret = false; // hubo error
                }
                return ret;

            }
        }

        public static bool SumarCopias(string tituloJuego, int cantidadJuego)
        {
            using (SqlConnection conexion = AccesoDatos.MiConexion())
            {
                bool ret = true;

                SqlCommand cmd = new SqlCommand("SumarCopiasDisponibles", conexion);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Titulo", tituloJuego);
                cmd.Parameters.AddWithValue("@Cantidad", cantidadJuego);

                try
                {
                    cmd.ExecuteNonQuery();

                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message);
                    ret = false; // hubo error
                }

                return ret;
            }
        }

        private void btn_BuscarJuego_Click(object sender, EventArgs e)
        {
            BuscarJuego buscarJuego = new BuscarJuego(this);
            buscarJuego.ShowDialog();
        }

        private void btn_Agregar_Click(object sender, EventArgs e)
        {
            int totalPagar = Convert.ToInt32(txt_Cantidad.Text) * Convert.ToInt32(txt_Precio.Text);
            dataGridView2.Rows.Add(txt_TituloJuego.Text,Convert.ToInt32(txt_Cantidad.Text),txt_NombreUsuario.Text, txt_CorreoUsuario.Text, dateTimePicker1.Value, dateTimePicker2.Value, totalPagar);
            
            txt_TituloJuego.Clear();
            txt_Precio.Clear();
            txt_Cantidad.Clear();
            txt_NombreUsuario.Clear();
            txt_CorreoUsuario.Clear();
            txt_IdCliente.Clear();
            pictureBox1.ImageLocation = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            BuscarCliente buscarCliente = new BuscarCliente(this);
            buscarCliente.ShowDialog();
        }

        private void btn_Alquileres_Click(object sender, EventArgs e)
        {
            ReporteAlquileres reporteAlquileres = new ReporteAlquileres();
            reporteAlquileres.ShowDialog();
        }

        private void dataGridView2_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView2.SelectedRows.Count > 0)
            {
                btn_Eliminar.Enabled = true;
            }
            
        }

        private void btn_Eliminar_Click(object sender, EventArgs e)
        {
            DataGridViewRow filaSeleccionada2 = dataGridView2.SelectedRows[0];
            dataGridView2.Rows.Remove(filaSeleccionada2);

        }
    }
}

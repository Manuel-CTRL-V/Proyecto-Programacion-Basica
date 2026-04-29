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
    public partial class RegistroCategoria : Form
    {
        public RegistroCategoria()
        {
            InitializeComponent();
        }

        public static void InsertarCategoria(string nombreCategoria)
        {
            using (SqlConnection conexion = AccesoDatos.MiConexion())
            {
                string query = "INSERT INTO Categoria (Nombre) VALUES (@Nombre)";
                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@Nombre", nombreCategoria);
                cmd.ExecuteNonQuery();
            }
        }
        public static void CargarCategorias(ComboBox comboBoxCategorias)
        {
            comboBoxCategorias.Items.Clear();

            using (SqlConnection conexion = AccesoDatos.MiConexion())
            {
                string query = "SELECT Nombre FROM Categoria";
                SqlCommand cmd = new SqlCommand(query, conexion);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    comboBoxCategorias.Items.Add(reader["Nombre"].ToString());
                }
            }
        }


        private void btn_Agregar_Click(object sender, EventArgs e)
        {
            string nuevaCategoria = txt_Categoria.Text.Trim();
            if (!string.IsNullOrEmpty(nuevaCategoria))
            {
                InsertarCategoria(nuevaCategoria);
                txt_Categoria.Clear();
                MessageBox.Show("Categoria agregada correctamente");
            }
            else
            {
                MessageBox.Show("No se pudo agregar la categoría");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

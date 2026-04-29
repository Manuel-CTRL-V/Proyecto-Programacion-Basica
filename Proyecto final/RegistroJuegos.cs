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
    public partial class RegistroJuegos : Form
    {
        public RegistroJuegos()
        {
            InitializeComponent();
            RegistroCategoria.CargarCategorias(txt_Categoria);
            Form1.CargarDatos(dataGridView1, "Juego");
            dataGridView1.AllowUserToAddRows = false;
        }

       

        private void btn_Seleccionar_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Seleccionar imagen";
            openFileDialog.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.ImageLocation = openFileDialog.FileName;
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage; // Opcional: para ajustarla al tamaño del PictureBox
            }
        }

        private void btn_RegistrarJuego_Click(object sender, EventArgs e)
        {
            try
            {
                Juego juego = new Juego();
                juego.titulo = txt_TituloJuego.Text;
                juego.publicador = txt_Productores.Text;
                juego.categoria = txt_Categoria.Text;
                juego.tamano = txt_TamanoMB.Text;
                juego.descripcion = txt_Descripcion.Text;
                juego.imagen = pictureBox1.ImageLocation;
                juego.copiasDisponibles = Convert.ToInt32(txt_copiasDisponibles.Text);
                juego.precio = Convert.ToInt32(txt_Precio.Text);

                Juego.AgregarJuegoConProc(juego);
                Form1.CargarDatos(dataGridView1, "Juego");

                txt_TituloJuego.Clear();
                txt_Descripcion.Clear();
                txt_Productores.Clear();
                txt_TamanoMB.Clear();
                txt_copiasDisponibles.Clear();
                txt_Precio.Clear();
                pictureBox1.ImageLocation = "";
                txt_Categoria.Text = "";
                

                txt_TituloJuego.Enabled = true;
                btn_RegistrarJuego.Text = "REGISTRAR";

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Todos los espacios deben estar llenos (Incluido imagen). No puedes registrar juegos con el mismo nombre. Tamaño del juego y copias disponibles deben estar en números");
            }
        }

        private void btn_Categoria_Click(object sender, EventArgs e)
        {
            RegistroCategoria registroCategoria = new RegistroCategoria();
            registroCategoria.ShowDialog();
        }

        private void RegistroJuegos_Activated(object sender, EventArgs e)
        {
            RegistroCategoria.CargarCategorias(txt_Categoria);
            Form1.CargarDatos(dataGridView1, "Juego");
        }
        private void btn_Categoria_Click_1(object sender, EventArgs e)
        {
            RegistroCategoria registroCategoria = new RegistroCategoria();
            registroCategoria.ShowDialog();
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                btn_Eliminar.Enabled = true;
                btn_Modificar.Enabled = true;
            }
        }

        private void btn_Eliminar_Click(object sender, EventArgs e)
        {
            DataGridViewRow filaSeleccionada = dataGridView1.SelectedRows[0];
            Juego.EliminarJuego(filaSeleccionada.Cells["Titulo"].Value.ToString()); // Aquí le paso el nombre del juego a eliminar (el que está seleccionado ahora mismo)
            Form1.CargarDatos(dataGridView1, "Juego");

            txt_TituloJuego.Clear();
            txt_Descripcion.Clear();
            txt_Productores.Clear();
            txt_TamanoMB.Clear();
            txt_copiasDisponibles.Clear();
            txt_Precio.Clear();
            pictureBox1.ImageLocation = "";
            txt_Categoria.Text = "";
            txt_TituloJuego.Enabled = true;

            btn_RegistrarJuego.Text = "REGISTRAR";
        }

        private void btn_Modificar_Click(object sender, EventArgs e)
        {
            DataGridViewRow filaSeleccionada = dataGridView1.SelectedRows[0];

            txt_TituloJuego.Clear();
            txt_Descripcion.Clear();
            txt_Productores.Clear();
            txt_TamanoMB.Clear();
            txt_copiasDisponibles.Clear();
            pictureBox1.ImageLocation = "";
            txt_Categoria.Text = "";

            btn_RegistrarJuego.Text = "MODIFICAR";


            txt_TituloJuego.Text = filaSeleccionada.Cells["Titulo"].Value.ToString();
            txt_Descripcion.Text = filaSeleccionada.Cells["Descripcion"].Value.ToString();
            txt_Categoria.Text = filaSeleccionada.Cells["Categoria"].Value.ToString();
            txt_Productores.Text = filaSeleccionada.Cells["Publicador"].Value.ToString();
            txt_TamanoMB.Text = filaSeleccionada.Cells["Tamano"].Value.ToString();
            txt_copiasDisponibles.Text = filaSeleccionada.Cells["CopiasDisponibles"].Value.ToString();
            txt_Precio.Text = filaSeleccionada.Cells["Precio"].Value.ToString();
            pictureBox1.ImageLocation = filaSeleccionada.Cells["Imagen"].Value.ToString();

            txt_TituloJuego.Enabled = false;


        }

        private void btn_Limpiar_Click(object sender, EventArgs e)
        {
            txt_TituloJuego.Clear();
            txt_Descripcion.Clear();
            txt_Productores.Clear();
            txt_TamanoMB.Clear();
            txt_copiasDisponibles.Clear();
            txt_Precio.Clear();
            pictureBox1.ImageLocation = "";
            txt_Categoria.Text = "";
            txt_TituloJuego.Enabled = true;

            btn_RegistrarJuego.Text = "REGISTRAR";
            btn_Eliminar.Enabled = false;
            btn_Modificar.Enabled = false;
        }

        DataTable dataTable;

        private void txt_Filtro_TextChanged(object sender, EventArgs e)
        {
            if (txt_Filtro.Text != "")
            {
                string filtro = txt_Filtro.Text;

                var view = dataTable.AsDataView();

                view.RowFilter = $"Nombre LIKE '%{filtro}%'" +
                    $" OR Apellido LIKE '%{filtro}%'" +
                    $" OR Sexo LIKE '%{filtro}%'";

                dataGridView1.DataSource = view;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AlquilerJuegos alquilerJuegos = new AlquilerJuegos();
            alquilerJuegos.ShowDialog();
        }
    }
}

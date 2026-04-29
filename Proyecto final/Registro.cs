using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_final
{
    public partial class Registro : Form
    {
        public Registro()
        {
            InitializeComponent();
            Form1.CargarDatos(dataGridView1, "Usuario");
            dataGridView1.AllowUserToAddRows = false;
        }

        private void btn_Registrar_Click(object sender, EventArgs e)
        {
            Usuario usuario = new Usuario();
            usuario.nombre = txt_Nombre.Text;
            usuario.contrasena = txt_Contrasena.Text;
            usuario.direccion = txt_Direccion.Text;
            usuario.correo = txt_Correo.Text;
            usuario.fechaNacimiento = txt_FechaNacimiento.Text;
            usuario.sexo = txt_Sexo.Text;
            usuario.telefono = txt_Telefono.Text;

            Usuario.AgregarUsuarioConProc(usuario);
            Form1.CargarDatos(dataGridView1, "Usuario");
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                // Obtener el valor de la fila seleccionada
                DataGridViewRow filaSeleccionada = dataGridView1.SelectedRows[0];
                string id = filaSeleccionada.Cells["Nombre"].Value.ToString();

                // Confirmación antes de eliminar
                DialogResult resultado = MessageBox.Show(
                    "¿Deseas eliminar este usuario?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (resultado == DialogResult.Yes)
                {
                    if (Usuario.EliminarUsuario(id))
                    {
                        MessageBox.Show("Usuario eliminado correctamente.");
                        Form1.CargarDatos(dataGridView1, "Usuario"); // Refrescar tabla
                    }
                    else
                    {
                        MessageBox.Show("No se pudo eliminar el usuario.");
                    }
                }
            }
        }

    }
}

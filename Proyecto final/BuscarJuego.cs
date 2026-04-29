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
    public partial class BuscarJuego : Form
    {
        private readonly IEnviarDatosJuego receptor;
        public BuscarJuego(IEnviarDatosJuego receptor)
        {
            InitializeComponent();
            Form1.CargarDatos(dataGridView1, "Juego");
            this.receptor = receptor;
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow filaSeleccionada = dataGridView1.SelectedRows[0];

                string titulo = filaSeleccionada.Cells["Titulo"].Value.ToString();

                receptor.RecibirDatosJuego(titulo);
                this.Close();
            }
        }
    }
}

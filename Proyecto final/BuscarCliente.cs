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
    public partial class BuscarCliente : Form
    {
        private readonly IEnviarDatos receptor;
        public BuscarCliente(IEnviarDatos receptor)
        {
            InitializeComponent();
            Form1.CargarDatos(dataGridView1, "Usuario");
            this.receptor = receptor;
        }
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow filaSeleccionada = dataGridView1.SelectedRows[0];

                int IdPersona = Convert.ToInt32(filaSeleccionada.Cells["IdPersona"].Value);

                receptor.RecibirDatosCliente(IdPersona);
                this.Close();
            }
        }
    }
}

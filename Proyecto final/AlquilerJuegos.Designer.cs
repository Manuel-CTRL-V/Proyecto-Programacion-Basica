namespace Proyecto_final
{
    partial class AlquilerJuegos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txt_Cantidad = new System.Windows.Forms.TextBox();
            this.txt_Precio = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.NombreJuego = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cantidadJuego = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ClienteNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ClienteEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fechaAlquiler = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fechaDevolucion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TotalPagar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btn_Alquilar = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_BuscarJuego = new System.Windows.Forms.Button();
            this.txt_TituloJuego = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.button2 = new System.Windows.Forms.Button();
            this.txt_CorreoUsuario = new System.Windows.Forms.TextBox();
            this.txt_IdCliente = new System.Windows.Forms.TextBox();
            this.txt_NombreUsuario = new System.Windows.Forms.TextBox();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.label9 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.btn_Agregar = new System.Windows.Forms.Button();
            this.btn_Alquileres = new System.Windows.Forms.Button();
            this.btn_Eliminar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // txt_Cantidad
            // 
            this.txt_Cantidad.Location = new System.Drawing.Point(88, 55);
            this.txt_Cantidad.Name = "txt_Cantidad";
            this.txt_Cantidad.Size = new System.Drawing.Size(198, 26);
            this.txt_Cantidad.TabIndex = 3;
            // 
            // txt_Precio
            // 
            this.txt_Precio.Enabled = false;
            this.txt_Precio.Location = new System.Drawing.Point(88, 87);
            this.txt_Precio.Name = "txt_Precio";
            this.txt_Precio.Size = new System.Drawing.Size(198, 26);
            this.txt_Precio.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(28, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 20);
            this.label1.TabIndex = 5;
            this.label1.Text = "Juego";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 58);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 20);
            this.label2.TabIndex = 6;
            this.label2.Text = "Cantidad";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(29, 91);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 20);
            this.label3.TabIndex = 7;
            this.label3.Text = "Precio";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Location = new System.Drawing.Point(313, 19);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(239, 129);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            // 
            // dataGridView2
            // 
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.NombreJuego,
            this.cantidadJuego,
            this.ClienteNombre,
            this.ClienteEmail,
            this.fechaAlquiler,
            this.fechaDevolucion,
            this.TotalPagar});
            this.dataGridView2.Location = new System.Drawing.Point(24, 259);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 62;
            this.dataGridView2.RowTemplate.Height = 28;
            this.dataGridView2.Size = new System.Drawing.Size(986, 291);
            this.dataGridView2.TabIndex = 11;
            this.dataGridView2.SelectionChanged += new System.EventHandler(this.dataGridView2_SelectionChanged);
            // 
            // NombreJuego
            // 
            this.NombreJuego.HeaderText = "NombreJuego";
            this.NombreJuego.MinimumWidth = 8;
            this.NombreJuego.Name = "NombreJuego";
            this.NombreJuego.Width = 150;
            // 
            // cantidadJuego
            // 
            this.cantidadJuego.HeaderText = "cantidadJuego";
            this.cantidadJuego.MinimumWidth = 8;
            this.cantidadJuego.Name = "cantidadJuego";
            this.cantidadJuego.Width = 150;
            // 
            // ClienteNombre
            // 
            this.ClienteNombre.HeaderText = "ClienteNombre";
            this.ClienteNombre.MinimumWidth = 8;
            this.ClienteNombre.Name = "ClienteNombre";
            this.ClienteNombre.Width = 150;
            // 
            // ClienteEmail
            // 
            this.ClienteEmail.HeaderText = "ClienteEmail";
            this.ClienteEmail.MinimumWidth = 8;
            this.ClienteEmail.Name = "ClienteEmail";
            this.ClienteEmail.Width = 150;
            // 
            // fechaAlquiler
            // 
            this.fechaAlquiler.HeaderText = "fechaAlquiler";
            this.fechaAlquiler.MinimumWidth = 8;
            this.fechaAlquiler.Name = "fechaAlquiler";
            this.fechaAlquiler.Width = 150;
            // 
            // fechaDevolucion
            // 
            this.fechaDevolucion.HeaderText = "fechaDevolucion";
            this.fechaDevolucion.MinimumWidth = 8;
            this.fechaDevolucion.Name = "fechaDevolucion";
            this.fechaDevolucion.Width = 150;
            // 
            // TotalPagar
            // 
            this.TotalPagar.HeaderText = "TotalPagar";
            this.TotalPagar.MinimumWidth = 8;
            this.TotalPagar.Name = "TotalPagar";
            this.TotalPagar.Width = 150;
            // 
            // btn_Alquilar
            // 
            this.btn_Alquilar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Alquilar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Alquilar.Location = new System.Drawing.Point(902, 568);
            this.btn_Alquilar.Name = "btn_Alquilar";
            this.btn_Alquilar.Size = new System.Drawing.Size(102, 38);
            this.btn_Alquilar.TabIndex = 13;
            this.btn_Alquilar.Text = "Alquilar";
            this.btn_Alquilar.UseVisualStyleBackColor = true;
            this.btn_Alquilar.Click += new System.EventHandler(this.btn_Alquilar_Click_1);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(28, 128);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 20);
            this.label4.TabIndex = 18;
            this.label4.Text = "Fecha";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(88, 122);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(198, 26);
            this.dateTimePicker1.TabIndex = 19;
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.btn_BuscarJuego);
            this.panel1.Controls.Add(this.txt_TituloJuego);
            this.panel1.Controls.Add(this.dateTimePicker1);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.txt_Precio);
            this.panel1.Controls.Add(this.txt_Cantidad);
            this.panel1.Location = new System.Drawing.Point(18, 14);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(570, 173);
            this.panel1.TabIndex = 20;
            // 
            // btn_BuscarJuego
            // 
            this.btn_BuscarJuego.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_BuscarJuego.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_BuscarJuego.Location = new System.Drawing.Point(184, 12);
            this.btn_BuscarJuego.Name = "btn_BuscarJuego";
            this.btn_BuscarJuego.Size = new System.Drawing.Size(102, 40);
            this.btn_BuscarJuego.TabIndex = 22;
            this.btn_BuscarJuego.Text = "Buscar...";
            this.btn_BuscarJuego.UseVisualStyleBackColor = true;
            this.btn_BuscarJuego.Click += new System.EventHandler(this.btn_BuscarJuego_Click);
            // 
            // txt_TituloJuego
            // 
            this.txt_TituloJuego.Location = new System.Drawing.Point(88, 19);
            this.txt_TituloJuego.Name = "txt_TituloJuego";
            this.txt_TituloJuego.Size = new System.Drawing.Size(93, 26);
            this.txt_TituloJuego.TabIndex = 20;
            this.txt_TituloJuego.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.button2);
            this.panel2.Controls.Add(this.txt_CorreoUsuario);
            this.panel2.Controls.Add(this.txt_IdCliente);
            this.panel2.Controls.Add(this.txt_NombreUsuario);
            this.panel2.Controls.Add(this.dateTimePicker2);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Location = new System.Drawing.Point(594, 12);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(416, 173);
            this.panel2.TabIndex = 21;
            // 
            // button2
            // 
            this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(254, 9);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(102, 40);
            this.button2.TabIndex = 31;
            this.button2.Text = "Buscar...";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // txt_CorreoUsuario
            // 
            this.txt_CorreoUsuario.Enabled = false;
            this.txt_CorreoUsuario.Location = new System.Drawing.Point(155, 88);
            this.txt_CorreoUsuario.Name = "txt_CorreoUsuario";
            this.txt_CorreoUsuario.Size = new System.Drawing.Size(198, 26);
            this.txt_CorreoUsuario.TabIndex = 24;
            // 
            // txt_IdCliente
            // 
            this.txt_IdCliente.Location = new System.Drawing.Point(155, 16);
            this.txt_IdCliente.Name = "txt_IdCliente";
            this.txt_IdCliente.Size = new System.Drawing.Size(93, 26);
            this.txt_IdCliente.TabIndex = 30;
            this.txt_IdCliente.TextChanged += new System.EventHandler(this.txt_IdCliente_TextChanged);
            // 
            // txt_NombreUsuario
            // 
            this.txt_NombreUsuario.Enabled = false;
            this.txt_NombreUsuario.Location = new System.Drawing.Point(155, 52);
            this.txt_NombreUsuario.Name = "txt_NombreUsuario";
            this.txt_NombreUsuario.Size = new System.Drawing.Size(198, 26);
            this.txt_NombreUsuario.TabIndex = 23;
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.Location = new System.Drawing.Point(155, 124);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(198, 26);
            this.dateTimePicker2.TabIndex = 29;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(73, 19);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(76, 20);
            this.label9.TabIndex = 25;
            this.label9.Text = "Id Cliente";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(16, 130);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(133, 20);
            this.label6.TabIndex = 28;
            this.label6.Text = "Fecha devolución";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(84, 55);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(65, 20);
            this.label8.TabIndex = 26;
            this.label8.Text = "Nombre";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(92, 94);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(57, 20);
            this.label7.TabIndex = 27;
            this.label7.Text = "Correo";
            // 
            // btn_Agregar
            // 
            this.btn_Agregar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Agregar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Agregar.Location = new System.Drawing.Point(902, 215);
            this.btn_Agregar.Name = "btn_Agregar";
            this.btn_Agregar.Size = new System.Drawing.Size(102, 38);
            this.btn_Agregar.TabIndex = 22;
            this.btn_Agregar.Text = "Agregar";
            this.btn_Agregar.UseVisualStyleBackColor = true;
            this.btn_Agregar.Click += new System.EventHandler(this.btn_Agregar_Click);
            // 
            // btn_Alquileres
            // 
            this.btn_Alquileres.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Alquileres.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Alquileres.Location = new System.Drawing.Point(18, 215);
            this.btn_Alquileres.Name = "btn_Alquileres";
            this.btn_Alquileres.Size = new System.Drawing.Size(286, 38);
            this.btn_Alquileres.TabIndex = 23;
            this.btn_Alquileres.Text = "Reporte Alquileres...";
            this.btn_Alquileres.UseVisualStyleBackColor = true;
            this.btn_Alquileres.Click += new System.EventHandler(this.btn_Alquileres_Click);
            // 
            // btn_Eliminar
            // 
            this.btn_Eliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Eliminar.Enabled = false;
            this.btn_Eliminar.Location = new System.Drawing.Point(18, 568);
            this.btn_Eliminar.Name = "btn_Eliminar";
            this.btn_Eliminar.Size = new System.Drawing.Size(159, 38);
            this.btn_Eliminar.TabIndex = 24;
            this.btn_Eliminar.Text = "Eliminar";
            this.btn_Eliminar.UseVisualStyleBackColor = true;
            this.btn_Eliminar.Click += new System.EventHandler(this.btn_Eliminar_Click);
            // 
            // AlquilerJuegos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1017, 635);
            this.Controls.Add(this.btn_Eliminar);
            this.Controls.Add(this.btn_Alquileres);
            this.Controls.Add(this.btn_Agregar);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btn_Alquilar);
            this.Controls.Add(this.dataGridView2);
            this.Name = "AlquilerJuegos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AlquilerJuegos";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TextBox txt_Cantidad;
        private System.Windows.Forms.TextBox txt_Precio;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.Button btn_Alquilar;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btn_BuscarJuego;
        private System.Windows.Forms.TextBox txt_TituloJuego;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox txt_CorreoUsuario;
        private System.Windows.Forms.TextBox txt_IdCliente;
        private System.Windows.Forms.TextBox txt_NombreUsuario;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btn_Agregar;
        private System.Windows.Forms.Button btn_Alquileres;
        private System.Windows.Forms.Button btn_Eliminar;
        private System.Windows.Forms.DataGridViewTextBoxColumn NombreJuego;
        private System.Windows.Forms.DataGridViewTextBoxColumn cantidadJuego;
        private System.Windows.Forms.DataGridViewTextBoxColumn ClienteNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn ClienteEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn fechaAlquiler;
        private System.Windows.Forms.DataGridViewTextBoxColumn fechaDevolucion;
        private System.Windows.Forms.DataGridViewTextBoxColumn TotalPagar;
    }
}
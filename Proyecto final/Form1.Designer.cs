namespace Proyecto_final
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.btn_Registrate = new System.Windows.Forms.Button();
            this.btn_IniciarSesion = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btn_Registrate
            // 
            this.btn_Registrate.Location = new System.Drawing.Point(395, 318);
            this.btn_Registrate.Name = "btn_Registrate";
            this.btn_Registrate.Size = new System.Drawing.Size(198, 52);
            this.btn_Registrate.TabIndex = 6;
            this.btn_Registrate.Text = "REGISTRAR CLIENTE";
            this.btn_Registrate.UseVisualStyleBackColor = true;
            this.btn_Registrate.Click += new System.EventHandler(this.btn_Registrar_Click);
            // 
            // btn_IniciarSesion
            // 
            this.btn_IniciarSesion.Location = new System.Drawing.Point(395, 244);
            this.btn_IniciarSesion.Name = "btn_IniciarSesion";
            this.btn_IniciarSesion.Size = new System.Drawing.Size(198, 50);
            this.btn_IniciarSesion.TabIndex = 7;
            this.btn_IniciarSesion.Text = "INICIAR SESION";
            this.btn_IniciarSesion.UseVisualStyleBackColor = true;
            this.btn_IniciarSesion.Click += new System.EventHandler(this.btn_IniciarSesion_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1017, 635);
            this.Controls.Add(this.btn_IniciarSesion);
            this.Controls.Add(this.btn_Registrate);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Proyecto Final - Inicio de sesion";
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btn_Registrate;
        private System.Windows.Forms.Button btn_IniciarSesion;
    }
}


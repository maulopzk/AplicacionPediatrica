namespace AplicacionPediatrica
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
            this.contenedorInicio = new System.Windows.Forms.GroupBox();
            this.ePassword = new System.Windows.Forms.TextBox();
            this.eidUsuario = new System.Windows.Forms.TextBox();
            this.botonInicioSesion = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.contenedorInicio.SuspendLayout();
            this.SuspendLayout();
            // 
            // contenedorInicio
            // 
            this.contenedorInicio.BackColor = System.Drawing.Color.RoyalBlue;
            this.contenedorInicio.Controls.Add(this.ePassword);
            this.contenedorInicio.Controls.Add(this.eidUsuario);
            this.contenedorInicio.Controls.Add(this.botonInicioSesion);
            this.contenedorInicio.Controls.Add(this.label4);
            this.contenedorInicio.Controls.Add(this.label3);
            this.contenedorInicio.Controls.Add(this.label2);
            this.contenedorInicio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.contenedorInicio.Location = new System.Drawing.Point(705, 66);
            this.contenedorInicio.Margin = new System.Windows.Forms.Padding(4);
            this.contenedorInicio.Name = "contenedorInicio";
            this.contenedorInicio.Padding = new System.Windows.Forms.Padding(4);
            this.contenedorInicio.Size = new System.Drawing.Size(643, 841);
            this.contenedorInicio.TabIndex = 0;
            this.contenedorInicio.TabStop = false;
            this.contenedorInicio.Enter += new System.EventHandler(this.contenedorInicio_Enter);
            // 
            // ePassword
            // 
            this.ePassword.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ePassword.Location = new System.Drawing.Point(171, 388);
            this.ePassword.Multiline = true;
            this.ePassword.Name = "ePassword";
            this.ePassword.PasswordChar = '*';
            this.ePassword.Size = new System.Drawing.Size(286, 30);
            this.ePassword.TabIndex = 7;
            // 
            // eidUsuario
            // 
            this.eidUsuario.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.eidUsuario.Location = new System.Drawing.Point(172, 232);
            this.eidUsuario.Multiline = true;
            this.eidUsuario.Name = "eidUsuario";
            this.eidUsuario.Size = new System.Drawing.Size(285, 30);
            this.eidUsuario.TabIndex = 6;
            // 
            // botonInicioSesion
            // 
            this.botonInicioSesion.BackColor = System.Drawing.Color.DodgerBlue;
            this.botonInicioSesion.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.botonInicioSesion.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.botonInicioSesion.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.botonInicioSesion.Location = new System.Drawing.Point(167, 572);
            this.botonInicioSesion.Margin = new System.Windows.Forms.Padding(4);
            this.botonInicioSesion.Name = "botonInicioSesion";
            this.botonInicioSesion.Size = new System.Drawing.Size(311, 92);
            this.botonInicioSesion.TabIndex = 5;
            this.botonInicioSesion.Text = "Iniciar sesión";
            this.botonInicioSesion.UseVisualStyleBackColor = false;
            this.botonInicioSesion.Click += new System.EventHandler(this.botonInicioSesion_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label4.Location = new System.Drawing.Point(166, 348);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(137, 21);
            this.label4.TabIndex = 3;
            this.label4.Text = "CONTRASEÑA";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label3.Location = new System.Drawing.Point(168, 195);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(146, 21);
            this.label3.TabIndex = 1;
            this.label3.Text = "ID DE USUARIO";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label2.Location = new System.Drawing.Point(204, 57);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(227, 54);
            this.label2.TabIndex = 0;
            this.label2.Text = "ACCESO";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.ClientSize = new System.Drawing.Size(1924, 1040);
            this.Controls.Add(this.contenedorInicio);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.contenedorInicio.ResumeLayout(false);
            this.contenedorInicio.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox contenedorInicio;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button botonInicioSesion;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox ePassword;
        private System.Windows.Forms.TextBox eidUsuario;
    }
}


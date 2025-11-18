namespace AplicacionPediatrica
{
    partial class ventanaInformacion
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
            this.label1 = new System.Windows.Forms.Label();
            this.botonSi = new System.Windows.Forms.Button();
            this.botonNo = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(46, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 22);
            this.label1.TabIndex = 0;
            this.label1.Text = "label1";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // botonSi
            // 
            this.botonSi.Location = new System.Drawing.Point(92, 208);
            this.botonSi.Name = "botonSi";
            this.botonSi.Size = new System.Drawing.Size(94, 23);
            this.botonSi.TabIndex = 1;
            this.botonSi.Text = "ACEPTAR";
            this.botonSi.UseVisualStyleBackColor = true;
            this.botonSi.Click += new System.EventHandler(this.botonSi_Click);
            // 
            // botonNo
            // 
            this.botonNo.Location = new System.Drawing.Point(295, 208);
            this.botonNo.Name = "botonNo";
            this.botonNo.Size = new System.Drawing.Size(102, 23);
            this.botonNo.TabIndex = 2;
            this.botonNo.Text = "CANCELAR";
            this.botonNo.UseVisualStyleBackColor = true;
            this.botonNo.Click += new System.EventHandler(this.botonNo_Click);
            // 
            // ventanaInformacion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(515, 264);
            this.Controls.Add(this.botonNo);
            this.Controls.Add(this.botonSi);
            this.Controls.Add(this.label1);
            this.Name = "ventanaInformacion";
            this.Text = "ventanaInformacion";
            this.Load += new System.EventHandler(this.ventanaInformacion_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button botonSi;
        private System.Windows.Forms.Button botonNo;
    }
}
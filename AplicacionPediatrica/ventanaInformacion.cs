using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AplicacionPediatrica
{
    public partial class ventanaInformacion : Form
    {
        //atributo

        private string cadenaInformacion;
        public ventanaInformacion(string cadenaInformacion, Color backColor)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Sobre el registro del paciente";
            this.cadenaInformacion = cadenaInformacion;
            this.BackColor = backColor;
            this.MaximizeBox = false;
        }


        private void ventanaInformacion_Load(object sender, EventArgs e)
        {
            label1.Text = cadenaInformacion;
        }

        internal void modificarEtiqueta(string nuevaInfo,int clave)
        {
            // Método opcional para actualizar el texto dinámicamente
            if (clave == 1)
            {
                cadenaInformacion = nuevaInfo;
                label1.Text = cadenaInformacion;
                this.Show(); // Mostrar después de actualizar
            }
            else if (clave == 2)
            {
                cadenaInformacion = nuevaInfo;
                label1.Text = cadenaInformacion;
                this.Show();
                botonNo.Visible = false;
                botonSi.Visible = false;
            }
                
        }

        private void botonSi_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Yes;
            this.Close();

        }

        private void botonNo_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.No;
            this.Close();

        }
    }
}

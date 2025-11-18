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
    
    public partial class Form1 : Form
    {

        //crear el objeto que voy a instanciar
        private readonly ConexionBd conexion;

        public Form1()
        {
            InitializeComponent();
            this.Text = "";

            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void contenedorInicio_Enter(object sender, EventArgs e) //groupbox
        {

        }

        private void botonInicioSesion_Click(object sender, EventArgs e)
        {
            string idUsuario = eidUsuario.Text.Trim();
            string passwordUser = ePassword.Text.Trim();
            bool user = string.IsNullOrEmpty(idUsuario);
            bool pass = string.IsNullOrEmpty(passwordUser);

            if (user && pass)
            {
                MessageBox.Show("Ingrese su usuario y contraseña para iniciar sesión");
            }
            else
            {
                if (user)
                {
                    MessageBox.Show("Ingrese su usuario");
                }
                else if (pass)
                {
                    MessageBox.Show("Ingrese su contraseña");
                }
                else
                {
                    //validacion con el usuario y contrasenia de la base de datos
                    try {
                        int contra = int.Parse(passwordUser);
                        int rol = int.Parse(idUsuario);
                        

                        //dependiendo el  rol
                        switch (rol)
                        {
                            case 1:
                                pediatra ventana1 = new pediatra();
                                ventana1.Show();
                                this.Hide();
                                break;
                            case 2:
                                VentanaRecepcion ventana2 = new VentanaRecepcion();
                                ventana2.Show();
                                this.Hide();
                                break;
                            default:
                                MessageBox.Show("Error al iniciar sesion");
                                break;

                        }

                        

                    }
                    catch(FormatException)
                    {
                        MessageBox.Show("Ingrese un formato valido. Se esperan valores numericos enteros");
                    }
                }
            } 
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AplicacionPediatrica
{
    class Validacion
    {
        public static bool cadenaVacia(string cadena){
            if (string.IsNullOrEmpty(cadena))
            {
                MessageBox.Show("Por favor ingrese el nombre o apellidos del paciente","Advertencia");
                return true;
            }
            else
            {
                //MessageBox.Show($"La cadena es {cadena}", "Advertencia");
                return false;
            }
        }

        public static bool verificarGrid(DataGridView tabla,string mensaje)
        {
            bool estaVacio = tabla.Rows.Cast<DataGridViewRow>().All(row => row.IsNewRow || row.Cells.Cast<DataGridViewCell>().All(cell => string.IsNullOrWhiteSpace(Convert.ToString(cell.Value))));

            if (estaVacio)
            {
                MessageBox.Show(mensaje);
                return true;
            }
            else
            {
                return false;
            }
        }

        public static bool vEConsultas(TextBox e1,TextBox e2, TextBox e3, TextBox e4,TextBox e5)
        {

            bool entradas = string.IsNullOrEmpty(e1.Text) || string.IsNullOrEmpty(e2.Text) || string.IsNullOrEmpty(e3.Text) ||
                            string.IsNullOrEmpty(e4.Text) || string.IsNullOrEmpty(e5.Text);

            return entradas;

        }
    }
}

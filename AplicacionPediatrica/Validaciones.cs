

using System.Windows.Forms;

namespace AplicacionPediatrica
{
    class Validaciones
    {        
        public static bool ValidarCadena(string cadena_validacion)
        {

            if (string.IsNullOrEmpty(cadena_validacion))
            {
                MessageBox.Show("Por favor, ingrese la informacion requerida");
                return false;
            }
            else {
                return true;
            }
        }  
    }
}

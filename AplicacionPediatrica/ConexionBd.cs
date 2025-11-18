using MySql.Data.MySqlClient;


namespace AplicacionPediatrica
{
    public class ConexionBd
    {

        //atributo string 
        private const string cadenaConexion = "Server=localhost;Port=3306;Database=Pedriatico;Uid=root;Pwd=3844"; //Server, Port, Database,Uid,Pwd
       
        //metodos de clase
        
        public MySqlConnection obtenerConexion()
        {
            return new MySqlConnection(cadenaConexion);
        }

    }
}

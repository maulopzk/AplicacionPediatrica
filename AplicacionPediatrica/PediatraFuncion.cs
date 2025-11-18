using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AplicacionPediatrica
{
    internal class PediatraFuncion
    {
        //atributos de la clase
        ConexionBd conexion;

        public PediatraFuncion (ConexionBd conexion)
        {
            this.conexion = conexion;
        }


        //metodos de la clase

        public void consultaPaciente(int idCita,string f, string d,string t,string o,decimal peso, decimal talla)
        {
            string query = @"INSERT INTO consultas(id_cita, fecha_consulta, diagnostico, tratamiento, observaciones, peso_kg, talla_cm)
                                   VALUES (@id_cita, @fecha_consulta, @diagnostico, @tratamiento, @observaciones, @peso, @talla);";

            using (MySqlConnection conn = conexion.obtenerConexion())
            using (var cmd = new MySqlCommand(query,conn))
            {
                conn.Open();
                cmd.Parameters.AddWithValue("@id_cita", idCita);
                cmd.Parameters.AddWithValue("@fecha_consulta", f);
                cmd.Parameters.AddWithValue("@diagnostico", d);
                cmd.Parameters.AddWithValue("@tratamiento", t);
                cmd.Parameters.AddWithValue("@observaciones", o);
                cmd.Parameters.AddWithValue("@peso", peso);
                cmd.Parameters.AddWithValue("@talla", talla);

                cmd.ExecuteNonQuery();

            }
        }

        public void historialMedico()
        {

        }

        public void registroPagos()
        {

        }



    }
}

using MySql.Data.MySqlClient;
using MySql.Data.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AplicacionPediatrica
{
    public  class Citas
    {
        private ConexionBd conexion;

        public Citas(ConexionBd conexion)
        {
            this.conexion = conexion;
        }

        public void citaCompletada(int idCita)
        {

            string query = @"update citas 
                             set estado_cita = 'Completada' 
                             where id_cita = @idCita;";
            using (MySqlConnection conn = conexion.obtenerConexion())
            using (var cmd = new MySqlCommand(query, conn))
            {
                conn.Open();
                cmd.Parameters.AddWithValue("@idCita",idCita);
                cmd.ExecuteNonQuery();
            }
        }
    }
}

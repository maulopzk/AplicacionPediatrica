using MySql.Data.MySqlClient;
using Mysqlx.Cursor;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace AplicacionPediatrica
{
    class Recepcion
    {
        //atributo
        private ConexionBd conexion;

        //metodo constructor
        public Recepcion(ConexionBd conexion)
        {
            this.conexion = conexion;
        }

        //metodo de la clase
       
        /*===metodos de registro ==== */

        //registro de pacientes
        public void registrarPaciente(string name,string paterno, string materno, DateTime fecha,string alergias,string datos)
        {
            //creamos string query
            string query = @"insert into pacientes(nombre,paterno,
                             materno,fecha_nacimiento,alergias,datos_contacto_tutor)
                             values
                             (@nombre,@paterno,@materno,@fecha_nacimiento,@alergias,@datos_contacto_tutor);
                            ";
            //using mysqlconnection
            using (MySqlConnection conn = conexion.obtenerConexion())
            //using mysqlcommand
            using (var cmd = new MySqlCommand(query, conn))
            {
                conn.Open();
                cmd.Parameters.AddWithValue("@nombre",name);
                cmd.Parameters.AddWithValue("@paterno",paterno);
                cmd.Parameters.AddWithValue("@materno",materno);
                cmd.Parameters.AddWithValue("@fecha_nacimiento",fecha);
                cmd.Parameters.AddWithValue("@alergias",alergias);
                cmd.Parameters.AddWithValue("@datos_contacto_tutor",datos);

                cmd.ExecuteNonQuery();
            }
        }

        public void registroCitas(int idPaciente,int idUser,string fechaCita,string motivo,string estado,string hora) //idCita,idPaciente,idUsuario,fechaHora,motivo,estadocita
        {
            //creamos string query
            string query = @"insert into citas(id_paciente,
                 id_usuario,fecha,motivo,estado_cita,hora)
                 values
                 (@id_paciente,@id_usuario,@fecha,@motivo,@estado_cita,@hora);
                ";
            //using mysqlconnection
            using (MySqlConnection conn = conexion.obtenerConexion())
            //using mysqlcommand
            using (var cmd = new MySqlCommand(query, conn))
            {
                conn.Open();
                
                cmd.Parameters.AddWithValue("@id_paciente", idPaciente);
                cmd.Parameters.AddWithValue("@id_usuario", idUser);
                cmd.Parameters.AddWithValue("@fecha", fechaCita);
                cmd.Parameters.AddWithValue("@motivo", motivo);
                cmd.Parameters.AddWithValue("@estado_cita", estado);
                cmd.Parameters.AddWithValue("@hora",hora);

                cmd.ExecuteNonQuery();
            }

        }

        public void reprogramarCita(int idPaciente,string fechaCita, string hora)
        {
            string query = @"update citas
                             set fecha = @fechaCita,hora = @hora
                             where id_paciente = @idPaciente;";

            //crear using
            using (MySqlConnection conn = conexion.obtenerConexion())
            using (var cmd = new MySqlCommand(query, conn))
            {
                conn.Open();
                cmd.Parameters.AddWithValue("@idPaciente", idPaciente);
                cmd.Parameters.AddWithValue("@fechaCita",fechaCita);
                cmd.Parameters.AddWithValue("@hora", hora);

                cmd.ExecuteNonQuery();
            }

        }

        public void modificarEstadoCita(int idPaciente,string estadoCita)
        {   //solo se modifica el estado de la cita

            string query = @"update citas
                             set estado_cita = @estadoCita
                             where id_paciente = @idPaciente";

            //usings
            using (MySqlConnection conn = conexion.obtenerConexion())
            using (var cmd = new MySqlCommand(query,conn) ) {

                conn.Open();
                cmd.Parameters.AddWithValue("@estadoCita",estadoCita);
                cmd.Parameters.AddWithValue("@idPaciente", idPaciente);

                cmd.ExecuteNonQuery();
            }

        }
    }
}

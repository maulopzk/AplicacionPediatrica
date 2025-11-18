using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AplicacionPediatrica
{
    internal class BusquedaPaciente
    {
        //atributos
        private ConexionBd Conexion;
        //string nombreApellido;
        
        //constructor

        public BusquedaPaciente(ConexionBd Conexion)
        {
            this.Conexion = Conexion;
        }


        //metodos de clase



        public DataTable obtenerRegistros(string nombreApellido)
        {

            if (string.IsNullOrEmpty(nombreApellido))
            {
                string query = @"SELECT 
                        id_paciente AS ID,
                        nombre AS Nombre, 
                        paterno AS `Apellido Paterno`, 
                        materno AS `Apellido Materno`, 
                        fecha_nacimiento AS `Fecha de nacimiento`,
                        datos_contacto_tutor AS `Datos del tutor`
                     FROM pacientes";
                //crear usings
                using (MySqlConnection conn = Conexion.obtenerConexion())
                using (MySqlDataAdapter cmd = new MySqlDataAdapter(query, conn))
                {
                    DataTable tabla = new DataTable();
                    cmd.Fill(tabla);
                    return tabla;
                }
            }
            else {
                string query = @"SELECT
                        id_paciente AS id,
                        nombre AS Nombre, 
                        paterno AS `Apellido Paterno`, 
                        materno AS `Apellido Materno`, 
                        fecha_nacimiento AS `Fecha de nacimiento`,
                        datos_contacto_tutor AS `Datos del tutor`
                     FROM pacientes
                     WHERE nombre LIKE @nombrePattern
                     OR paterno LIKE @nombrePattern
                     OR materno LIKE @nombrePattern";


                using (MySqlConnection conn = Conexion.obtenerConexion())
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                {
                    cmd.Parameters.AddWithValue("@nombrePattern", "%" + nombreApellido + "%");

                    DataTable tabla = new DataTable();
                    adapter.Fill(tabla);
                    return tabla;
                }
            }    
        }//llave de finalizacion del metodo

        public DataTable obtenerRegistroCitas() //retorna todos los registros de las citas
        {
            //obtener todos los registros de las citas
            string query = @"select p.id_paciente as ID,p.nombre as Nombre,p.paterno as Paterno,p.materno as Materno,c.fecha as Fecha,c.hora as Hora
                             ,c.estado_cita as Estatus
                             from pacientes p,citas c
                             where c.estado_cita = 'programada' and p.id_paciente = c.id_paciente
                             order by c.fecha asc;";

            using (MySqlConnection conn = Conexion.obtenerConexion())
            using (MySqlDataAdapter cmd = new MySqlDataAdapter(query, conn))
                {
                    DataTable tabla = new DataTable();
                    cmd.Fill(tabla);
                    return tabla;
                }

        }//llave de finalizacion del metodo

        //obtener el registro de una cita de forma individual por nombre/apellidos
        public DataTable obtenerRegistroCitaIndividual(string nombreApellido)
        {
            string query = @"SELECT p.id_paciente AS ID, 
                        p.nombre AS Nombre, 
                        p.paterno AS Paterno, 
                        p.materno AS Materno, 
                        c.fecha AS Fecha, 
                        c.hora AS Hora, 
                        c.estado_cita AS Estatus
                 FROM pacientes p, citas c
                 WHERE c.estado_cita = 'programada' 
                   AND p.id_paciente = c.id_paciente
                   AND (p.nombre LIKE @nombreApellido 
                        OR p.paterno LIKE @nombreApellido 
                        OR p.materno LIKE @nombreApellido)
                 ORDER BY c.fecha ASC;";

            using (MySqlConnection conn = Conexion.obtenerConexion())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
            {
                conn.Open();
                cmd.Parameters.AddWithValue("@nombreApellido", "%" + nombreApellido + "%");

                cmd.ExecuteNonQuery();
                DataTable tabla = new DataTable();
                adapter.Fill(tabla);

                return tabla;
            }
        }

        public DataTable obtenerRegistroCitaFecha(string fecha)
        {
      
            string query = @"select p.id_paciente as ID,c.id_cita,p.nombre as Nombre,
                            p.paterno as Paterno,p.materno as Materno,
                            c.fecha as Fecha,c.hora as Hora,
                            c.estado_cita as Estatus
                            from pacientes p,citas c
                            where c.estado_cita = 'programada' and p.id_paciente = c.id_paciente 
                            and c.fecha = @fecha
                            order by c.fecha asc;";

            using (MySqlConnection conn = Conexion.obtenerConexion())
            using (var cmd = new MySqlCommand(query, conn))
            {
                //ejecutar el comando
                cmd.Parameters.AddWithValue("@fecha",fecha);

                using (var adapter = new MySqlDataAdapter(cmd))
                {
                    DataTable tabla = new DataTable();
                    adapter.Fill(tabla);
                    return tabla;
                }
            }
        }

        public DataTable obtenerRegistroFechaIndividual(string nombre,string fecha)
        {
            string query = @"select p.id_paciente as ID, c.id_cita,p.nombre as Nombre,
                            p.paterno as Paterno,p.materno as Materno,
                            c.fecha as Fecha,c.hora as Hora,
                            c.estado_cita as Estatus
                            from pacientes p,citas c
                            where c.estado_cita = 'programada' and p.id_paciente = c.id_paciente
                            and p.nombre = @nombre and c.fecha = @fecha;";

            using (MySqlConnection conn = Conexion.obtenerConexion())
            using (var cmd = new MySqlCommand(query, conn))
            {
                //ejecutar el comando
                cmd.Parameters.AddWithValue("@fecha", fecha);
                cmd.Parameters.AddWithValue("@nombre", nombre);

                using (var adapter = new MySqlDataAdapter(cmd))
                {
                    DataTable tabla = new DataTable();
                    adapter.Fill(tabla);
                    return tabla;
                }
            }
        }

    }
}

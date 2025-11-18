using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AplicacionPediatrica
{
    public partial class pediatra : Form
    {

        //atributos de la clase
        private Recepcion registro;
        private BusquedaPaciente busqueda;
        private ConexionBd conexion;
        private PediatraFuncion pediatrico;
        public pediatra()
        {
            //inicalizacion de componentes
            InitializeComponent();
            this.Text = "";
            conexion = new ConexionBd();
            registro = new Recepcion(conexion);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            ocultarPaneles(false,false,false,false,false,false,false,false);
            //panel4.Visible = false;
        }

        //ocultar paneles especificos
        private void ocultarPaneles(bool p1,bool p2, bool p3, bool p4, bool p5, bool p6, bool p7,bool p8)
        {
            panel1.Visible = p1;
            panel2.Visible = p2;
            panel3.Visible = p3;
            panel4.Visible = p4;
            panel5.Visible = p5;
            panel6.Visible = p6;
        }
      
        private void pediatra_Load(object sender, EventArgs e)
        {

        }
        
        //boton para ir al panel "Consultar citas"
        private void botonConsultarCita_Click(object sender, EventArgs e)
        {
            ocultarPaneles(false,false,false,false,false,true,false,false);
            verCitasRegistradas2();

        }

        //boton para ir al panel "Consulta"
        private void botonConsultaPaciente_Click(object sender, EventArgs e)
        {
            ocultarPaneles(false, false, true, false, false, false,false,false);
            dateP3.Enabled = false;
            dateP3.Visible = false;
            string fecha = dateP3.Value.ToString("dddd, dd MMMM yyyy");
            labelFecha.Text = fecha;
            bool condicion = gridP3.DataSource == null || gridP3.Rows.Count == 0;
            verPorFecha(gridP3, dateP3);
        }
        //boton para ir al panel registar paciente
        private void botonRegistroPaciente_Click(object sender, EventArgs e)
        {
            opcionesRegistro();

        }
        //boton para ir al panel "Lista pacientes"
        private void botonListaPacientes_Click(object sender, EventArgs e)
        {
            ocultarPaneles(false, true, false, false, false, false, false,false);
            busqueda = new BusquedaPaciente(conexion);
            gridP2.DataSource = busqueda.obtenerRegistros("");

        }
        //boton para ir al panel "Registrar cita"

        //metodo para ir al panel "Registrar cita"
        public void panelRegistrarCita()
        {
            ocultarPaneles(false, false, false, true, false, false, false, false);
            verTodosPacientes(gridP4);
            dateHoraP4.Format = DateTimePickerFormat.Time;
            dateHoraP4.ShowUpDown = true;
        }
        private void botonRegistroCita_Click(object sender, EventArgs e)
        {
            panelRegistrarCita();

        }

        //boton que cierra la sesion actual
        private void botonCerrarSesion_Click(object sender, EventArgs e)
        {
            ConexionBd conexion1 = new ConexionBd();
            Form1 ventanaSesion = new Form1();
            ventanaSesion.Show();
            this.Hide();
        }
        //boton para ir al panel "Registro pagos"
        private void botonRegistroPagos_Click(object sender, EventArgs e)
        {

        }
        //boton para ir al panel "Reporte ingresos"
        private void botonReporteIngresos_Click(object sender, EventArgs e)
        {
            
        }

        //metodos del panel 1
        private void limpiarEntradas()
        {
            e1P1.Clear();
            e2P1.Clear();
            e3P1.Clear();
            e4P1.Clear();
            e5P1.Clear();
        }
        
        private void opcionesRegistro()
        {
            ocultarPaneles(true,false,false,false,false,false,false,false);
        }
        private void registroDatos()
        {

            //Leer entradas
            string nombre = e1P1.Text.Trim();
            string paterno = e2P1.Text.Trim();
            string materno = e3P1.Text.Trim();
            DateTime fechaNacimiento = dateP1.Value;
            string alergias = e4P1.Text.Trim();
            string datosContacto = e5P1.Text.Trim();

            //validar entradas vacias

            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(paterno)
             || string.IsNullOrEmpty(materno)) {
                MessageBox.Show("Por favor, completa todos los campos obligatorios.");
            }
            else
            {
                if (string.IsNullOrEmpty(alergias)) { alergias = "Sin especificar"; }
                if (string.IsNullOrEmpty(datosContacto)) { datosContacto = "Sin especificar"; }

                string cadenaInformacion =  "¿Desea registrar la información?:\n" +
                                            "Nombre(s): " + nombre + "\n" +
                                            "Apellido paterno: " + paterno + "\n" +
                                            "Apellido materno: " + materno + "\n" +
                                            "Alergias: " + alergias + "\n" +
                                            "Datos de contacto del tutor: " + datosContacto;

                ventanaInformacion ventana = new ventanaInformacion(cadenaInformacion,Color.Azure);
                DialogResult resultado = ventana.ShowDialog();

                if (resultado == DialogResult.Yes)
                {
                    registro.registrarPaciente(nombre, paterno, materno, fechaNacimiento, alergias, datosContacto);
                    limpiarEntradas();
                    MessageBox.Show("Datos registrados correctamente");
                }
                else if (resultado == DialogResult.No)
                {
                    MessageBox.Show("Registro cancelado");
                } 
            }
        }

        //metodos del panel 2


        //metodo para ver todos los pacientes
        private void verTodosPacientes(DataGridView tabla)
        {
            busqueda = new BusquedaPaciente(conexion);
            tabla.DataSource = busqueda.obtenerRegistros("");

        }

        //metodo para ver registro en una fecha especifica

        private void verPorFecha(DataGridView tabla,DateTimePicker tiempo)
        {
            string fecha = tiempo.Value.ToString("yyyy-MM-dd");
            busqueda = new BusquedaPaciente(conexion);
            tabla.DataSource = busqueda.obtenerRegistroCitaFecha(fecha);
            tabla.Columns["id_cita"].Visible = false;
            bool condicion = tabla.DataSource == null || tabla.Rows.Count == 0;
            if (condicion)
            {
                MessageBox.Show("No hay citas pendientes para el dia de hoy");
            }
            //Validacion.verificarGrid(tabla,"No tiene consultas pendientes para el dia de hoy");

        }


        //botones dentro de cada panel


        // == Botones del panel 1 ==
        private void botonP1Registrar_Click(object sender, EventArgs e)
        {
            registroDatos();

        }

        private void botonP1Limpiar_Click(object sender, EventArgs e)
        {
            limpiarEntradas();
        }

        // == Botones del panel 2 ==
        private void botonP2Buscar_Click(object sender, EventArgs e)
        {
            string cadenaNombre = eP2Nombre.Text.Trim();

            if (!Validacion.cadenaVacia(cadenaNombre)) //si es un true  es porque esta llena
            {
                busqueda = new BusquedaPaciente(conexion);
                gridP2.DataSource = busqueda.obtenerRegistros(cadenaNombre);


                if (Validacion.verificarGrid(gridP2,"No existe ningun paciente con esos datos"))
                {

                    DialogResult resultado = MessageBox.Show("\n¿Deseas registrar un nuevo paciente?", "Registrar paciente nuevo",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                    if (resultado == DialogResult.Yes)
                    {

                        gridP2.DataSource = busqueda.obtenerRegistros("");
                        opcionesRegistro();
                    }
                    else
                    {
                        gridP2.DataSource = busqueda.obtenerRegistros("");

                    }
                }
                eP2Nombre.Clear();
            }
        }

        private void botonP2VerTodos_Click(object sender, EventArgs e)
        {
           
            verTodosPacientes(gridP2);
            
        }

        //metodo para seleccionar toda la informacion de una fila del grid

        public static void verInformacionFila(DataGridView tabla)
        {

            string cadenaInformacion = "";
            if (tabla.CurrentRow != null)
            {
                DataGridViewRow fila = tabla.CurrentRow;
                string nombre = fila.Cells[1].Value?.ToString();
                string paterno = fila.Cells[2].Value?.ToString();
                string materno = fila.Cells[3].Value?.ToString();
                string fecha = fila.Cells[4].Value?.ToString();
                string datos = fila.Cells[5].Value?.ToString();

                cadenaInformacion = $"Nombre : {nombre}" +
                                    $"\nApellido paterno : {paterno}" +
                                    $"\nApellido materno : {materno}" +
                                    $"\nFecha de nacimiento : {fecha}" +
                                    $"\nDatos de contacto del tutor : {datos}";
                ventanaInformacion ventana = new ventanaInformacion(cadenaInformacion, Color.Azure);
                ventana.modificarEtiqueta(cadenaInformacion,2);
            }
        }

        public static void verInformacionCita(DataGridView tabla)
        {
            string cadenaInformacion = "";
            if(tabla.CurrentRow != null)
            {
                DataGridViewRow fila = tabla.CurrentRow;
                string nombre = fila.Cells[1].Value?.ToString();
                string paterno = fila.Cells[2].Value?.ToString();
                string materno = fila.Cells[3].Value?.ToString();
                string fecha = fila.Cells[4].Value?.ToString();
                string hora = fila.Cells[5].Value?.ToString();
                string estatus = fila.Cells[6].Value?.ToString();
                cadenaInformacion = $"Nombre : {nombre}" +
                                    $"\nApellido paterno : {paterno}" +
                                    $"\nApellido materno : {materno}" +
                                    $"\nFecha de la cita : {fecha}" +
                                    $"\nHora  de la cita : {hora}" +
                                    $"\nEstatus de cita   : {estatus}";
                ventanaInformacion ventana = new ventanaInformacion(cadenaInformacion, Color.Azure);
                ventana.modificarEtiqueta(cadenaInformacion, 2);


            }
        }

        //metodo de accion del boton de consulta panel 3 
        public void botonConsultaPanel3()
        {

        }
        private void botonP2VerInformacion_Click(object sender, EventArgs e)
        {
            verInformacionFila(gridP2);
        }

        private void botonP2Editar_Click(object sender, EventArgs e)
        {
            //pendiente
        }

        // == Botones del panel 3 ==
        private void botonP3Buscar_Click(object sender, EventArgs e)
        {
            string nombreApellido = eP3Paciente.Text.Trim();
            string fecha = dateP3.Value.ToString("yyyy-MM-dd");

            if (!(Validacion.cadenaVacia(nombreApellido)))
            {
                busqueda = new BusquedaPaciente(conexion);
                gridP3.DataSource = busqueda.obtenerRegistroFechaIndividual(nombreApellido, fecha);
                if (Validacion.verificarGrid(gridP3, "El paciente no tiene citas para hoy"))
                {
                    verPorFecha(gridP3, dateP3);
                    eP3Paciente.Clear();
                }
            }
        }

        private void botonP3VerTodos_Click(object sender, EventArgs e)
        {
            
            verPorFecha(gridP3,dateP3);
        }

        //boton para ir al panel "Reprogramar cita"
        //metodo para ver todas las citas registradas

        public void verCitasRegistradas()
        {
            busqueda = new BusquedaPaciente(conexion);
            //modificar dateTime a formato hora
            dateP5Hora.Format = DateTimePickerFormat.Time;
            dateP5Hora.ShowUpDown = true;
            //rellenar el grid
            gridP5.DataSource = busqueda.obtenerRegistroCitas();
        }

        public void verCitasRegistradas2()
        {
            busqueda = new BusquedaPaciente(conexion);
            gridP6.DataSource = busqueda.obtenerRegistroCitas();
        }
        
        private void botonReprogramar_Click(object sender, EventArgs e)
        {
            ocultarPaneles(false,false,false,false,true,false,false,false);
            verCitasRegistradas();
        }

        private void botonP3FinalizarConsulta_Click(object sender, EventArgs e)
        {

            bool entradas = Validacion.vEConsultas(eP3Peso, eP3Talla, eP3Diagnostico,
                                                   eP3Tratamiento,eP3Observaciones);

            bool condicion = gridP3.DataSource == null || gridP3.Rows.Count == 0;


            if (!condicion && !entradas)
            {
                decimal peso = decimal.Parse(eP3Peso.Text.Trim());
                decimal talla = decimal.Parse(eP3Talla.Text.Trim());
                string diag = eP3Diagnostico.Text.Trim();
                string trat = eP3Tratamiento.Text.Trim();
                string obs = eP3Observaciones.Text.Trim();
                string fecha = dateP3.Value.ToString("yyyy-MM-dd");
                pediatrico = new PediatraFuncion(conexion);
                int idCita = Convert.ToInt32(gridP3.CurrentRow.Cells["id_cita"].Value);
                DialogResult resultado = MessageBox.Show("\n¿Deseas finalizar la consulta?", "Confirmacion de consulta",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    pediatrico.consultaPaciente(idCita, fecha, diag, trat, obs, peso, talla);
                    MessageBox.Show($"Datos guardados con exito");
                    Citas citaFinalizada = new Citas(conexion);
                    //actualizar estado de la cita
                    citaFinalizada.citaCompletada(idCita);

                    eP3Peso.Clear();eP3Diagnostico.Clear();eP3Observaciones.Clear();eP3Tratamiento.Clear();
                    eP3Talla.Clear();
                }
            }
            else if(entradas)
            {
                MessageBox.Show("Por favor complete los datos de la consulta");
            }
        }


        //Metodos del panel 4 ==
        // == Botones del panel 4 ==

        //boton que busca a un paciente por nombre/apellido
        private void botonP4Buscar_Click(object sender, EventArgs e) //solo hace la busqueda
        {
            busqueda = new BusquedaPaciente(conexion); //iniciar conexion

            string nombreApellido = eP4Nombre.Text.Trim();
            if (!(Validacion.cadenaVacia(nombreApellido))) //si la cadena NO esta vacia = false
            {
                gridP4.DataSource = busqueda.obtenerRegistros(nombreApellido);
                if(Validacion.verificarGrid(gridP4,"No se encontro ningun paciente con esos datos!")) //grid vacio
                {
                    DialogResult resultado = MessageBox.Show("\n¿Deseas registrar un nuevo paciente?", "Registrar paciente nuevo",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                    if (resultado == DialogResult.Yes)
                    {

                        gridP4.DataSource = busqueda.obtenerRegistros("");
                        opcionesRegistro();
                    }
                    else
                    {
                        gridP4.DataSource = busqueda.obtenerRegistros("");
                        eP4Nombre.Clear();
                    }
                }
                else { eP4Nombre.Clear();}
            }
        }
        //boton para ver a todos los pacientes registrados
        private void botonP4VerTodos_Click(object sender, EventArgs e)
        {
            verTodosPacientes(gridP4);
        }
        //boton para agendar la cita
        private void botonP4AgendarCita_Click(object sender, EventArgs e)
        {
            //verificar que el grid no este vacio (pendiente)

            //obtener el id de la fila seleciconada
            int idPaciente = Convert.ToInt32(gridP4.CurrentRow.Cells["ID"].Value);
            //obtener valores de las entradas
            string motivo = eP4Motivo.Text.Trim(); //opcional sin restriccion
            string fechaCita = dateFechaP4.Value.ToString("yyyy-MM-dd");
            string hora = dateHoraP4.Value.ToString("HH:mm");

            //MessageBox.Show($"Valor de ID : {idPaciente}");

            //confirmacion de la cita
            if (string.IsNullOrEmpty(motivo)) { motivo = "Sin especificar"; }
            string datosCita = $"Fecha: {fechaCita} - Hora: {hora}";
            DialogResult resultado = MessageBox.Show(
            datosCita +
            "\n¿Deseas confirmar esta cita?",
            "Confirmación de cita",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {

                registro.registroCitas(idPaciente, 2, fechaCita, motivo, "programada", hora);
                MessageBox.Show("Cita registrada correctamente!");
            }
            else
            {
                MessageBox.Show("La cita no fue confirmada.");
            }
        }

        // == Botones del panel 5 ==
        private void botonP5Buscar_Click(object sender, EventArgs e)
        {
            //recibir cadena con nombre a buscar
            string cadenaNombre = eP5Nombre.Text.Trim();
            if (!Validacion.cadenaVacia(cadenaNombre)) //si es un true  es porque esta llena
            {
                busqueda = new BusquedaPaciente(conexion);
                gridP5.DataSource = busqueda.obtenerRegistroCitaIndividual(cadenaNombre);

                if (Validacion.verificarGrid(gridP5, "No existe ninguna cita a nombre de ese paciente"))
                {

                    DialogResult resultado = MessageBox.Show("\n¿Deseas registrar un cita?", "Registrar cita nueva",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                    if (resultado == DialogResult.Yes)
                    {

                        panelRegistrarCita();
                        
                    }
                    else
                    {
                        verCitasRegistradas();

                    }
                }
                eP2Nombre.Clear();
            }
        }

        private void botonP5VerTodasCitas_Click(object sender, EventArgs e)
        {
            verCitasRegistradas();
        }

        private void botonP5Reprogramar_Click(object sender, EventArgs e)
        {
            //obtener el id para reprogramar la cita
            int idPaciente = Convert.ToInt32(gridP5.CurrentRow.Cells["ID"].Value);
            string fechaCita = dateP5Fecha.Value.ToString("yyyy-MM-dd");
            string horaCita =  dateP5Hora.Value.ToString("HH:mm");

            //confirmacion de la cita
            //Confirmacion de la cita
            string datosCita = $"Fecha: {fechaCita} - Hora: {horaCita}";
            DialogResult resultado = MessageBox.Show(
            datosCita +
            "\n¿Deseas confirmar esta cita?",
            "Confirmación de cita",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                ConexionBd conexion = new ConexionBd();
                BusquedaPaciente busqueda = new BusquedaPaciente(conexion);
                registro.reprogramarCita(idPaciente, fechaCita, horaCita);
                gridP5.DataSource = busqueda.obtenerRegistroCitas();
                //gridCitas(gridPacientesReprogramar);
                MessageBox.Show("Cita reprogramada correctamente!");

            }
            else
            {
                MessageBox.Show("La cita no fue reprogramada.");
            }
            //eRegistroCitaBusqueda.Clear();
            //MotivoCita.Clear();
        }
        // == Botones del panel 6 ==
        private void botonP6BuscarFecha_Click(object sender, EventArgs e)
        {
            string fechaCita = dateP6Fecha.Value.ToString("yyyy-MM-dd"); //obtener la informacion del date

            busqueda = new BusquedaPaciente(conexion);
            gridP6.DataSource = busqueda.obtenerRegistroCitaFecha(fechaCita);
        }

        private void botonP6VerTodasCitas_Click(object sender, EventArgs e)
        {
            verCitasRegistradas2();
        }

        private void botonP6BuscarNombre_Click(object sender, EventArgs e)
        {
            string cadenaNombre = eP6Nombre.Text.Trim();
            if (!Validacion.cadenaVacia(cadenaNombre)) //si es un true  es porque esta llena
            {
                busqueda = new BusquedaPaciente(conexion);
                gridP6.DataSource = busqueda.obtenerRegistroCitaIndividual(cadenaNombre);

                if (Validacion.verificarGrid(gridP6, "No existe ninguna cita a nombre de ese paciente"))
                {

                    DialogResult resultado = MessageBox.Show("\n¿Deseas registrar un cita?", "Registrar cita nueva",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                    if (resultado == DialogResult.Yes)
                    {

                        panelRegistrarCita();

                    }
                    else
                    {
                        verCitasRegistradas2();

                    }
                }
                eP6Nombre.Clear();
            }
        }

        private void botonP6VerInformacion_Click(object sender, EventArgs e)
        {
            verInformacionCita(gridP6);
        }

        private void botonP6CancelarCita_Click(object sender, EventArgs e)
        {
                int idPaciente = Convert.ToInt32(gridP6.CurrentRow.Cells["ID"].Value);
                DialogResult resultado = MessageBox.Show(
                "\n¿Deseas cancelar esta cita?",
                "Cancelar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    registro.modificarEstadoCita(idPaciente, "cancelada");
                    //gridConsultaCitas.DataSource = busqueda.obtenerRegistroCitas();
                    MessageBox.Show("Cita cancelada correctamente!");
                    verCitasRegistradas2();

            }
                else
                {
                    MessageBox.Show("Operación cancelada");
                }

        }
           



    }
}

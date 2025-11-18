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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace AplicacionPediatrica
{
    public partial class VentanaRecepcion : Form
    {

        //atributo tipo objeto
        private Recepcion registro;
        private BusquedaPaciente busqueda;
        private ConexionBd conexion;
        //string cadenaConexion = "Server=localhost;Port=3306;Database=Pedriatico;Uid=root;Pwd=3844";
        public VentanaRecepcion()
        {
            InitializeComponent();
            this.Text = "";
            ConexionBd objConexion = new ConexionBd();
            registro = new Recepcion(objConexion);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            botonInicio.TextAlign = ContentAlignment.MiddleLeft;
            panelRegistroPaciente.Visible = false;
            panelRegistroCitas.Visible = false;
            panelConsultaCitas.Visible = false;
            panelReprogramarCita.Visible = false;
            panelListaPacientes2.Visible = false;
            imagenInicio.Visible = true;

        }

        private void limpiar_entrada()
        {
            entradaNombre.Clear();
            entradaMaterno.Clear();
            entradaPaterno.Clear();
            entradaDatosContacto.Clear();
            //entradaFechaNac.Clear();
            entradaAlergias.Clear();
        }
        private void VentanaRecepcion_Load(object sender, EventArgs e)
        {
            
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
        //boton para cerrar la sesion actual
        private void botonCerrarSesion_Click(object sender, EventArgs e)

        {
            ConexionBd conexion1 = new ConexionBd();
            Form1 ventanaSesion = new Form1();
            ventanaSesion.Show();
            this.Hide();
        }
        //boton que muestra el panel de Registro de pacientes
        private void botonRegistroPaciente_Click(object sender, EventArgs e)
        {

            opcionesRegistro();
            imagenInicio.Visible = false;
        }
        //metodo que muestra las opciones de registro
        private void opcionesRegistro()
        {
            panelRegistroPaciente.Visible = true;
            panelRegistroCitas.Visible = false;
            panelConsultaCitas.Visible = false;
            panelReprogramarCita.Visible = false;
            panelListaPacientes2.Visible = false;
            imagenInicio.Visible = false;
        }

        //boton que muestra el panel de Lista de pacientes
        private void botonListaPacientes_Click(object sender, EventArgs e) //muestra todos los pacientes
        {
            ConexionBd conexion = new ConexionBd();
            BusquedaPaciente busqueda = new BusquedaPaciente(conexion);
            panelRegistroPaciente.Visible = false;
            panelRegistroCitas.Visible = false;
            panelConsultaCitas.Visible = false;
            panelReprogramarCita.Visible = false;
            imagenInicio.Visible = false;
            panelListaPacientes2.Visible = true;
            gridListaPacientes2.DataSource = busqueda.obtenerRegistros("");



        }

        //boton para ir a la opcion de registrar citas
        private void botonRegistroCita_Click(object sender, EventArgs e)
        {
            //modificamos los elementos que queremos en pantalla
            ConexionBd conexion = new ConexionBd();
            BusquedaPaciente busqueda = new BusquedaPaciente(conexion);

            gridDatosPaciente.Visible = true;
            panelRegistroPaciente.Visible = false;
            panelListaPacientes2.Visible = false;
            imagenInicio.Visible = false;
            panelRegistroCitas.Visible = true;
            panelReprogramarCita.Visible = false;
            panelConsultaCitas.Visible = false;
            dateTimeHora.Format = DateTimePickerFormat.Time;
            dateTimeHora.ShowUpDown = true;
            etiquetaDatosPaciente.Visible = false;
            gridDatosPaciente.DataSource = busqueda.obtenerRegistros("");
            gridDatosPaciente.ClearSelection();




        }
        //boton para ir al panel de registro de pacientes
        private void botonRegistroInformacionPaciente_Click(object sender, EventArgs e)
        {
            //validar entradas vacias (textobox)
            // Validación de campos obligatorios
            if (string.IsNullOrWhiteSpace(entradaNombre.Text) ||
                string.IsNullOrWhiteSpace(entradaPaterno.Text) ||
                string.IsNullOrWhiteSpace(entradaMaterno.Text) ||
                //entradaFechaNac.Value == null ||
                string.IsNullOrWhiteSpace(entradaAlergias.Text) ||
                string.IsNullOrWhiteSpace(entradaDatosContacto.Text))
            {
                MessageBox.Show("Por favor, completa todos los campos obligatorios.");
                return; // Detiene el proceso si falta información
            }
            else
            {
                //recoger valores de las entradas
                string nombre = entradaNombre.Text.Trim();
                string paterno = entradaPaterno.Text.Trim();
                string materno = entradaMaterno.Text.Trim();
                DateTime fechaNaciemiento = entradaFechaNac.Value;
                string alergias = entradaAlergias.Text.Trim();
                string datosContacto = entradaDatosContacto.Text.Trim();

                registro.registrarPaciente(nombre, paterno, materno, fechaNaciemiento, alergias, datosContacto);


                limpiar_entrada();
                MessageBox.Show("Datos registrados correctamente");
            }
        }

        private void botonLimpiarInformacionPaciente_Click(object sender, EventArgs e)
        {
            limpiar_entrada();
        }

        private void label14_Click(object sender, EventArgs e)
        {

        }
        //boton que hace el registro de la cita
        private void botonRegistrarCita_Click(object sender, EventArgs e) 
        {

            //obtencion de los datos del panel : registroCita
            int valorId = int.Parse(gridDatosPaciente.CurrentCell?.Value?.ToString()); //obtiene el id
            string motivoCita = eMotivoCita.Text.Trim();
            string fechaCita = dateTimeFecha.Value.ToString("yyyy-MM-dd");
            string horaCita = dateTimeHora.Value.ToString("HH:mm");


            //Confirmacion de la cita
            string datosCita = $"Fecha: {fechaCita} - Hora: {horaCita}";
            DialogResult resultado = MessageBox.Show(
            datosCita +
            "\n¿Deseas confirmar esta cita?",
            "Confirmación de cita",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
);

            if (resultado == DialogResult.Yes)
            {

                registro.registroCitas(valorId, 2, fechaCita, motivoCita, "programada", horaCita);
                MessageBox.Show("Cita registrada correctamente!");
            }
            else
            {
                MessageBox.Show("La cita no fue confirmada.");
            }
            eRegistroCitaBusqueda.Clear();
            eMotivoCita.Clear();

        }
        //metodo de busqueda de pacientes en apartado registrar cita
        private void BuscarUnPaciente(Label etiqueta,TextBox entradaDatos,DataGridView tabla,int clave)
        {

        }

        //boton buscar de la opcion Registrar una cita
        private void botonBuscarPaciente_Click(object sender, EventArgs e)
        {
            conexion = new ConexionBd();
            busqueda = new BusquedaPaciente(conexion);
            string cadenaBusqueda = eRegistroCitaBusqueda.Text.Trim();

            if (String.IsNullOrEmpty(cadenaBusqueda))
            {
                MessageBox.Show("Por favor, ingrese nombre o apellido del paciente");
            }

            else{

                gridDatosPaciente.DataSource = busqueda.obtenerRegistros(cadenaBusqueda);
                if (verificarGrid(gridDatosPaciente)) //si esta vacio
                {
                    MessageBox.Show("No se encontro ningun paciente con esos datos!");
                    DialogResult resultado = MessageBox.Show("\n¿Deseas registrar un nuevo paciente?", "Registrar paciente nuevo",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                    if (resultado == DialogResult.Yes)
                    {

                        gridDatosPaciente.DataSource = busqueda.obtenerRegistros("");
                        opcionesRegistro();
                    }
                    else{
                        gridDatosPaciente.DataSource = busqueda.obtenerRegistros("");

                    }
                }
            }

            eRegistroCitaBusqueda.Clear();

        }
        //boton para ir al panel de Consultar cita
        private void botonConsultarCita_Click(object sender, EventArgs e)
        {
            conexion = new ConexionBd();
            busqueda = new BusquedaPaciente(conexion);
            panelConsultaCitas.Visible = true;
            panelRegistroPaciente.Visible = false;
            panelRegistroCitas.Visible = false;
            panelReprogramarCita.Visible = false;
            panelListaPacientes2.Visible = false;
            imagenInicio.Visible = false;
            gridConsultaCitas.Visible = true;
            botonCancelarCita.Visible = true;
            
            gridConsultaCitas.DataSource = busqueda.obtenerRegistroCitas();
        }

        private void botonBuscarCita_Click(object sender, EventArgs e)
        {
            string cadenaBusquedaConsulta = eBusquedaCita.Text.Trim();
            bool valor = Validacion.cadenaVacia(cadenaBusquedaConsulta);
            if (!valor)
            {
                conexion = new ConexionBd();
                busqueda = new BusquedaPaciente(conexion);
                gridConsultaCitas.DataSource = busqueda.obtenerRegistroCitaIndividual(cadenaBusquedaConsulta);
                eBusquedaCita.Clear();
            }
            //ejecucion del comando de sql de buscar informacion

        }

        private void gridCitas(DataGridView tabla) //modifica el tamanio del grid
        {
            tabla.Columns["ID"].Width = 60;
            tabla.Columns["Nombre"].Width = 120;
            tabla.Columns["Paterno"].Width = 100;
            tabla.Columns["Materno"].Width = 100;
            tabla.Columns["Fecha"].Width = 80;
            tabla.Columns["Hora"].Width = 60;
            tabla.Columns["Estatus"].Width = 90;
        
        }

        private void botonReprogramar_Click(object sender, EventArgs e) //reprogramar una cita
        {
            etiquetaDatosPaciente.Visible = true;
            gridDatosPaciente.Visible = true;
            ConexionBd conexion = new ConexionBd();
            BusquedaPaciente busqueda = new BusquedaPaciente(conexion);

            panelRegistroPaciente.Visible = false;
            panelRegistroCitas.Visible = false;
            panelConsultaCitas.Visible = false;
            panelReprogramarCita.Visible = true;
            etiquetaDatosPaciente.Visible = false;
            panelListaPacientes2.Visible = false;
            imagenInicio.Visible = false;

            gridPacientesReprogramar.Visible = true;
            dateReprogramarHora.Format = DateTimePickerFormat.Time;
            dateReprogramarHora.ShowUpDown = true;
            //se rellena el grid con la lista de pacientes registrados
            gridPacientesReprogramar.DataSource = busqueda.obtenerRegistroCitas(); //llenar el gridDataview

            gridCitas(gridPacientesReprogramar);
        }  


        //buscar un paciente en el panel de Listado de pacientes
        private void botonBuscarPaciente2_Click(object sender, EventArgs e)
        {
            string cadenaNombre = eListaPacientes2.Text.Trim();

            if (!(Validacion.cadenaVacia(cadenaNombre)))
            {

                ConexionBd conexion = new ConexionBd();
                BusquedaPaciente busqueda = new BusquedaPaciente(conexion);

                gridListaPacientes2.DataSource = busqueda.obtenerRegistros(cadenaNombre);


                if (verificarGrid(gridListaPacientes2))//si es true
                {
                    //Confirmacion de la cita
                    MessageBox.Show("No se encontrró ninguna coincidencia");
                    DialogResult resultado = MessageBox.Show("\n¿Deseas registrar un nuevo paciente?", "Registrar paciente nuevo",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                    if (resultado == DialogResult.Yes)
                    {

                        gridListaPacientes2.DataSource = busqueda.obtenerRegistros("");
                        opcionesRegistro();
                    }
                    else
                    {
                        gridListaPacientes2.DataSource = busqueda.obtenerRegistros("");
                    }
                }
            }
        }

        private void botonReprogramarCita_Click(object sender, EventArgs e)
        {
            //gridPacientesReprogramar
            //dateReprogramarFecha
            //dateReprogramarHora

            //obtencion de los datos del grid : pacientesReprogramar
            int valorId = int.Parse(gridPacientesReprogramar.CurrentCell?.Value?.ToString()); //obtiene el id
            //string motivoCita = eMotivoCita.Text.Trim();
            string fechaCita = dateReprogrmarFecha.Value.ToString("yyyy-MM-dd");
            string horaCita = dateReprogramarHora.Value.ToString("HH:mm");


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
                registro.reprogramarCita(valorId,fechaCita,horaCita);
                gridPacientesReprogramar.DataSource = busqueda.obtenerRegistroCitas();
                gridCitas(gridPacientesReprogramar);
                MessageBox.Show("Cita reprogramada correctamente!");
                
            }
            else
            {
                MessageBox.Show("La cita no fue reprogramada.");
            }
            eRegistroCitaBusqueda.Clear();
            eMotivoCita.Clear();

        }

        //funcion que verifica si un grid esta vacio (no se encontro ningun dato)
        public bool verificarGrid(DataGridView tabla)
        {
            bool estaVacio = tabla.Rows.Cast<DataGridViewRow>().All(row => row.IsNewRow || row.Cells.Cast<DataGridViewCell>().All(cell => string.IsNullOrWhiteSpace(Convert.ToString(cell.Value))));

            if (estaVacio)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        //boton que busca pacientes con citas registradas en el apartado de registro de citas
        private void botonReprogramarBuscar_Click(object sender, EventArgs e)
        {
            string info = eReprogramarCita.Text.Trim();
            ConexionBd conexion = new ConexionBd();
            BusquedaPaciente busqueda = new BusquedaPaciente(conexion);
            gridPacientesReprogramar.DataSource = busqueda.obtenerRegistroCitaIndividual(info);
            
            if(verificarGrid(gridPacientesReprogramar))
            {
                MessageBox.Show("No existen citas con esos datos!.");
                gridPacientesReprogramar.DataSource = busqueda.obtenerRegistroCitaIndividual("");

            }
        }

        private void botonCancelarCita_Click(object sender, EventArgs e)
        {
            
            int valorId = int.Parse(gridConsultaCitas.CurrentCell?.Value?.ToString());
            DialogResult resultado = MessageBox.Show(
            "\n¿Deseas cancelar esta cita?",
            "Cancelar",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                registro.modificarEstadoCita(valorId,"cancelada");
                //gridConsultaCitas.DataSource = busqueda.obtenerRegistroCitas();
                MessageBox.Show("Cita cancelada correctamente!");

            }
            else
            {
                MessageBox.Show("Operación cancelada");
            }

        }

        //boton que muestra el dashboard (inicio )
        private void botonInicio_Click(object sender, EventArgs e)
        {
            
            panelConsultaCitas.Visible = false;
            panelRegistroPaciente.Visible = false;
            panelRegistroCitas.Visible = false;
            panelReprogramarCita.Visible = false;
            panelListaPacientes2.Visible = false;
            imagenInicio.Visible = true;

        }
        //boton de ver todos los registros de la opcion "Listado de pacientes"

        private void verTodosLosPacientes(DataGridView tabla)
        {

            ConexionBd conexion = new ConexionBd();
            BusquedaPaciente busqueda = new BusquedaPaciente(conexion);
            tabla.DataSource = busqueda.obtenerRegistros("");

        }

        //metodo para ver todas las citas programadas
        private void verTodasLasCitas(DataGridView tabla)
        {
            conexion = new ConexionBd();
            busqueda = new BusquedaPaciente(conexion);
            tabla.DataSource = busqueda.obtenerRegistroCitas();
        }
        private void botonVerTodos1_Click(object sender, EventArgs e)
        {

            verTodosLosPacientes(gridListaPacientes2);
        }

        private void botonVerTodos2_Click(object sender, EventArgs e)
        {
             verTodosLosPacientes(gridDatosPaciente);

        }

        private void botonVerTodasCitas_Click(object sender, EventArgs e)
        {
            verTodasLasCitas(gridPacientesReprogramar);
        }

        private void botonVerTodasCitas2_Click(object sender, EventArgs e)
        {
            verTodasLasCitas(gridConsultaCitas);
        }

        private void botonBuscarFecha_Click(object sender, EventArgs e)
        {
            ConexionBd conexion = new ConexionBd();
            
            string fechaCita = dateFecha.Value.ToString("yyyy-MM-dd"); //obtener la informacion del date
           
            busqueda = new BusquedaPaciente(conexion);
            gridConsultaCitas.DataSource = busqueda.obtenerRegistroCitaFecha(fechaCita);
        }

        //boton ver informacion cita
        private void button1_Click(object sender, EventArgs e)
        {
            pediatra.verInformacionCita(gridConsultaCitas);

            
        }
    }
}

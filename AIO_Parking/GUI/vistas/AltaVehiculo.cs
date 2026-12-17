using AIO_Parking.GUI.Notificaciones;
using Logica.Validacion;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AIO_Parking.GUI.vistas
{
    public partial class AltaVehiculo : Form
    {
        private AIO_Parking_Principal AIOprincipal;
        private bool modoDesarrollo = false;
        bool todoBienMatricula = false;
        bool todoBienMarca = false;
        bool todoBienModelo = false;
        bool todoBienPlaza = false;
        bool todoBienCedula = false;

        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]

        private static extern IntPtr CreateRoundRectRgn
            (
                int nbordeIzquierdo,  // x-coordinate of upper-left corner
                int nbordeSuperior,  // y-coordinate of upper-left corner
                int nbordeDerecho,  // x-coordinate of lower-right corner
                int nbordeInferior, // y-coordinate of lower-right corner
                int nWidthEllipse, // height of ellipse
                int nHeightEllipse // width of ellipse
            );
        public AltaVehiculo(AIO_Parking_Principal AIOprincipal)
        {
            InitializeComponent();
            this.AIOprincipal = AIOprincipal;

        }

        private void lblNombre_Click(object sender, EventArgs e)
        {

        }

        private void textBoxBordesRedondeadosNombre__TextChanged(object sender, EventArgs e)
        {

        }

        private void panelContenedorTextFields_Paint(object sender, PaintEventArgs e)
        {

        }

        private void botonRedondeadosAtrás_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {

                InterfazVehiculo vehiculo = new InterfazVehiculo(this.AIOprincipal);
                AIOprincipal.abrirForm(vehiculo);
            }
        }

        private void textBoxBordesRedondeadosCedulaCliente__TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxBordesRedondeadosCedulaCliente_Enter(object sender, EventArgs e)
        {

        }

        private void textBoxBordesRedondeadosCedulaCliente_Leave(object sender, EventArgs e)
        {
            Logica.ColocarDatos.ColocarNombreCliente nombreCliente = new Logica.ColocarDatos.ColocarNombreCliente();
            ValidacionesGenerales validacion = new ValidacionesGenerales();
            string nombre = "Cedula no valida";
            if (validacion.validarNumeros(textBoxBordesRedondeadosCedulaCliente.Textos))
            {
                nombre = nombreCliente.ObtenerNombreApellidoCliente(textBoxBordesRedondeadosCedulaCliente.Textos);
            }

            textBoxBordesRedondeadosNombreCliente.Textos = nombre;
        }

        private void botonRedondeadosGuardar_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {

                if (modoDesarrollo)
                {
                    AgregarDatos();
                    if (todoBienMatricula && todoBienMarca && todoBienModelo)
                    {
                        Logica.Modificacion.LogicaModificacionesVehiculos logicaModificar = new Logica.Modificacion.LogicaModificacionesVehiculos();
                        int resultado = logicaModificar.modificarVehiculo(textBoxBordesRedondeadosMarca.Textos, textBoxBordesRedondeadosModelo.Textos, Convert.ToString(comboBoxTipoVehiculo.SelectedIndex), Convert.ToString(comboBoxTipoCliente.SelectedIndex), textBoxBordesRedondeadosMatricula.Textos);
                        switch (resultado)
                        {
                            case 0:
                                MostrarPanelNotificaciones(8);
                                break;
                            case 1:
                                LimpiezaDatos();
                                MostrarPanelNotificaciones(2); //datos guardados correctamente

                                break;
                            case 2:
                                MostrarPanelNotificaciones(7);
                                break;
                        }
                    }
                    else
                    {
                        MostrarPanelNotificaciones(9);
                    }
                }
                else
                {
                    AgregarDatos();
                    Logica.Validacion.ValidacionesGenerales validacion = new Logica.Validacion.ValidacionesGenerales();
                    Logica.Altas.LogicaVehiculo logicaAlta = new Logica.Altas.LogicaVehiculo();
                    int resultado = 0;
                    if (todoBienMatricula && todoBienMarca && todoBienModelo && comboBoxTipoVehiculo.SelectedIndex > -1 && comboBoxTipoCliente.SelectedIndex > -1 && todoBienCedula)
                    {
                        string matricula = textBoxBordesRedondeadosMatricula.Textos;
                        string marca = textBoxBordesRedondeadosMarca.Textos;
                        string modelo = textBoxBordesRedondeadosModelo.Textos;
                        int tipoVehiculo = comboBoxTipoVehiculo.SelectedIndex;
                        int tipoCliente = comboBoxTipoCliente.SelectedIndex;
                        string cedula = textBoxBordesRedondeadosCedulaCliente.Textos;

                        if (tipoCliente == 1 || tipoCliente == 2)
                        {
                            List<int> listaDias = new List<int>();
                            if (checkBoxLunes.Checked)
                            {
                                listaDias.Add(1);
                            }
                            else if (checkBoxMartes.Checked)
                            {
                                listaDias.Add(2);
                            }
                            else if (checkBoxMiercoles.Checked)
                            {
                                listaDias.Add(3);
                            }
                            else if (checkBoxJueves.Checked)
                            {
                                listaDias.Add(4);
                            }
                            else if (checkBoxViernes.Checked)
                            {
                                listaDias.Add(5);
                            }
                            else if (checkBoxSabado.Checked)
                            {
                                listaDias.Add(6);
                            }
                            else if (checkBoxDomingo.Checked)
                            {
                                listaDias.Add(7);
                            }
                            else
                            {
                                //todoBien = false;
                                MessageBox.Show("Debe seleccionar al menos un día de reserva.");
                            }

                            TimeSpan horaIngresoEstimada = dateTimeHoraIngreso.Value.TimeOfDay;
                            TimeSpan horaSalidaEstimada = dateTimeHoraSalida.Value.TimeOfDay;
                            if (todoBienPlaza)
                            {
                                int plaza = Convert.ToInt32(textBoxBordesRedondeadosPlaza.Textos);
                                resultado = logicaAlta.altaVehiculoOtros(matricula, marca, modelo, tipoVehiculo, tipoCliente, cedula, horaIngresoEstimada, horaSalidaEstimada, listaDias, plaza);
                            }
                            else
                            {
                                resultado = 3;
                            }
                        }
                        else
                        {
                            resultado = logicaAlta.altaVehiculoEventual(matricula, marca, modelo, tipoVehiculo, tipoCliente, cedula);
                        }
                    }
                    switch (resultado)
                    {
                        case 0:
                            MostrarPanelNotificaciones(8);
                            break;
                        case 1:
                            MostrarPanelNotificaciones(1);
                            break;
                        case 2:
                            MostrarPanelNotificaciones(7);
                            break;
                        case 3:
                            MostrarPanelNotificaciones(9);
                            break;
                    }
                }





            }
        }

        private void MostrarPanelNotificaciones(int idError)
        {
            PopUpAll_InOne popups = new PopUpAll_InOne(AIOprincipal, idError);
            popups.MostrarNotificacion();
        }

        private void dateTimeHoraIngreso_ValueChanged(object sender, EventArgs e)
        {

        }
        private void LimpiezaDatos()
        {
            // Limpiar los textos de los TextBox
            textBoxBordesRedondeadosCedulaCliente.Textos = "";
            textBoxBordesRedondeadosMarca.Textos = "";
            textBoxBordesRedondeadosModelo.Textos = "";
            textBoxBordesRedondeadosPlaza.Textos = "";
            textBoxBordesRedondeadosNombreCliente.Textos = "";


            // Restablecer el color de los bordes a transparente (o al color original)
            textBoxBordesRedondeadosCedulaCliente.ColorBorde = Color.Transparent;
            textBoxBordesRedondeadosMarca.ColorBorde = Color.Transparent;
            textBoxBordesRedondeadosModelo.ColorBorde = Color.Transparent;
            textBoxBordesRedondeadosPlaza.ColorBorde = Color.Transparent;
            textBoxBordesRedondeadosNombreCliente.ColorBorde = Color.Transparent;


            // Restablecer las banderas de validación
            todoBienCedula = false;
            todoBienMarca = false;
            todoBienMatricula = false;
            todoBienModelo = false;
            todoBienCedula = false;

        }
        private void comboBoxTipoCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxTipoCliente.SelectedIndex == 1 || comboBoxTipoCliente.SelectedIndex == 2)
            {
                textBoxBordesRedondeadosPlaza.Enabled = true;
                dateTimeHoraIngreso.Enabled = true;
                dateTimeHoraSalida.Enabled = true;
                labelHorasReserva.Enabled = true;
                lblHoraIngreso.Enabled = true;
                labelDiaReserva.Enabled = true;
                lblHoraSalida.Enabled = true;
                checkBoxLunes.Enabled = true;
                checkBoxMartes.Enabled = true;
                checkBoxMiercoles.Enabled = true;
                checkBoxJueves.Enabled = true;
                checkBoxViernes.Enabled = true;
                checkBoxSabado.Enabled = true;
                checkBoxDomingo.Enabled = true;
            }
            else
            {
                textBoxBordesRedondeadosPlaza.Enabled = false;
                dateTimeHoraIngreso.Enabled = false;
                dateTimeHoraSalida.Enabled = false;
                labelHorasReserva.Enabled = false;
                lblHoraIngreso.Enabled = false;
                lblHoraSalida.Enabled = false;
                labelDiaReserva.Enabled = false;
                checkBoxLunes.Enabled = false;
                checkBoxMartes.Enabled = false;
                checkBoxMiercoles.Enabled = false;
                checkBoxJueves.Enabled = false;
                checkBoxViernes.Enabled = false;
                checkBoxSabado.Enabled = false;
                checkBoxDomingo.Enabled = false;

            }
            //.Visible = true;
        }

        private void AgregarDatos()
        {
            Logica.Validacion.ValidacionesGenerales validacion = new Logica.Validacion.ValidacionesGenerales();
            if (string.IsNullOrEmpty(textBoxBordesRedondeadosMatricula.Textos) || !validacion.validarFormatoMatricula(textBoxBordesRedondeadosMatricula.Textos))
            {
                todoBienMatricula = false;
                textBoxBordesRedondeadosMatricula.ColorBorde = Color.IndianRed;
            }
            else
            {
                todoBienMatricula = true;
                textBoxBordesRedondeadosMatricula.ColorBorde = Color.Transparent;
            }
            if (textBoxBordesRedondeadosCedulaCliente.Textos == "" || !validacion.validarNumeros(textBoxBordesRedondeadosCedulaCliente.Textos) && (textBoxBordesRedondeadosCedulaCliente.Textos.Length == 7 || textBoxBordesRedondeadosCedulaCliente.Textos.Length == 8))
            {
                todoBienCedula = false;
                textBoxBordesRedondeadosCedulaCliente.ColorBorde = Color.IndianRed;
            }
            else
            {
                todoBienCedula = true;
            }
            if (textBoxBordesRedondeadosCedulaCliente.Textos == "" || !validacion.validarNumeros(textBoxBordesRedondeadosCedulaCliente.Textos) && (textBoxBordesRedondeadosCedulaCliente.Textos.Length == 7 || textBoxBordesRedondeadosCedulaCliente.Textos.Length == 8))
            {
                todoBienCedula = false;
                textBoxBordesRedondeadosCedulaCliente.ColorBorde = Color.IndianRed;
            }
            else
            {
                todoBienCedula = true;
                textBoxBordesRedondeadosCedulaCliente.ColorBorde = Color.Transparent;
            }
            if (textBoxBordesRedondeadosMarca.Textos == "" || !validacion.validarLetras(textBoxBordesRedondeadosMarca.Textos) && (textBoxBordesRedondeadosMarca.Textos.Length > 2 || 14 < textBoxBordesRedondeadosMarca.Textos.Length))
            {
                todoBienMarca = false;
                textBoxBordesRedondeadosMarca.ColorBorde = Color.IndianRed;
            }
            else
            {
                todoBienMarca = true;
                textBoxBordesRedondeadosMarca.ColorBorde = Color.Transparent;
            }
            if (textBoxBordesRedondeadosModelo.Textos == "" || !validacion.validarLetrasyNumeros(textBoxBordesRedondeadosModelo.Textos) && (textBoxBordesRedondeadosModelo.Textos.Length > 2 || 14 < textBoxBordesRedondeadosModelo.Textos.Length))
            {
                todoBienModelo = false;
                textBoxBordesRedondeadosModelo.ColorBorde = Color.IndianRed;
            }
            else
            {
                todoBienModelo = true;
                textBoxBordesRedondeadosModelo.ColorBorde = Color.Transparent;
            }
            if (textBoxBordesRedondeadosPlaza.Textos == "" || !validacion.validarNumeros(textBoxBordesRedondeadosPlaza.Textos) && (textBoxBordesRedondeadosPlaza.Textos.Length > 0 || 100 < textBoxBordesRedondeadosPlaza.Textos.Length))
            {
                todoBienPlaza = false;
                textBoxBordesRedondeadosPlaza.ColorBorde = Color.IndianRed;
            }
            else
            {
                todoBienPlaza = true;
                textBoxBordesRedondeadosPlaza.ColorBorde = Color.Transparent;

            }
            if (textBoxBordesRedondeadosPlaza.Textos == "" || !validacion.validarNumeros(textBoxBordesRedondeadosPlaza.Textos) && (textBoxBordesRedondeadosPlaza.Textos.Length > 0 || 100 < textBoxBordesRedondeadosPlaza.Textos.Length))
            {
                todoBienPlaza = false;
                textBoxBordesRedondeadosPlaza.ColorBorde = Color.IndianRed;
            }
            else
            {
                todoBienPlaza = true;
                textBoxBordesRedondeadosPlaza.ColorBorde = Color.Transparent;

            }
            if (textBoxBordesRedondeadosPlaza.Textos == "" || !validacion.validarNumeros(textBoxBordesRedondeadosPlaza.Textos) && (textBoxBordesRedondeadosPlaza.Textos.Length > 0 || 100 < textBoxBordesRedondeadosPlaza.Textos.Length))
            {
                todoBienPlaza = false;
                textBoxBordesRedondeadosPlaza.ColorBorde = Color.IndianRed;
            }
            else
            {
                todoBienPlaza = true;
                textBoxBordesRedondeadosPlaza.ColorBorde = Color.Transparent;

            }
        }


        public string MatriculaVehiculo
        {
            get { return textBoxBordesRedondeadosMatricula.Textos; }
            set { textBoxBordesRedondeadosMatricula.Textos = value; }
        }
        public string CedulaCliente
        {
            get { return textBoxBordesRedondeadosCedulaCliente.Textos; }
            set { textBoxBordesRedondeadosCedulaCliente.Textos = value; }
        }
        public string NombreCompletoCliente
        {
            get { return textBoxBordesRedondeadosNombreCliente.Textos; }
            set { textBoxBordesRedondeadosNombreCliente.Textos = value; }
        }
        public string MarcaVehiculo
        {
            get { return textBoxBordesRedondeadosMarca.Textos; }
            set { textBoxBordesRedondeadosMarca.Textos = value; }
        }
        public string ModeloVehiculo
        {
            get { return textBoxBordesRedondeadosModelo.Textos; }
            set { textBoxBordesRedondeadosModelo.Textos = value; }
        }
        public int TipoDeCliente
        {
            get { return comboBoxTipoCliente.SelectedIndex; }
            set
            {
                comboBoxTipoCliente.SelectedIndex = value;
                if (value == 0 || value == 3)
                {
                    dateTimeHoraIngreso.Enabled = false;
                    dateTimeHoraSalida.Enabled = false;
                    checkBoxLunes.Enabled = false;
                    checkBoxMartes.Enabled = false;
                    checkBoxMiercoles.Enabled = false;
                    checkBoxJueves.Enabled = false;
                    checkBoxViernes.Enabled = false;
                    checkBoxSabado.Enabled = false;
                    checkBoxDomingo.Enabled = false;


                }
                else
                {
                    dateTimeHoraIngreso.Enabled = true;
                    dateTimeHoraSalida.Enabled = true;
                    checkBoxLunes.Enabled = true;
                    checkBoxMartes.Enabled = true;
                    checkBoxMiercoles.Enabled = true;
                    checkBoxJueves.Enabled = true;
                    checkBoxViernes.Enabled = true;
                    checkBoxSabado.Enabled = true;
                    checkBoxDomingo.Enabled = true;

                }
            }
        }
        public int TipoDeVehiculo
        {
            get { return comboBoxTipoVehiculo.SelectedIndex; }
            set { comboBoxTipoVehiculo.SelectedIndex = value; }
        }

        public bool ModoDesarrollo
        {
            get { return modoDesarrollo; }
            set
            {
                modoDesarrollo = value;
                lblAltaVehiculo.Text = "MODIFICAR VEHÍCULOS";

                textBoxBordesRedondeadosCedulaCliente.Enabled = false;
                textBoxBordesRedondeadosMatricula.Enabled = false;
                textBoxBordesRedondeadosNombreCliente.Enabled = false;
                textBoxBordesRedondeadosPlaza.Enabled = false;
                dateTimeHoraIngreso.Enabled = false;
                dateTimeHoraSalida.Enabled = false;
                checkBoxLunes.Enabled = false;
                checkBoxMartes.Enabled = false;
                checkBoxMiercoles.Enabled = false;
                checkBoxJueves.Enabled = false;
                checkBoxViernes.Enabled = false;
                checkBoxSabado.Enabled = false;
                checkBoxDomingo.Enabled = false;


                if (comboBoxTipoCliente.SelectedIndex == 0 || comboBoxTipoCliente.SelectedIndex == 3)
                {
                    dateTimeHoraIngreso.Enabled = false;
                    dateTimeHoraSalida.Enabled = false;
                    checkBoxLunes.Enabled = false;
                    checkBoxMartes.Enabled = false;
                    checkBoxMiercoles.Enabled = false;
                    checkBoxJueves.Enabled = false;
                    checkBoxViernes.Enabled = false;
                    checkBoxSabado.Enabled = false;
                    checkBoxDomingo.Enabled = false;


                }
                else
                {
                    dateTimeHoraIngreso.Enabled = false;
                    dateTimeHoraSalida.Enabled = false;
                    checkBoxLunes.Enabled = false;
                    checkBoxMartes.Enabled = false;
                    checkBoxMiercoles.Enabled = false;
                    checkBoxJueves.Enabled = false;
                    checkBoxViernes.Enabled = false;
                    checkBoxSabado.Enabled = false;
                    checkBoxDomingo.Enabled = false;

                }

            }
        }

    }
}
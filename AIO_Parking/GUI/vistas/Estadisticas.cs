using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace AIO_Parking.GUI.vistas
{
    public partial class Estadisticas : Form
    {
        private Logica.Estadisticas.VentasTotales _logicaVentas;
        private Logica.Estadisticas.TipoVehiculoFrecuente _logicaVehiculos;
        private Logica.Estadisticas.TipoClienteFrecuente _logicaClientes;
        private Logica.Estadisticas.LogicaEstadisticaServicios _logicaServicio;

        private Logica.Estadisticas.VentasSemanalesGrafico _logicaVentasSemanalesGrafico;
        private Logica.Estadisticas.LogicaEstadisticaTiposCliente _logicaEstadisticaTiposCliente;
        private Logica.Estadisticas.LogicaEstadisticaTiposVehiculos _logicaEstadisticaTiposVehiculos;
        private AIO_Parking_Principal AIOprincipal;

        #region Código bordes redondeados
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn
           (
               int nbordeIzquierdo,
               int nbordeSuperior,
               int nbordeDerecho,
               int nbordeInferior,
               int nWidthEllipse,
               int nHeightEllipse
           );
        #endregion
        public Estadisticas(AIO_Parking_Principal AIOprincipal)
        {
            InitializeComponent();
            initComponentPersonalizado();

            _logicaVentas = new Logica.Estadisticas.VentasTotales();
            _logicaVehiculos = new Logica.Estadisticas.TipoVehiculoFrecuente();
            _logicaClientes = new Logica.Estadisticas.TipoClienteFrecuente();
            _logicaServicio = new Logica.Estadisticas.LogicaEstadisticaServicios();

            _logicaVentasSemanalesGrafico = new Logica.Estadisticas.VentasSemanalesGrafico();
            _logicaEstadisticaTiposCliente = new Logica.Estadisticas.LogicaEstadisticaTiposCliente();
            _logicaEstadisticaTiposVehiculos = new Logica.Estadisticas.LogicaEstadisticaTiposVehiculos();

            MostrarTotalVentasUltimaSemana();
            MostrarVehiculoFrecuente();
            MostrarClienteFrecuente();
            MostrarServicioFrecuente();

            ConfigurarGraficoVentas();
            CargarDatosGraficoVentas();

            ConfigurarGraficoTipoCliente();
            CargarDatosGraficoTipoCliente();

            ConfigurarGraficoTipoVehiculo();
            CargarDatosGraficoTipoVehiculo();

            ConfigurarGraficoTipoServicio();
            CargarDatosGraficoTipoServicios();
            AIOprincipal = AIOprincipal;
        }

        private void ConfigurarGraficoTipoServicio()
        {
            chart1.Series.Clear();

            Series seriesServicios = new Series("Tipos de servicios")
            {
                ChartType = SeriesChartType.Bar,
                IsValueShownAsLabel = false,
            };

            chart1.Legends.Clear();
            chart1.Legends.Add(new Legend("Leyenda"));
            chart1.Legends[0].Enabled = true;

            chart1.Series.Add(seriesServicios);

            chart1.Titles.Clear();
        }

        private void CargarDatosGraficoTipoServicios()
        {
            Dictionary<int, int> cantidadServiciosPorTipo = _logicaServicio.ObtenerTipoServicio();

            Dictionary<int, Color> coloresPorServicio = new Dictionary<int, Color>
    {
        { 1, Color.Blue },
        { 2, Color.Green },
        { 3, Color.Orange },
        { 4, Color.Red },
        { 5, Color.Purple }
    };

            Series seriesServicio = chart1.Series["Tipos de servicios"];

            seriesServicio.Points.Clear();

            chart1.Legends[0].CustomItems.Clear();

            foreach (var servicio in cantidadServiciosPorTipo)
            {
                int tipoServicioAjustado = servicio.Key + 1;

                Color color = coloresPorServicio.ContainsKey(tipoServicioAjustado)
                    ? coloresPorServicio[tipoServicioAjustado]
                    : Color.Gray;

                DataPoint punto = new DataPoint
                {
                    AxisLabel = tipoServicioAjustado.ToString(),
                    YValues = new double[] { servicio.Value },
                    Color = color
                };

                seriesServicio.Points.Add(punto);

                string tipoServicio = ObtenerTipoServicio(tipoServicioAjustado - 1);
                LegendItem item = new LegendItem
                {
                    Name = $"{tipoServicioAjustado}: {tipoServicio}",
                    Color = color,
                    MarkerStyle = MarkerStyle.Square
                };

                chart1.Legends[0].CustomItems.Add(item);
            }
        }


        private void ConfigurarGraficoTipoVehiculo()
        {
            chartVehiculos.Series.Clear();

            Series seriesVehiculos = new Series("Tipos de Vehiculos")
            {
                ChartType = SeriesChartType.Pie,
                IsValueShownAsLabel = false,
            };

            chartVehiculos.Legends.Clear();
            chartVehiculos.Legends.Add(new Legend("Leyenda"));
            chartVehiculos.Legends[0].Enabled = true;

            chartVehiculos.Series.Add(seriesVehiculos);

            chartVehiculos.Titles.Clear();
        }

        private void CargarDatosGraficoTipoVehiculo()
        {
            Dictionary<int, int> cantidadVehiculosPorTipo = _logicaEstadisticaTiposVehiculos.ObtenerTiposVehiculos();

            Series seriesVehiculos = chartVehiculos.Series["Tipos de Vehiculos"];

            seriesVehiculos.Points.Clear();

            foreach (var vehiculo in cantidadVehiculosPorTipo)
            {
                DataPoint punto = new DataPoint
                {
                    AxisLabel = "",
                    YValues = new double[] { vehiculo.Value },
                    LegendText = $"{ObtenerNombreTipoVehiculo(vehiculo.Key)}: {vehiculo.Value}"
                };

                seriesVehiculos.Points.Add(punto);
            }
        }

        private string ObtenerNombreTipoVehiculo(int tipoVehiculo)
        {
            switch (tipoVehiculo)
            {
                case 0: return "Moto";
                case 1: return "Auto";
                case 2: return "Camioneta";
                case 3: return "Camión P.";
                case 4: return "Utilitario";
                default: return "Otro Tipo";
            }
        }

        private void ConfigurarGraficoTipoCliente()
        {
            chartClientes.Series.Clear();

            Series seriesVentas = new Series("Tipos de Clientes")
            {
                ChartType = SeriesChartType.Pie,
                IsValueShownAsLabel = false,
            };

            chartClientes.Legends.Clear();
            chartClientes.Legends.Add(new Legend("Leyenda"));
            chartClientes.Legends[0].Enabled = true;

            chartClientes.Series.Add(seriesVentas);

            chartClientes.Titles.Clear();
        }

        private void CargarDatosGraficoTipoCliente()
        {
            Dictionary<int, int> cantidadClientesPorTipo = _logicaEstadisticaTiposCliente.ObtenerTiposDeCliente();

            Series seriesClientes = chartClientes.Series["Tipos de Clientes"];

            seriesClientes.Points.Clear();

            foreach (var cliente in cantidadClientesPorTipo)
            {
                DataPoint punto = new DataPoint
                {
                    AxisLabel = "",
                    YValues = new double[] { cliente.Value },
                    LegendText = $"{ObtenerNombreTipoCliente(cliente.Key)}: {cliente.Value}"
                };

                seriesClientes.Points.Add(punto);
            }
        }

        private string ObtenerNombreTipoCliente(int tipoCliente)
        {
            switch (tipoCliente)
            {
                case 0: return "Eventual";
                case 1: return "Sistematico";
                case 2: return "Mensual";
                case 3: return "Extraord.";
                default: return "Otro Tipo";
            }
        }


        private void ConfigurarGraficoVentas()
        {
            chartVentas.Series.Clear();

            Series seriesVentas = new Series("Ventas")
            {
                ChartType = SeriesChartType.Spline,
                XValueType = ChartValueType.Date,
                YValueType = ChartValueType.Double,
                BorderWidth = 3

            };

            chartVentas.Legends.Clear();


            chartVentas.Series.Add(seriesVentas);
            chartVentas.ChartAreas[0].AxisX.Title = "Fecha";
            chartVentas.ChartAreas[0].AxisY.Title = "Total Ventas";
            chartVentas.ChartAreas[0].AxisX.Interval = 1;
            chartVentas.ChartAreas[0].AxisX.LabelStyle.Format = "dd";
        }

        private void CargarDatosGraficoVentas()
        {
            Dictionary<DateTime, decimal> ventasPorDia = _logicaVentasSemanalesGrafico.ObtenerVentasPorDiaUltimaSemana();
            Series seriesVentas = chartVentas.Series["Ventas"];

            seriesVentas.Points.Clear();

            foreach (var venta in ventasPorDia)
            {
                DataPoint punto = new DataPoint();
                punto.SetValueXY(venta.Key, venta.Value);
                seriesVentas.Points.Add(punto);
            }
        }


        private void MostrarTotalVentasUltimaSemana()
        {
            decimal totalVentas = _logicaVentas.ObtenerTotalVentasUltimaSemana();

            if (totalVentas >= 0)
            {
                label11.Text = $"{totalVentas:C}";
            }
            else
            {
                label11.Text = "-";
            }
        }

        private void MostrarVehiculoFrecuente()
        {
            int tipoVehiculo = _logicaVehiculos.ObtenerTipoVehiculoFrecuente();

            string tipoVehiculoTexto = ObtenerNombreTipoVehiculo(tipoVehiculo);
            label6.Text = tipoVehiculoTexto;
        }

        private void MostrarClienteFrecuente()
        {
            int tipoCliente = _logicaClientes.ObtenerTipoClienteFrecuente();

            string tipoClienteTexto = ObtenerNombreTipoCliente(tipoCliente);
            label4.Text = tipoClienteTexto;
        }

        private void MostrarServicioFrecuente()
        {
            int tipoServicio = _logicaServicio.ObtenerTipoServiciorecuente();

            string tipoServTexto = ObtenerTipoServicio(tipoServicio);
            label2.Text = tipoServTexto;
        }

        private string ObtenerTipoServicio(int tipoServicio)
        {
            switch (tipoServicio + 1)
            {
                case 1: return "Parking";
                case 2: return "Lavado";
                case 3: return "Alineacion";
                case 4: return "Balanceo";
                default: return "Otro Tipo";
            }
        }

        private void initComponentPersonalizado()
        {
            panel.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panel.Width, panel.Height, 10, 10));
            panelBorde3.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panelBorde3.Width, panelBorde3.Height, 10, 10));
            panel.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panel.Width, panel.Height, 10, 10));

            panel3.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panel3.Width, panel3.Height, 10, 10));
            panel8.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panel8.Width, panel8.Height, 10, 10));

            panel4.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panel4.Width, panel4.Height, 10, 10));
            panel5.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panel5.Width, panel5.Height, 10, 10));


            panel11.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panel11.Width, panel11.Height, 10, 10));
            panel12.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panel12.Width, panel12.Height, 10, 10));

            panel14.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panel14.Width, panel14.Height, 10, 10));
            panel15.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panel15.Width, panel15.Height, 10, 10));

            panel18.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panel18.Width, panel18.Height, 10, 10));
            panel19.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panel19.Width, panel19.Height, 10, 10));

            panel10.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panel10.Width, panel10.Height, 10, 10));
            panel16.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, panel16.Width, panel16.Height, 10, 10));
        }

        private void timerFechaActual_Tick(object sender, EventArgs e)
        {
            lblFechaActual.Text = DateTime.Now.ToString("dddd, d 'de' MMMM 'de' yyyy");
        }

    }
}

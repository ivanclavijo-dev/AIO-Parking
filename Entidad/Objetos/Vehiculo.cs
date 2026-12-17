using System;
using System.Collections.Generic;

namespace Entidad.Objetos
{
    public class Vehiculo
    {
        private string matricula;
        private string marca;
        private string modelo;
        private int tipoVehiculo;
        private int tipoCliente;
        private int estadoVehiculo;
        private TimeSpan entradaEstimada;
        private TimeSpan salidaEstimada;
        private List<int> diasSemana;
        private int plazaAsignada;
        private Cliente cliente;

        public Vehiculo(string matricula, string marca, string modelo, int tipoVehiculo, int tipoCliente, int estadoVehiculo, TimeSpan entradaEstimada, TimeSpan salidaEstimada, List<int> diasSemana, int plazaAsignada, Cliente cliente)
        {
            this.matricula = matricula;
            this.marca = marca;
            this.modelo = modelo;
            this.tipoVehiculo = tipoVehiculo;
            this.tipoCliente = tipoCliente;
            this.estadoVehiculo = estadoVehiculo;
            this.entradaEstimada = entradaEstimada;
            this.salidaEstimada = salidaEstimada;
            this.diasSemana = diasSemana;
            this.plazaAsignada = plazaAsignada;
            this.cliente = cliente;
        }

        public Vehiculo(string matricula, string marca, string modelo, int tipoVehiculo, int tipoCliente, Cliente cliente)
        {
            this.Matricula = matricula;
            this.Marca = marca;
            this.Modelo = modelo;
            this.TipoVehiculo = tipoVehiculo;
            this.TipoCliente = tipoCliente;
            this.Cliente = cliente;
        }
        public Vehiculo(string matricula, string marca, string modelo, int tipoVehiculo, int tipoCliente)
        {
            this.Matricula = matricula;
            this.Marca = marca;
            this.Modelo = modelo;
            this.TipoVehiculo = tipoVehiculo;
            this.TipoCliente = tipoCliente;
        }

        public Vehiculo(string matricula, string marca, string modelo, int tipoVehiculo, int tipoCliente, int estadoVehiculo)
        {
            this.Matricula = matricula;
            this.Marca = marca;
            this.Modelo = modelo;
            this.TipoVehiculo = tipoVehiculo;
            this.EstadoVehiculo = estadoVehiculo;
            this.TipoCliente = tipoCliente;
        }

        public Vehiculo(string matricula, Cliente cliente)
        {
            this.Matricula = matricula;
            this.Cliente = cliente;
        }

        public string Matricula
        {
            get { return matricula; }
            set { matricula = value; }
        }
        public string Marca
        {
            get { return marca; }
            set { marca = value; }
        }
        public string Modelo
        {
            get { return modelo; }
            set { modelo = value; }
        }
        public int TipoVehiculo
        {
            get { return tipoVehiculo; }
            set { tipoVehiculo = value; }
        }
        public int TipoCliente
        {
            get { return tipoCliente; }
            set { tipoCliente = value; }
        }
        public int EstadoVehiculo
        {
            get { return estadoVehiculo; }
            set { estadoVehiculo = value; }
        }
        public TimeSpan EntradaEstimada
        {
            get { return entradaEstimada; }
            set { entradaEstimada = value; }
        }
        public TimeSpan SalidaEstimada
        {
            get { return salidaEstimada; }
            set { salidaEstimada = value; }
        }
        public List<int> DiasSemana
        {
            get { return diasSemana; }
            set { diasSemana = value; }
        }
        public int PlazaAsignada
        {
            get { return plazaAsignada; }
            set { plazaAsignada = value; }
        }
        public Cliente Cliente
        {
            get { return cliente; }
            set { cliente = value; }
        }
    }
}
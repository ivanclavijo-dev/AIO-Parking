namespace DTO.ObjetosDTO
{
    public class VehiculoDTO
    {
        private string matricula;
        private string marca;
        private string modelo;
        private int tipoVehiculo;
        private int tipoCliente;
        private ClienteDTOCompleto cliente;
        private int estadoVehiculo;

        public VehiculoDTO(string matricula, string marca, string modelo, int tipoVehiculo, int tipoCliente, int estadoVehiculo, ClienteDTOCompleto cliente)
        {
            this.matricula = matricula;
            this.marca = marca;
            this.modelo = modelo;
            this.tipoVehiculo = tipoVehiculo;
            this.tipoCliente = tipoCliente;
            this.cliente = cliente;
            this.estadoVehiculo = estadoVehiculo;
        }
        public VehiculoDTO(string matricula, string marca, string modelo, int tipoVehiculo, int tipoCliente, ClienteDTOCompleto cliente)
        {
            this.matricula = matricula;
            this.marca = marca;
            this.modelo = modelo;
            this.tipoVehiculo = tipoVehiculo;
            this.tipoCliente = tipoCliente;
            this.cliente = cliente;
        }

        public string Matricula
        {
            get { return matricula; }
        }
        public string Marca
        {
            get { return marca; }
        }
        public string Modelo
        {
            get { return modelo; }
        }
        public int TipoVehiculo
        {
            get { return tipoVehiculo; }
        }
        public int TipoCliente
        {
            get { return tipoCliente; }
        }
        public ClienteDTOCompleto Cliente
        {
            get { return cliente; }
        }
        public int EstadoVehiculo
        {
            get { return estadoVehiculo; }
        }

    }
}

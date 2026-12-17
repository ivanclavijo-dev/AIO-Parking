namespace Entidad.Objetos
{
    public class Neumatico
    {
        private int idNeumatico;
        private string modelo;
        private int rodado;
        private int perfil;
        private int ancho;
        private int stock;
        private int marca;
        private string rutaImagen;
        private Servicio servicio;


        public Neumatico(int idNeumatico, int marca, string modelo, int rodado, int perfil, int ancho, int stock)
        {
            this.idNeumatico = idNeumatico;
            this.rodado = rodado;
            this.perfil = perfil;
            this.ancho = ancho;
            this.stock = stock;
            this.marca = marca;
            this.modelo = modelo;
        }
        public Neumatico(int idNeumatico, int marca, string modelo, int rodado, int perfil, int ancho, Servicio servicio, int stock)
        {
            this.idNeumatico = idNeumatico;
            this.rodado = rodado;
            this.perfil = perfil;
            this.ancho = ancho;
            this.stock = stock;
            this.marca = marca;
            this.servicio = servicio;
        }
        public Neumatico(int idNeumatico, string modelo, int rodado, int perfil, int ancho, int stock, int marca, string rutaImagen, Servicio servicio)
        {
            this.idNeumatico = idNeumatico;
            this.modelo = modelo;
            this.rodado = rodado;
            this.perfil = perfil;
            this.ancho = ancho;
            this.stock = stock;
            this.marca = marca;
            this.rutaImagen = rutaImagen;
            this.servicio = servicio;
        }



        public Neumatico(int idNeumatico, int rodado, int perfil, int ancho, int stock, int marca, string rutaImagen, Servicio servicio)
        {
            this.idNeumatico = idNeumatico;
            this.rodado = rodado;
            this.perfil = perfil;
            this.ancho = ancho;
            this.stock = stock;
            this.marca = marca;
            this.rutaImagen = rutaImagen;
            this.servicio = servicio;
        }

        public Neumatico(int idNeumatico, string modelo, int rodado, int perfil, int ancho, int stock, int marca, string rutaImagen)
        {
            this.idNeumatico = idNeumatico;
            this.modelo = modelo;
            this.rodado = rodado;
            this.perfil = perfil;
            this.ancho = ancho;
            this.stock = stock;
            this.marca = marca;
            this.rutaImagen = rutaImagen;
        }

        public Neumatico(string modelo, int rodado, int perfil, int ancho, int stock, int marca, string rutaImagen, Servicio servicio)
        {
            this.modelo = modelo;
            this.rodado = rodado;
            this.perfil = perfil;
            this.ancho = ancho;
            this.stock = stock;
            this.marca = marca;
            this.rutaImagen = rutaImagen;
            this.servicio = servicio;
        }

        public int IdNeumatico
        {
            get { return idNeumatico; }
            set { idNeumatico = value; }
        }

        public string Modelo
        {
            get { return modelo; }
            set { modelo = value; }
        }

        public int Rodado
        {
            get { return rodado; }
            set { rodado = value; }
        }

        public int Perfil
        {
            get { return perfil; }
            set { perfil = value; }
        }

        public int Ancho
        {
            get { return ancho; }
            set { ancho = value; }
        }

        public int Stock
        {
            get { return stock; }
            set { stock = value; }
        }

        public int Marca
        {
            get { return marca; }
            set { marca = value; }
        }

        public string RutaImagen
        {
            get { return rutaImagen; }
            set { rutaImagen = value; }
        }

        public Servicio Servicio
        {
            get { return servicio; }
            set { servicio = value; }
        }
    }
}


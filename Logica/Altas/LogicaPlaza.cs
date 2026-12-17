using DTO.ObjetosDTO;
using Entidad.Objetos;
using Logica.Validacion;
using System;

namespace Logica.Altas
{
    public class LogicaPlaza
    {
        public int altaIngresoPlaza(int idPlaza, string matricula)
        {
            Cache.CacheLogin cacheLogin = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO usuario = cacheLogin.ObtenerEmpleadoLogueadoDTO();

            Persistencia.Obtener.SQLObtenerServicio instanciaObtenerServicio = new Persistencia.Obtener.SQLObtenerServicio();
            Persistencia.Buscar.SQLBuscarVehiculo instanciaBuscarVehiculo = new Persistencia.Buscar.SQLBuscarVehiculo();
            Persistencia.Altas.SQLAltaRecibe instanciaAltaRecibe = new Persistencia.Altas.SQLAltaRecibe();

            ValidacionesGenerales validacionesGenerales = new ValidacionesGenerales();

            if (validacionesGenerales.validarConexionBD())
            {
                //Obtener el vehiculo
                Vehiculo vehiculo = instanciaBuscarVehiculo.buscarVehiculoPorMatricula(matricula, usuario.TipoEmpleado);

                if (vehiculo != null)
                {
                    if (instanciaBuscarVehiculo.buscarVehiculoEnParking(vehiculo.Matricula, usuario.TipoEmpleado) == 0)
                    {
                        //Plazas menores a 88 son de parking
                        if (idPlaza < 88)
                        {
                            Servicio servicio = instanciaObtenerServicio.obtenerDatosServicio(0, vehiculo.TipoVehiculo, usuario.TipoEmpleado);
                            if (servicio.Disponibilidad == 0)
                            {
                                DateTime fechaHoraIngreso = DateTime.Now;
                                if (instanciaAltaRecibe.altaRecibeIngreso(servicio, vehiculo, fechaHoraIngreso, usuario.TipoEmpleado) == 1)
                                {
                                    Persistencia.Altas.SQLAltaPosee instanciaSQLAltaPosee = new Persistencia.Altas.SQLAltaPosee();
                                    if (instanciaSQLAltaPosee.altaPosee(idPlaza, vehiculo.Matricula, servicio.IdServicio, fechaHoraIngreso, usuario.TipoEmpleado) == 1)
                                    {
                                        //Todo fue bien
                                        return 1;
                                    }
                                    else
                                    {
                                        //No se guardo el ingreso a la plaza
                                        return 0;
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("No se dio de alta en el ingerso");
                                    return 0;
                                }
                            }
                            else
                            {
                                //El servicio para ese vehiculo no esta disponible
                                return 5;
                            }
                        }
                        else if (idPlaza > 87 && idPlaza < 91) //Plazas mayores a 87 y menores a 91 son de lavado
                        {
                            //Servicio servicio = instanciaObtenerServicio.obtenerDatosServicio(1, vehiculo.TipoVehiculo, usuario.TipoEmpleado);
                            return 100;

                        }
                        else //Plazas mayores a 90 son de taller
                        {
                            //Servicio servicio = instanciaObtenerServicio.obtenerDatosServicio(2, vehiculo.TipoVehiculo, usuario.TipoEmpleado);
                            return 101;
                        }
                    }
                    else
                    {
                        //El vehiculo ya esta dentro del parking
                        return 4;
                    }
                }
                else
                {
                    //No existe el vehiculo
                    return 3;
                }
            }
            else
            {
                //Conexión BD salio mal
                return 2;
            }
        }

        public int altaSalidaPlaza(PlazaDTO plazaDTO)
        {
            Cache.CacheLogin cacheLogin = new Cache.CacheLogin();
            DTO.ObjetosDTO.UsuarioDTO usuario = cacheLogin.ObtenerEmpleadoLogueadoDTO();

            Persistencia.Altas.SQLAltaFacturaGeneral instanciaAltaFactura = new Persistencia.Altas.SQLAltaFacturaGeneral();
            Persistencia.Altas.SQLAltaRecibe instanciaAltaRecibe = new Persistencia.Altas.SQLAltaRecibe();
            Persistencia.Modificaciones.SQLModificarPosee instanciaModificarPosee = new Persistencia.Modificaciones.SQLModificarPosee();
            EnsambladorDTO.Ensamblador ensamblador = new EnsambladorDTO.Ensamblador();

            ValidacionesGenerales validacionesGenerales = new ValidacionesGenerales();
            Random random = new Random();
            int numFactura = random.Next();
            if (validacionesGenerales.validarConexionBD())
            {
                if (instanciaAltaFactura.altaFacturaGeneral(numFactura, (int)(plazaDTO.PrecioServicio * CalcularHoras(plazaDTO.FechaHoraIngreso, DateTime.Now)), usuario.TipoEmpleado) == 1)
                {
                    if (instanciaAltaRecibe.altaRecibeSalida(ensamblador.convertirPlazaDTOAPlaza(plazaDTO), numFactura, DateTime.Now, usuario.TipoEmpleado) == 1)
                    {
                        if (instanciaModificarPosee.modificarPosee(ensamblador.convertirPlazaDTOAPlaza(plazaDTO), usuario.TipoEmpleado) == 1)
                        {
                            return 1;
                        }
                        else
                        {
                            return 0;
                        }
                    }
                    else
                    {
                        return 0;
                    }
                }
                else
                {
                    return 0;
                }
            }
            else
            {
                return 2;
            }
        }

        public static double CalcularHoras(DateTime horaEntrada, DateTime horaSalida)
        {
            // Validar que la hora de salida no sea menor que la de entrada
            if (horaSalida < horaEntrada)
                throw new ArgumentException("La hora de salida no puede ser menor que la hora de entrada");

            // Calcular el tiempo total estacionado
            TimeSpan tiempoEstacionado = horaSalida - horaEntrada;

            // Si el tiempo es menor o igual a una hora, se cobra una hora completa
            if (tiempoEstacionado.TotalHours <= 1)
                return 1;

            // Para el tiempo después de la primera hora
            double horasAdicionales = tiempoEstacionado.TotalHours - 1;

            // Obtener la parte entera de las horas adicionales
            int horasEnterasAdicionales = (int)Math.Floor(horasAdicionales);

            // Obtener los minutos restantes como fracción de hora
            double fraccionHora = horasAdicionales - horasEnterasAdicionales;

            // Convertir la fracción a minutos (multiplicar por 60)
            double minutosRestantes = fraccionHora * 60;

            // Aplicar la lógica de fraccionamiento
            double horasAdiccionalesRedondeadas;
            if (minutosRestantes <= 15) // Hasta 15 minutos no se cobra adicional
                horasAdiccionalesRedondeadas = horasEnterasAdicionales;
            else if (minutosRestantes <= 45) // Entre 15 y 45 minutos se cobra media hora
                horasAdiccionalesRedondeadas = horasEnterasAdicionales + 0.5;
            else // Más de 45 minutos se cobra una hora completa
                horasAdiccionalesRedondeadas = horasEnterasAdicionales + 1;

            // Retornar la primera hora más las horas adicionales calculadas
            return 1 + horasAdiccionalesRedondeadas;
        }
    }
}
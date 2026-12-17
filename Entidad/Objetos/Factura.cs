using System;
using System.Collections.Generic;

public class Factura
{
    private int id;
    private int numFactura;
    private int estadoFactura;
    private int metodoDePago;
    private int precioTotal;
    private DateTime fechaHoraIngreso;
    private string matricula;
    private string nombre;
    private string apellido;
    private List<ElementoFactura> elementosFactura;

    public Factura(int id, int numFactura, int estadoFactura, int metodoDePago, int precioTotal, DateTime fechaHoraIngreso, string matricula, string nombre, string apellido, List<ElementoFactura> elementosFactura)
    {
        this.id = id;
        this.numFactura = numFactura;
        this.estadoFactura = estadoFactura;
        this.metodoDePago = metodoDePago;
        this.precioTotal = precioTotal;
        this.fechaHoraIngreso = fechaHoraIngreso;
        this.matricula = matricula;
        this.nombre = nombre;
        this.apellido = apellido;
        this.elementosFactura = elementosFactura;
    }


    // Propiedades públicas con encapsulación
    public int Id
    {
        get { return id; }
        set { id = value; }
    }

    public int NumFactura
    {
        get { return numFactura; }
        set { numFactura = value; }
    }

    public int EstadoFactura
    {
        get { return estadoFactura; }
        set { estadoFactura = value; }
    }

    public int MetodoDePago
    {
        get { return metodoDePago; }
        set { metodoDePago = value; }
    }

    public int PrecioTotal
    {
        get { return precioTotal; }
        set { precioTotal = value; }
    }

    public DateTime FechaHoraIngreso
    {
        get { return fechaHoraIngreso; }
        set { fechaHoraIngreso = value; }
    }

    public string Matricula
    {
        get { return matricula; }
        set { matricula = value; }
    }

    public string Nombre
    {
        get { return nombre; }
        set { nombre = value; }
    }

    public string Apellido
    {
        get { return apellido; }
        set { apellido = value; }
    }

    public List<ElementoFactura> ElementosFactura
    {
        get { return elementosFactura; }
        set { elementosFactura = value; }
    }
}

public class ElementoFactura
{
    private int idServicio;
    private int cantidadComprada;
    private int precioServicio;
    private int tipoServicio;

    public ElementoFactura(int idServicio, int cantidadComprada, int precioServicio, int tipoServicio)
    {
        this.idServicio = idServicio;
        this.cantidadComprada = cantidadComprada;
        this.precioServicio = precioServicio;
        this.tipoServicio = tipoServicio;
    }

    public int IdServicio
    {
        get { return idServicio; }
        set { idServicio = value; }
    }

    public int CantidadComprada
    {
        get { return cantidadComprada; }
        set { cantidadComprada = value; }
    }

    public int PrecioServicio
    {
        get { return precioServicio; }
        set { precioServicio = value; }
    }
    public int TipoServicio
    {
        get { return tipoServicio; }
        set { tipoServicio = value; }
    }
}
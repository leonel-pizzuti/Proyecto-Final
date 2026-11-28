using System;

public abstract class Mejora
{
    private readonly int precioBase;
    private readonly double factorPrecio;

    public string Nombre { get; }
    public int Nivel { get; private set; }

    public int PrecioActual
    {
        get { return (int)Math.Ceiling(precioBase * Math.Pow(factorPrecio, Nivel)); }
    }

    protected Mejora(string nombre, int precioBase, double factorPrecio)
    {
        Nombre = nombre;
        this.precioBase = precioBase;
        this.factorPrecio = factorPrecio;
    }

    public void SubirNivel()
    {
        Nivel++;
    }

    public void EstablecerNivel(int nivel)
    {
        Nivel = nivel;
    }

    public abstract string ObtenerValorActual();
}

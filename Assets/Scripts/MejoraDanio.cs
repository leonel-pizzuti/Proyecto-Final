public class MejoraDanio : Mejora
{
    private readonly int valorBase;
    private readonly int incremento;

    public int ValorActual
    {
        get { return valorBase + Nivel * incremento; }
    }

    public MejoraDanio(int valorBase, int incremento, int precioBase, double factorPrecio)
        : base("Daño", precioBase, factorPrecio)
    {
        this.valorBase = valorBase;
        this.incremento = incremento;
    }

    public override string ObtenerValorActual()
    {
        return $"{ValorActual} de daño";
    }
}

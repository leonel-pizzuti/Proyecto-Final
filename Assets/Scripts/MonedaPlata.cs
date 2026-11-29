public class MonedaPlata : Moneda
{
    public override int Valor
    {
        get { return 10; }
    }

    public MonedaPlata(Celda celda)
    {
        this.celda = celda;
    }
}

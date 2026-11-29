public class MonedaOro : Moneda
{
    public override int Valor
    {
        get { return 20; }
    }

    public MonedaOro(Celda celda)
    {
        this.celda = celda;
    }
}

public class MonedaBronce : Moneda
{
    public override int Valor
    {
        get { return 5; }
    }

    public MonedaBronce(Celda celda)
    {
        this.celda = celda;
    }
}

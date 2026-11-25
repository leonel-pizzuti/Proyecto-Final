public class MonedaBronce : Moneda
{
    public override int Valor
    {
        get { return 1; }
    }

    public MonedaBronce(Celda celda)
    {
        this.celda = celda;
    }

    public override void Colisionar(Entidad entidad)
    {
    }
}

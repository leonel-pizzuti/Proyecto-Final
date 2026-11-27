public class Jugador : Entidad
{
    public int Dinero { get; private set; }

    public override bool PuedeRecolectarMonedas
    {
        get { return true; }
    }

    public Jugador(Celda celda)
    {
        this.celda = celda;
    }

    public override void Colisionar(Entidad entidad)
    {
    }

    public override void RecibirMoneda(Moneda moneda)
    {
        Dinero += moneda.Valor;
    }

    public bool IntentarGastar(int cantidad)
    {
        if (Dinero < cantidad)
        {
            return false;
        }

        Dinero -= cantidad;
        return true;
    }
}
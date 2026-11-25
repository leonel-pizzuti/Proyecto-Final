public class ControladorMonedas
{
    public void Recolectar(Moneda moneda, Entidad recolector)
    {
        moneda.celda.RemoverEntidad(moneda);
        moneda.celda = null;
        recolector.RecibirMoneda(moneda);
    }
}

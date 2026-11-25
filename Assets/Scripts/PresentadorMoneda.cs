public abstract class PresentadorMoneda : PresentadorEntidad
{
    protected Moneda moneda;
    protected VistaMoneda vistaMoneda;

    public int ObtenerValor()
    {
        return moneda.Valor;
    }

    public void ActualizarVista()
    {
        vistaMoneda.ActualizarVista(moneda.celda.posicion);
    }
}

public class FaseTienda : IFasePartida
{
    private readonly PresentadorTienda presentador;

    public bool PermiteEntradaJugador
    {
        get { return false; }
    }

    public FaseTienda(PresentadorTienda presentador)
    {
        this.presentador = presentador;
    }

    public void Iniciar()
    {
    }

    public void Actualizar(float deltaTiempo)
    {
    }

    public void ActualizarVista()
    {
        presentador.ActualizarVista();
    }

    public void Finalizar()
    {
        presentador.Ocultar();
    }
}

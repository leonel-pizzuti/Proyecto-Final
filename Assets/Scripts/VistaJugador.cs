public class VistaJugador : VistaEntidad
{
    public VistaJugador(PresentadorJugador presentador)
    {
        presentadorEntidad = presentador;
    }

    public void MoverArriba()
    {
        ((PresentadorJugador)presentadorEntidad).MoverArriba();
    }

    public void MoverAbajo()
    {
        ((PresentadorJugador)presentadorEntidad).MoverAbajo();
    }

    public void MoverIzquierda()
    {
        ((PresentadorJugador)presentadorEntidad).MoverIzquierda();
    }

    public void MoverDerecha()
    {
        ((PresentadorJugador)presentadorEntidad).MoverDerecha();
    }
}
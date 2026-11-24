public class PresentadorJugador : PresentadorEntidad
{
    private Jugador jugador;

    public PresentadorJugador(Jugador jugador, ControladorEntidades controladorEntidades)
    {
        this.controladorEntidades = controladorEntidades;
        this.jugador = jugador;
    }

    public Posicion ObtenerPosicion()
    {
        return jugador.celda.posicion;
    }

    public void MoverArriba()
    {
        controladorEntidades.MoverEntidad(jugador, Direccion.Arriba);
    }

    public void MoverAbajo()
    {
        controladorEntidades.MoverEntidad(jugador, Direccion.Abajo);
    }

    public void MoverIzquierda()
    {
        controladorEntidades.MoverEntidad(jugador, Direccion.Izquierda);
    }

    public void MoverDerecha()
    {
        controladorEntidades.MoverEntidad(jugador, Direccion.Derecha);
    }
}
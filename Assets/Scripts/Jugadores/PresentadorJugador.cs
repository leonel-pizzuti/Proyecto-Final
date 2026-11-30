using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Jugadores
{
    public class PresentadorJugador : PresentadorEntidad
    {
        private readonly Jugador jugador;

        public PresentadorJugador(Jugador jugador, ControladorEntidades controladorEntidades)
        {
            this.controladorEntidades = controladorEntidades;
            this.jugador = jugador;
        }

        public Posicion ObtenerPosicion()
        {
            return jugador.celda.posicion;
        }

        public int ObtenerDinero()
        {
            return jugador.Dinero;
        }

        public bool MoverArriba()
        {
            return controladorEntidades.MoverEntidad(jugador, Direccion.Arriba);
        }

        public bool MoverAbajo()
        {
            return controladorEntidades.MoverEntidad(jugador, Direccion.Abajo);
        }

        public bool MoverIzquierda()
        {
            return controladorEntidades.MoverEntidad(jugador, Direccion.Izquierda);
        }

        public bool MoverDerecha()
        {
            return controladorEntidades.MoverEntidad(jugador, Direccion.Derecha);
        }
    }
}

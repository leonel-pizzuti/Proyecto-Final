using IncrementalExplosions.Jugadores;

namespace IncrementalExplosions.Partida
{
    public class PresentadorRonda
    {
        private readonly ControladorRondas controladorRondas;
        private readonly PresentadorJugador presentadorJugador;
        private readonly VistaRonda vista;

        public PresentadorRonda(ControladorRondas controladorRondas,
                                PresentadorJugador presentadorJugador,
                                VistaRonda vista)
        {
            this.controladorRondas = controladorRondas;
            this.presentadorJugador = presentadorJugador;
            this.vista = vista;
        }

        public void ActualizarVista()
        {
            vista.Mostrar(
                controladorRondas.NumeroRonda,
                controladorRondas.TiempoRestante,
                presentadorJugador.ObtenerDinero()
            );
        }
    }
}

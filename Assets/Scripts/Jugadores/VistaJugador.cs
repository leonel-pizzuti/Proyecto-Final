using UnityEngine;

using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Jugadores
{
    public class VistaJugador : VistaEntidad
    {
        private readonly PresentadorJugador presentadorJugador;
        private readonly Transform transformJugador;

        public VistaJugador(PresentadorJugador presentador, Transform transformJugador)
        {
            presentadorJugador = presentador;
            this.transformJugador = transformJugador;
        }

        public void MoverArriba()
        {
            if (presentadorJugador.MoverArriba())
            {
                ActualizarVista();
            }
        }

        public void MoverAbajo()
        {
            if (presentadorJugador.MoverAbajo())
            {
                ActualizarVista();
            }
        }

        public void MoverIzquierda()
        {
            if (presentadorJugador.MoverIzquierda())
            {
                ActualizarVista();
            }
        }

        public void MoverDerecha()
        {
            if (presentadorJugador.MoverDerecha())
            {
                ActualizarVista();
            }
        }

        public void ActualizarVista()
        {
            Posicion posicion = presentadorJugador.ObtenerPosicion();
            transformJugador.position = new Vector3(posicion.X, 0.5f, posicion.Y);
        }
    }
}

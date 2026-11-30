using System;

using IncrementalExplosions.Economia;

namespace IncrementalExplosions.Partida
{
    public class FaseTienda : IFasePartida
    {
        private readonly PresentadorTienda presentador;
        private readonly Action alIniciar;

        public bool PermiteEntradaJugador
        {
            get { return false; }
        }

        public FaseTienda(PresentadorTienda presentador, Action alIniciar)
        {
            this.presentador = presentador;
            this.alIniciar = alIniciar;
        }

        public void Iniciar()
        {
            alIniciar?.Invoke();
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
}

using System;

using IncrementalExplosions.Economia;
using IncrementalExplosions.Jugadores;

namespace IncrementalExplosions.Partida
{
    public class FaseImpuesto : IFasePartida
    {
        private readonly int monto;
        private readonly Jugador jugador;
        private readonly PresentadorImpuesto presentador;
        private readonly Action<bool> alContinuar;

        public bool PermiteEntradaJugador
        {
            get { return false; }
        }

        public FaseImpuesto(int monto,
                            Jugador jugador,
                            PresentadorImpuesto presentador,
                            Action<bool> alContinuar)
        {
            this.monto = monto;
            this.jugador = jugador;
            this.presentador = presentador;
            this.alContinuar = alContinuar;
        }

        public void Iniciar()
        {
            bool pagado = jugador.IntentarGastar(monto);
            presentador.Configurar(monto, pagado, jugador.Dinero, alContinuar);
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

using System;

using IncrementalExplosions.Trivia;

namespace IncrementalExplosions.Partida
{
    public class FaseTrivia : IFasePartida
    {
        private readonly int numeroRonda;
        private readonly int gananciasRonda;
        private readonly PresentadorTrivia presentador;
        private readonly Action alContinuar;

        public bool PermiteEntradaJugador
        {
            get { return false; }
        }

        public FaseTrivia(int numeroRonda,
                          int gananciasRonda,
                          PresentadorTrivia presentador,
                          Action alContinuar)
        {
            this.numeroRonda = numeroRonda;
            this.gananciasRonda = gananciasRonda;
            this.presentador = presentador;
            this.alContinuar = alContinuar;
        }

        public void Iniciar()
        {
            presentador.Configurar(numeroRonda, gananciasRonda, alContinuar);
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

using System;

namespace IncrementalExplosions.Partida
{
    public class FaseFinPartida : IFasePartida
    {
        private readonly bool victoria;
        private readonly int ronda;
        private readonly int dinero;
        private readonly PresentadorFinPartida presentador;
        private readonly Action alReiniciar;

        public bool Victoria
        {
            get { return victoria; }
        }

        public bool PermiteEntradaJugador
        {
            get { return false; }
        }

        public FaseFinPartida(bool victoria,
                              int ronda,
                              int dinero,
                              PresentadorFinPartida presentador,
                              Action alReiniciar)
        {
            this.victoria = victoria;
            this.ronda = ronda;
            this.dinero = dinero;
            this.presentador = presentador;
            this.alReiniciar = alReiniciar;
        }

        public void Iniciar()
        {
            presentador.Configurar(victoria, ronda, dinero, alReiniciar);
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

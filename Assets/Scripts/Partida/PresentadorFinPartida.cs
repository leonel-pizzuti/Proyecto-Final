using System;

namespace IncrementalExplosions.Partida
{
    public class PresentadorFinPartida
    {
        private readonly VistaFinPartida vista;
        private bool victoria;
        private int ronda;
        private int dinero;
        private Action alReiniciar;

        public PresentadorFinPartida(VistaFinPartida vista)
        {
            this.vista = vista;
            vista.AlReiniciar += Reiniciar;
        }

        public void Configurar(bool victoria, int ronda, int dinero, Action alReiniciar)
        {
            this.victoria = victoria;
            this.ronda = ronda;
            this.dinero = dinero;
            this.alReiniciar = alReiniciar;
        }

        public void ActualizarVista()
        {
            vista.Mostrar(victoria, ronda, dinero);
        }

        public void Ocultar()
        {
            vista.Ocultar();
        }

        private void Reiniciar()
        {
            alReiniciar?.Invoke();
        }
    }
}

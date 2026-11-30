using System;

namespace IncrementalExplosions.UI
{
    public class PresentadorMenu
    {
        private readonly VistaMenu vista;
        private readonly Func<bool> hayPartidaGuardada;
        private readonly Action alNuevaPartida;
        private readonly Action alContinuar;

        public PresentadorMenu(VistaMenu vista,
                               Func<bool> hayPartidaGuardada,
                               Action alNuevaPartida,
                               Action alContinuar)
        {
            this.vista = vista;
            this.hayPartidaGuardada = hayPartidaGuardada;
            this.alNuevaPartida = alNuevaPartida;
            this.alContinuar = alContinuar;

            vista.AlNuevaPartida += NuevaPartida;
            vista.AlContinuar += Continuar;
        }

        public void Mostrar()
        {
            vista.Mostrar(hayPartidaGuardada());
        }

        public void MostrarError(string mensaje)
        {
            vista.Mostrar(hayPartidaGuardada(), mensaje);
        }

        public void MostrarCargando(string mensaje)
        {
            vista.MostrarCargando(mensaje);
        }

        public void Ocultar()
        {
            vista.Ocultar();
        }

        private void NuevaPartida()
        {
            alNuevaPartida?.Invoke();
        }

        private void Continuar()
        {
            alContinuar?.Invoke();
        }
    }
}

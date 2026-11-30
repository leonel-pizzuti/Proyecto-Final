using System;

namespace IncrementalExplosions.UI
{
    public class GestorPausa
    {
        private readonly PresentadorPausa presentador;
        private readonly Action alVolverAlMenu;
        private bool pausado;

        public bool EstaPausado
        {
            get { return pausado; }
        }

        public GestorPausa(VistaPausa vista, Action alVolverAlMenu)
        {
            this.alVolverAlMenu = alVolverAlMenu;
            presentador = new PresentadorPausa(vista, Reanudar, VolverAlMenu);
        }

        public void Alternar()
        {
            if (pausado)
            {
                Reanudar();
                return;
            }

            Pausar();
        }

        public void Pausar()
        {
            pausado = true;
            presentador.Mostrar();
        }

        public void Reanudar()
        {
            pausado = false;
            presentador.Ocultar();
        }

        private void VolverAlMenu()
        {
            pausado = false;
            presentador.Ocultar();
            alVolverAlMenu?.Invoke();
        }
    }
}

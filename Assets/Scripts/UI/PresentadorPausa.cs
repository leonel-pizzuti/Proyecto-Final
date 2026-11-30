using System;

namespace IncrementalExplosions.UI
{
    public class PresentadorPausa
    {
        private readonly VistaPausa vista;
        private readonly Action alReanudar;
        private readonly Action alMenuPrincipal;

        public PresentadorPausa(VistaPausa vista,
                                Action alReanudar,
                                Action alMenuPrincipal)
        {
            this.vista = vista;
            this.alReanudar = alReanudar;
            this.alMenuPrincipal = alMenuPrincipal;

            vista.AlReanudar += Reanudar;
            vista.AlMenuPrincipal += MenuPrincipal;
        }

        public void Mostrar()
        {
            vista.Mostrar();
        }

        public void Ocultar()
        {
            vista.Ocultar();
        }

        private void Reanudar()
        {
            alReanudar?.Invoke();
        }

        private void MenuPrincipal()
        {
            alMenuPrincipal?.Invoke();
        }
    }
}

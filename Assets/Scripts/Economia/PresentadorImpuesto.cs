using System;

namespace IncrementalExplosions.Economia
{
    public class PresentadorImpuesto
    {
        private readonly VistaImpuesto vista;
        private int monto;
        private bool pagado;
        private int dineroRestante;
        private Action<bool> alContinuar;

        public PresentadorImpuesto(VistaImpuesto vista)
        {
            this.vista = vista;
            vista.AlContinuar += Continuar;
        }

        public void Configurar(int monto, bool pagado, int dineroRestante, Action<bool> alContinuar)
        {
            this.monto = monto;
            this.pagado = pagado;
            this.dineroRestante = dineroRestante;
            this.alContinuar = alContinuar;
        }

        public void ActualizarVista()
        {
            vista.Mostrar(monto, pagado, dineroRestante);
        }

        public void Ocultar()
        {
            vista.Ocultar();
        }

        private void Continuar()
        {
            alContinuar?.Invoke(pagado);
        }
    }
}

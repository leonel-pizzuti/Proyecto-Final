using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Monedas
{
    public abstract class PresentadorMoneda : PresentadorEntidad
    {
        protected Moneda moneda;
        protected VistaMoneda vistaMoneda;
        protected ControladorMonedas controladorMonedas;

        public int ObtenerValor()
        {
            return moneda.Valor;
        }

        public void Recolectar(Entidad recolector)
        {
            controladorMonedas.Recolectar(moneda, recolector);
            vistaMoneda.Destruir();
        }

        public void Descartar()
        {
            moneda.celda.RemoverEntidad(moneda);
            vistaMoneda.Destruir();
        }

        public void ActualizarVista()
        {
            vistaMoneda.ActualizarVista(moneda.celda.posicion);
        }

        public void ActualizarAnimacion(float deltaTiempo)
        {
            vistaMoneda.ActualizarAnimacion(deltaTiempo);
        }
    }
}

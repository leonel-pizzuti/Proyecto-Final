using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Monedas
{
    public abstract class Moneda : Entidad
    {
        protected PresentadorMoneda presentadorMoneda;

        public abstract int Valor { get; }

        public void AsignarPresentador(PresentadorMoneda presentador)
        {
            presentadorMoneda = presentador;
        }

        public void Descartar()
        {
            presentadorMoneda.Descartar();
        }

        public void ActualizarAnimacion(float deltaTiempo)
        {
            presentadorMoneda.ActualizarAnimacion(deltaTiempo);
        }

        public override void Colisionar(Entidad entidad)
        {
            if (entidad.PuedeRecolectarMonedas)
            {
                presentadorMoneda.Recolectar(entidad);
            }
        }
    }
}

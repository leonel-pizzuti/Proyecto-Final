using IncrementalExplosions.Monedas;

namespace IncrementalExplosions.Nucleo
{
    public abstract class Entidad
    {
        public Celda celda { get ; set; }

        public virtual void Colisionar(Entidad entidad)
        {
        }

        public virtual void RecibirDanio(int cantidad)
        {
        }

        public virtual void RecibirMoneda(Moneda moneda)
        {
        }

        public virtual bool PuedeRecolectarMonedas
        {
            get { return false; }
        }

        public virtual bool PuedeMoverseA(Celda celda)
        {
            return true;
        }
    }
}

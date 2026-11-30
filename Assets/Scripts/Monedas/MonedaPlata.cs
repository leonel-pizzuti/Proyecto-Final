using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Monedas
{
    public class MonedaPlata : Moneda
    {
        public override int Valor
        {
            get { return 5; }
        }

        public MonedaPlata(Celda celda)
        {
            this.celda = celda;
        }
    }
}

using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Monedas
{
    public class MonedaOro : Moneda
    {
        public override int Valor
        {
            get { return 10; }
        }

        public MonedaOro(Celda celda)
        {
            this.celda = celda;
        }
    }
}

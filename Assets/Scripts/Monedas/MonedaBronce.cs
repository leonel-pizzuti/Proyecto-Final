using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Monedas
{
    public class MonedaBronce : Moneda
    {
        public override int Valor
        {
            get { return 3; }
        }

        public MonedaBronce(Celda celda)
        {
            this.celda = celda;
        }
    }
}

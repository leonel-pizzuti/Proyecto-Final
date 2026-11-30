using System;

namespace IncrementalExplosions.Economia
{
    public class MejoraSuerte : Mejora
    {
        private readonly float valorBase;
        private readonly float incremento;
        private readonly float maximo;

        public float ValorActual
        {
            get { return Math.Min(maximo, valorBase + Nivel * incremento); }
        }

        public MejoraSuerte(float valorBase, float incremento, float maximo, int precioBase, double factorPrecio, int nivelMaximo)
            : base("Suerte", precioBase, factorPrecio, nivelMaximo)
        {
            this.valorBase = valorBase;
            this.incremento = incremento;
            this.maximo = maximo;
        }

        public override string ObtenerValorActual()
        {
            return $"{ValorActual * 100f:0} % crítico";
        }
    }
}

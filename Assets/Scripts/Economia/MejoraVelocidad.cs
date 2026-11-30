using System;

namespace IncrementalExplosions.Economia
{
    public class MejoraVelocidad : Mejora
    {
        private readonly float valorBase;
        private readonly float reduccion;
        private readonly float minimo;

        public float ValorActual
        {
            get { return Math.Max(minimo, valorBase - Nivel * reduccion); }
        }

        public MejoraVelocidad(float valorBase, float reduccion, float minimo, int precioBase, double factorPrecio, int nivelMaximo)
            : base("Velocidad", precioBase, factorPrecio, nivelMaximo)
        {
            this.valorBase = valorBase;
            this.reduccion = reduccion;
            this.minimo = minimo;
        }

        public override string ObtenerValorActual()
        {
            return $"{ValorActual:0.00} s entre explosiones";
        }
    }
}

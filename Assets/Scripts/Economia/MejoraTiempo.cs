namespace IncrementalExplosions.Economia
{
    public class MejoraTiempo : Mejora
    {
        private readonly float valorBase;
        private readonly float incremento;

        public float ValorActual
        {
            get { return valorBase + Nivel * incremento; }
        }

        public MejoraTiempo(float valorBase, float incremento, int precioBase, double factorPrecio, int nivelMaximo)
            : base("Tiempo", precioBase, factorPrecio, nivelMaximo)
        {
            this.valorBase = valorBase;
            this.incremento = incremento;
        }

        public override string ObtenerValorActual()
        {
            return $"{ValorActual:0} s de ronda";
        }
    }
}

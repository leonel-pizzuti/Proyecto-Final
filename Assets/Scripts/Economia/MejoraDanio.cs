namespace IncrementalExplosions.Economia
{
    public class MejoraDanio : Mejora
    {
        private readonly int valorBase;
        private readonly int incremento;

        public int ValorActual
        {
            get { return valorBase + Nivel * incremento; }
        }

        public MejoraDanio(int valorBase, int incremento, int precioBase, double factorPrecio, int nivelMaximo)
            : base("Daño", precioBase, factorPrecio, nivelMaximo)
        {
            this.valorBase = valorBase;
            this.incremento = incremento;
        }

        public override string ObtenerValorActual()
        {
            return $"{ValorActual} de daño";
        }
    }
}

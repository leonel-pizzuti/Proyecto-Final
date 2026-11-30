namespace IncrementalExplosions.Economia
{
    public class MejoraRadio : Mejora
    {
        private readonly int valorBase;
        private readonly int incremento;

        public int ValorActual
        {
            get { return valorBase + Nivel * incremento; }
        }

        public MejoraRadio(int valorBase, int incremento, int precioBase, double factorPrecio, int nivelMaximo)
            : base("Radio", precioBase, factorPrecio, nivelMaximo)
        {
            this.valorBase = valorBase;
            this.incremento = incremento;
        }

        public override string ObtenerValorActual()
        {
            return $"{ValorActual} casillas";
        }
    }
}

using System;

namespace IncrementalExplosions.Economia
{
    public class ProgresionImpuestos
    {
        private readonly int impuestoBase;
        private readonly double factorAumento;
        private readonly int rondasEntreCobros;

        public ProgresionImpuestos(int impuestoBase, double factorAumento, int rondasEntreCobros)
        {
            this.impuestoBase = impuestoBase;
            this.factorAumento = factorAumento;
            this.rondasEntreCobros = rondasEntreCobros;
        }

        public bool DebeCobrar(int numeroRonda)
        {
            return numeroRonda % rondasEntreCobros == 0;
        }

        public int ObtenerMonto(int numeroRonda)
        {
            int numeroCobro = numeroRonda / rondasEntreCobros;

            return (int)Math.Ceiling(impuestoBase * Math.Pow(factorAumento, numeroCobro - 1));
        }

        public int ObtenerProximoCobro(int numeroRonda)
        {
            int resto = numeroRonda % rondasEntreCobros;

            if (resto == 0)
            {
                return numeroRonda;
            }

            return numeroRonda + (rondasEntreCobros - resto);
        }
    }
}

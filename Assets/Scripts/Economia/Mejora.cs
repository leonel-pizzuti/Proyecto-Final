using System;

namespace IncrementalExplosions.Economia
{
    public abstract class Mejora
    {
        private readonly int precioBase;
        private readonly double factorPrecio;
        private readonly int nivelMaximo;

        public string Nombre { get; }
        public int Nivel { get; private set; }
        public int NivelMaximo { get { return nivelMaximo; } }
        public bool EstaAlMaximo { get { return Nivel >= nivelMaximo; } }

        public int PrecioActual
        {
            get { return (int)Math.Ceiling(precioBase * Math.Pow(factorPrecio, Nivel)); }
        }

        protected Mejora(string nombre, int precioBase, double factorPrecio, int nivelMaximo)
        {
            Nombre = nombre;
            this.precioBase = precioBase;
            this.factorPrecio = factorPrecio;
            this.nivelMaximo = nivelMaximo;
        }

        public void SubirNivel()
        {
            if (!EstaAlMaximo)
            {
                Nivel++;
            }
        }

        public void EstablecerNivel(int nivel)
        {
            Nivel = Math.Max(0, Math.Min(nivel, nivelMaximo));
        }

        public abstract string ObtenerValorActual();
    }
}

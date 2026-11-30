using System;

namespace IncrementalExplosions.Partida
{
    public class ProgresionRondas
    {
        private readonly Func<float> obtenerDuracion;
        private readonly int enemigosBasePorHorda;
        private readonly int incrementoEnemigosPorRonda;
        private readonly int maximoEnemigosPorHorda;

        public int NumeroRonda { get; private set; }

        public ProgresionRondas(Func<float> obtenerDuracion,
                                int enemigosBasePorHorda,
                                int incrementoEnemigosPorRonda,
                                int maximoEnemigosPorHorda)
        {
            this.obtenerDuracion = obtenerDuracion;
            this.enemigosBasePorHorda = enemigosBasePorHorda;
            this.incrementoEnemigosPorRonda = incrementoEnemigosPorRonda;
            this.maximoEnemigosPorHorda = maximoEnemigosPorHorda;
        }

        public void Reiniciar()
        {
            NumeroRonda = 0;
        }

        public void Avanzar()
        {
            NumeroRonda++;
        }

        public void EstablecerNumeroRonda(int numeroRonda)
        {
            NumeroRonda = numeroRonda;
        }

        public float ObtenerDuracion()
        {
            return obtenerDuracion();
        }

        public int ObtenerCantidadEnemigos()
        {
            int cantidad = enemigosBasePorHorda + (NumeroRonda - 1) * incrementoEnemigosPorRonda;
            return Math.Min(cantidad, maximoEnemigosPorHorda);
        }
    }
}

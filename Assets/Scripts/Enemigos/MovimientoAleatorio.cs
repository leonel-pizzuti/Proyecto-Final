using System;

using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public class MovimientoAleatorio : IEstrategiaMovimiento
    {
        private static readonly Direccion[] direcciones =
        {
            Direccion.Arriba,
            Direccion.Abajo,
            Direccion.Izquierda,
            Direccion.Derecha
        };

        private readonly Random random = new Random();

        public Direccion DecidirMovimiento(Enemigo enemigo)
        {
            return direcciones[random.Next(direcciones.Length)];
        }
    }
}

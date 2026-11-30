using System;
using System.Collections.Generic;

using IncrementalExplosions.Monedas;
using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public class MovimientoAvaro : IEstrategiaMovimiento
    {
        private static readonly Direccion[] direcciones =
        {
            Direccion.Arriba,
            Direccion.Abajo,
            Direccion.Izquierda,
            Direccion.Derecha
        };

        private readonly ControladorMonedas controladorMonedas;
        private readonly ControladorEntidades controladorEntidades;
        private readonly Random random = new Random();

        public MovimientoAvaro(ControladorMonedas controladorMonedas,
                               ControladorEntidades controladorEntidades)
        {
            this.controladorMonedas = controladorMonedas;
            this.controladorEntidades = controladorEntidades;
        }

        public Direccion DecidirMovimiento(Enemigo enemigo)
        {
            List<Direccion> validas = ObtenerDireccionesValidas(enemigo);

            if (validas.Count == 0)
            {
                return Direccion.Nula;
            }

            Moneda moneda = controladorMonedas.ObtenerMonedaMasCercana(enemigo.celda.posicion);

            if (moneda == null)
            {
                return validas[random.Next(validas.Count)];
            }

            return ObtenerDireccionMasCercana(validas, enemigo.celda.posicion, moneda.celda.posicion);
        }

        private List<Direccion> ObtenerDireccionesValidas(Enemigo enemigo)
        {
            List<Direccion> validas = new List<Direccion>();

            foreach (Direccion direccion in direcciones)
            {
                if (controladorEntidades.PuedeMoverEntidad(enemigo, direccion))
                {
                    validas.Add(direccion);
                }
            }

            return validas;
        }

        private Direccion ObtenerDireccionMasCercana(List<Direccion> direccionesValidas,
                                                     Posicion origen,
                                                     Posicion destino)
        {
            List<Direccion> mejores = new List<Direccion>();
            int mejorDistancia = int.MaxValue;

            foreach (Direccion direccion in direccionesValidas)
            {
                Posicion posible = new Posicion(origen.X + direccion.dx, origen.Y + direccion.dy);
                int distancia = DistanciaAlCuadrado(posible, destino);

                if (distancia < mejorDistancia)
                {
                    mejorDistancia = distancia;
                    mejores.Clear();
                    mejores.Add(direccion);
                }
                else if (distancia == mejorDistancia)
                {
                    mejores.Add(direccion);
                }
            }

            return mejores[random.Next(mejores.Count)];
        }

        private static int DistanciaAlCuadrado(Posicion a, Posicion b)
        {
            int deltaX = a.X - b.X;
            int deltaY = a.Y - b.Y;
            return deltaX * deltaX + deltaY * deltaY;
        }
    }
}

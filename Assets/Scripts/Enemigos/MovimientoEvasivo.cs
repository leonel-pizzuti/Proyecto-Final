using System;
using System.Collections.Generic;

using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public class MovimientoEvasivo : IEstrategiaMovimiento
    {
        private static readonly Direccion[] direcciones =
        {
            Direccion.Arriba,
            Direccion.Abajo,
            Direccion.Izquierda,
            Direccion.Derecha
        };

        private readonly int distanciaDeteccion;
        private readonly Func<Posicion> obtenerPosicionJugador;
        private readonly ControladorEntidades controladorEntidades;
        private readonly Random random = new Random();

        public MovimientoEvasivo(Func<Posicion> obtenerPosicionJugador,
                                 ControladorEntidades controladorEntidades)
            : this(obtenerPosicionJugador, controladorEntidades, 6)
        {
        }

        public MovimientoEvasivo(Func<Posicion> obtenerPosicionJugador,
                                 ControladorEntidades controladorEntidades,
                                 int distanciaDeteccion)
        {
            this.obtenerPosicionJugador = obtenerPosicionJugador;
            this.controladorEntidades = controladorEntidades;
            this.distanciaDeteccion = distanciaDeteccion;
        }

        public Direccion DecidirMovimiento(Enemigo enemigo)
        {
            List<Direccion> validas = ObtenerDireccionesValidas(enemigo);

            if (validas.Count == 0)
            {
                return Direccion.Nula;
            }

            Posicion posicionEnemigo = enemigo.celda.posicion;
            Posicion posicionJugador = obtenerPosicionJugador();

            if (DistanciaAlCuadrado(posicionEnemigo, posicionJugador) > distanciaDeteccion * distanciaDeteccion)
            {
                return validas[random.Next(validas.Count)];
            }

            return ObtenerDireccionMasLejana(validas, posicionEnemigo, posicionJugador);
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

        private Direccion ObtenerDireccionMasLejana(List<Direccion> direccionesValidas,
                                                    Posicion posicionEnemigo,
                                                    Posicion posicionJugador)
        {
            List<Direccion> mejores = new List<Direccion>();
            int mejorDistancia = -1;

            foreach (Direccion direccion in direccionesValidas)
            {
                int distancia = DistanciaDespuesDeMover(posicionEnemigo, direccion, posicionJugador);

                if (distancia > mejorDistancia)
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

        private static int DistanciaDespuesDeMover(Posicion posicion,
                                                   Direccion direccion,
                                                   Posicion posicionJugador)
        {
            Posicion destino = new Posicion(posicion.X + direccion.dx, posicion.Y + direccion.dy);
            return DistanciaAlCuadrado(destino, posicionJugador);
        }

        private static int DistanciaAlCuadrado(Posicion a, Posicion b)
        {
            int deltaX = a.X - b.X;
            int deltaY = a.Y - b.Y;
            return deltaX * deltaX + deltaY * deltaY;
        }
    }
}

using System;
using System.Collections.Generic;

using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Explosiones
{
    public enum FormaExplosion
    {
        Cruz,
        Cuadrada
    }

    public class Explosion : Entidad
    {
        public int Radio { get; }
        public int Danio { get; }
        public FormaExplosion Forma { get; }

        public Explosion(Celda celda, int radio, int danio, FormaExplosion forma = FormaExplosion.Cruz)
        {
            this.celda = celda;
            Radio = radio;
            Danio = danio;
            Forma = forma;
        }

        public override void Colisionar(Entidad entidad)
        {
            entidad.RecibirDanio(Danio);
        }

        public List<Posicion> ObtenerPosicionesAfectadas()
        {
            List<Posicion> posiciones = new List<Posicion>();

            foreach (Posicion desplazamiento in ObtenerDesplazamientos(Radio, Forma))
            {
                posiciones.Add(new Posicion(
                    celda.posicion.X + desplazamiento.X,
                    celda.posicion.Y + desplazamiento.Y
                ));
            }

            return posiciones;
        }

        public static List<Posicion> ObtenerDesplazamientos(int radio, FormaExplosion forma)
        {
            List<Posicion> desplazamientos = new List<Posicion>();

            desplazamientos.Add(new Posicion(0, 0));

            if (forma == FormaExplosion.Cruz)
            {
                for (int i = 1; i <= radio; i++)
                {
                    desplazamientos.Add(new Posicion(i, 0));
                    desplazamientos.Add(new Posicion(-i, 0));
                    desplazamientos.Add(new Posicion(0, i));
                    desplazamientos.Add(new Posicion(0, -i));
                }

                return desplazamientos;
            }

            for (int distancia = 1; distancia <= radio; distancia++)
            {
                for (int x = -distancia; x <= distancia; x++)
                {
                    for (int y = -distancia; y <= distancia; y++)
                    {
                        if (Math.Max(Math.Abs(x), Math.Abs(y)) != distancia)
                        {
                            continue;
                        }

                        if (distancia > 1 && Math.Abs(x) == distancia && Math.Abs(y) == distancia)
                        {
                            continue;
                        }

                        desplazamientos.Add(new Posicion(x, y));
                    }
                }
            }

            return desplazamientos;
        }
    }
}

using System;
using System.Collections.Generic;

using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public class ControladorAparicion
    {
        private const int IntentosMaximos = 100;

        private readonly Grilla grilla;
        private readonly Random random = new Random();

        public ControladorAparicion(Grilla grilla)
        {
            this.grilla = grilla;
        }

        public Celda ObtenerCeldaLibre()
        {
            for (int intento = 0; intento < IntentosMaximos; intento++)
            {
                int x = random.Next(grilla.Tamano);
                int y = random.Next(grilla.Tamano);
                Celda celda = grilla.ObtenerCelda(x, y);

                if (celda.EstaVacia())
                {
                    return celda;
                }
            }

            return null;
        }

        public List<Celda> ObtenerCeldasLibresCercanas(Posicion posicion, int cantidad)
        {
            List<Celda> celdas = new List<Celda>();
            int radioMaximo = grilla.Tamano * 2;

            for (int radio = 1; radio <= radioMaximo && celdas.Count < cantidad; radio++)
            {
                for (int x = posicion.X - radio; x <= posicion.X + radio; x++)
                {
                    for (int y = posicion.Y - radio; y <= posicion.Y + radio; y++)
                    {
                        int distancia = Math.Abs(x - posicion.X) + Math.Abs(y - posicion.Y);

                        if (distancia != radio)
                        {
                            continue;
                        }

                        Celda celda = grilla.ObtenerCelda(x, y);

                        if (celda != null && celda.EstaVacia())
                        {
                            celdas.Add(celda);

                            if (celdas.Count == cantidad)
                            {
                                return celdas;
                            }
                        }
                    }
                }
            }

            return celdas;
        }
    }
}

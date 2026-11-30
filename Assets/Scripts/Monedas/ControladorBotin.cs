using System;
using System.Collections.Generic;

using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Monedas
{
    public class ControladorBotin
    {
        private readonly Grilla grilla;

        public ControladorBotin(Grilla grilla)
        {
            this.grilla = grilla;
        }

        public List<Celda> ObtenerCeldasVaciasEnRadio(Posicion posicion, int radio)
        {
            List<Celda> celdas = new List<Celda>();

            for (int x = posicion.X - radio; x <= posicion.X + radio; x++)
            {
                for (int y = posicion.Y - radio; y <= posicion.Y + radio; y++)
                {
                    int distancia = Math.Abs(x - posicion.X) + Math.Abs(y - posicion.Y);

                    if (distancia != 0 && distancia <= radio)
                    {
                        Celda celda = grilla.ObtenerCelda(x, y);

                        if (celda != null && celda.EstaVacia())
                        {
                            celdas.Add(celda);
                        }
                    }
                }
            }

            return celdas;
        }
    }
}

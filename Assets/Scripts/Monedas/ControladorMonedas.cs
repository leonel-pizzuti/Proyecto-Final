using System.Collections.Generic;

using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Monedas
{
    public class ControladorMonedas
    {
        private readonly List<Moneda> monedas = new List<Moneda>();

        public void Registrar(Moneda moneda)
        {
            monedas.Add(moneda);
        }

        public void ActualizarAnimaciones(float deltaTiempo)
        {
            foreach (Moneda moneda in monedas)
            {
                moneda.ActualizarAnimacion(deltaTiempo);
            }
        }

        public Moneda ObtenerMonedaMasCercana(Posicion posicion)
        {
            Moneda masCercana = null;
            int mejorDistancia = int.MaxValue;

            foreach (Moneda moneda in monedas)
            {
                int distancia = DistanciaAlCuadrado(posicion, moneda.celda.posicion);

                if (distancia < mejorDistancia)
                {
                    mejorDistancia = distancia;
                    masCercana = moneda;
                }
            }

            return masCercana;
        }

        public void Recolectar(Moneda moneda, Entidad recolector)
        {
            monedas.Remove(moneda);
            moneda.celda.RemoverEntidad(moneda);
            recolector.RecibirMoneda(moneda);
        }

        private static int DistanciaAlCuadrado(Posicion a, Posicion b)
        {
            int deltaX = a.X - b.X;
            int deltaY = a.Y - b.Y;
            return deltaX * deltaX + deltaY * deltaY;
        }

        public void Limpiar()
        {
            foreach (Moneda moneda in new List<Moneda>(monedas))
            {
                moneda.Descartar();
            }

            monedas.Clear();
        }
    }
}

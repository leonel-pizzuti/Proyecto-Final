using System.Collections.Generic;

using IncrementalExplosions.Jugadores;

namespace IncrementalExplosions.Economia
{
    public class Tienda
    {
        private readonly List<Mejora> mejoras;

        public IReadOnlyList<Mejora> Mejoras
        {
            get { return mejoras; }
        }

        public Tienda(List<Mejora> mejoras)
        {
            this.mejoras = mejoras;
        }

        public bool IntentarComprar(Mejora mejora, Jugador jugador)
        {
            if (mejora.EstaAlMaximo)
            {
                return false;
            }

            if (!jugador.IntentarGastar(mejora.PrecioActual))
            {
                return false;
            }

            mejora.SubirNivel();
            return true;
        }

        public Mejora ObtenerMejora(string nombre)
        {
            foreach (Mejora actual in mejoras)
            {
                if (actual.Nombre == nombre)
                {
                    return actual;
                }
            }

            return null;
        }
    }
}

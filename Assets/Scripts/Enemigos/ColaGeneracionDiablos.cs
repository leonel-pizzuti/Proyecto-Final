using System.Collections.Generic;

using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public class ColaGeneracionDiablos
    {
        private readonly List<Posicion> posiciones = new List<Posicion>();

        public void Encolar(Posicion posicion)
        {
            posiciones.Add(posicion);
        }

        public List<Posicion> ExtraerPendientes()
        {
            List<Posicion> pendientes = new List<Posicion>(posiciones);
            posiciones.Clear();
            return pendientes;
        }

        public void Limpiar()
        {
            posiciones.Clear();
        }
    }
}

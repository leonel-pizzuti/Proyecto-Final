using System.Collections.Generic;

namespace IncrementalExplosions.Nucleo
{
    public class Celda
    {
        public Posicion posicion { get; set; }
        private readonly List<Entidad> entidades;

        public Celda(int x, int y)
        {
            posicion = new Posicion(x, y);
            entidades = new List<Entidad>();
        }

        public bool EstaVacia()
        {
            return entidades.Count == 0;
        }

        public bool Contiene(Entidad entidad)
        {
            return entidades.Contains(entidad);
        }

        public List<Entidad> ObtenerEntidades()
        {
            return new List<Entidad>(entidades);
        }

        public void AgregarEntidad(Entidad entidad)
        {
            entidades.Add(entidad);
        }

        public void RemoverEntidad(Entidad entidad)
        {
            entidades.Remove(entidad);
        }
    }
}

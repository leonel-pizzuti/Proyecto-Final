using System;
using System.Collections.Generic;

namespace IncrementalExplosions.Enemigos
{
    public class CatalogoEnemigos
    {
        private readonly List<IFabricaEnemigoUnity> fabricas;
        private readonly Random random = new Random();

        public CatalogoEnemigos(List<IFabricaEnemigoUnity> fabricas)
        {
            this.fabricas = fabricas;
        }

        public IFabricaEnemigoUnity ObtenerAleatoriaDisponible(int numeroRonda)
        {
            List<IFabricaEnemigoUnity> disponibles = new List<IFabricaEnemigoUnity>();

            foreach (IFabricaEnemigoUnity fabrica in fabricas)
            {
                if (fabrica.RondaDesde <= numeroRonda)
                {
                    disponibles.Add(fabrica);
                }
            }

            return disponibles[random.Next(disponibles.Count)];
        }
    }
}

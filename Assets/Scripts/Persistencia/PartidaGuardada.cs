using System;
using System.Collections.Generic;

namespace IncrementalExplosions.Persistencia
{
    [Serializable]
    public class PartidaGuardada
    {
        public const int VersionActual = 1;

        public int version;
        public int rondaActual;
        public int dinero;
        public int proximoImpuesto;
        public List<MejoraGuardada> mejoras = new List<MejoraGuardada>();
    }

    [Serializable]
    public class MejoraGuardada
    {
        public string nombre;
        public int nivel;
    }
}

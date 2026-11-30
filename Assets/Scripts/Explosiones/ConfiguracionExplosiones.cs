using UnityEngine;

namespace IncrementalExplosions.Explosiones
{
    public class ConfiguracionExplosiones
    {
        public float Duracion { get; }
        public GameObject PrefabBloque { get; }
        public float IntervaloMinimo { get; }
        public int RadioBoss { get; }
        public int DanioBoss { get; }
        public GameObject PrefabBoss { get; }

        public ConfiguracionExplosiones(float duracion,
                                        GameObject prefabBloque,
                                        float intervaloMinimo,
                                        int radioBoss,
                                        int danioBoss,
                                        GameObject prefabBoss)
        {
            Duracion = duracion;
            PrefabBloque = prefabBloque;
            IntervaloMinimo = intervaloMinimo;
            RadioBoss = radioBoss;
            DanioBoss = danioBoss;
            PrefabBoss = prefabBoss;
        }
    }
}

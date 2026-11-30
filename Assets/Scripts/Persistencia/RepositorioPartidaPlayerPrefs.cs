using System;
using UnityEngine;

namespace IncrementalExplosions.Persistencia
{
    public class RepositorioPartidaPlayerPrefs : IRepositorioPartida
    {
        private const string ClavePartida = "partida_guardada";

        public bool Existe
        {
            get { return PlayerPrefs.HasKey(ClavePartida); }
        }

        public bool IntentarCargar(out PartidaGuardada partida)
        {
            partida = null;

            if (!Existe)
            {
                return false;
            }

            string json = PlayerPrefs.GetString(ClavePartida);
            partida = JsonUtility.FromJson<PartidaGuardada>(json);

            return true;
        }

        public void Guardar(PartidaGuardada partida)
        {
            PlayerPrefs.SetString(ClavePartida, JsonUtility.ToJson(partida));
            PlayerPrefs.Save();
        }

        public void Eliminar()
        {
            PlayerPrefs.DeleteKey(ClavePartida);
            PlayerPrefs.Save();
        }
    }
}

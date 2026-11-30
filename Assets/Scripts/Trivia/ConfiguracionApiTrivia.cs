using System;
using UnityEngine;

namespace IncrementalExplosions.Trivia
{
    [Serializable]
    public class ConfiguracionApiTrivia
    {
        public string url;
        public string modelo = "gemini-2.5-flash";
        public string apiKey;
        public int timeoutSegundos = 20;
        public int cantidadPreguntas = 50;

        public bool TieneUrl
        {
            get { return !string.IsNullOrWhiteSpace(url); }
        }

        public static ConfiguracionApiTrivia Cargar()
        {
            TextAsset archivo = Resources.Load<TextAsset>("trivia_api_config");

            if (archivo == null)
            {
                return new ConfiguracionApiTrivia();
            }

            ConfiguracionApiTrivia configuracion =
                JsonUtility.FromJson<ConfiguracionApiTrivia>(archivo.text);

            if (configuracion == null)
            {
                return new ConfiguracionApiTrivia();
            }

            if (configuracion.timeoutSegundos <= 0)
            {
                configuracion.timeoutSegundos = 20;
            }

            if (configuracion.cantidadPreguntas <= 0)
            {
                configuracion.cantidadPreguntas = 50;
            }

            if (string.IsNullOrWhiteSpace(configuracion.modelo))
            {
                configuracion.modelo = "gemini-2.5-flash";
            }

            return configuracion;
        }
    }
}

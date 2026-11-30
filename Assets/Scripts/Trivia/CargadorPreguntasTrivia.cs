using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace IncrementalExplosions.Trivia
{
    public class CargadorPreguntasTrivia
    {
        private const string RutaBanco = "trivia_preguntas";
        private const string NombreArchivo = "trivia_preguntas.json";
        private const int CantidadPreguntas = 50;

        private static string RutaPersistente
        {
            get { return Path.Combine(Application.persistentDataPath, NombreArchivo); }
        }

    #if UNITY_EDITOR
        private static string RutaEditor
        {
            get { return Path.Combine(Application.dataPath, "Resources", NombreArchivo); }
        }
    #endif

        public BancoPreguntasTrivia Cargar()
        {
            BancoPreguntasJson banco = CargarJson();

            if (banco == null)
            {
                throw new InvalidOperationException("No se pudo cargar el banco de preguntas de trivia.");
            }

            return Convertir(banco);
        }

        public bool Guardar(BancoPreguntasJson banco)
        {
            if (banco == null)
            {
                return false;
            }

            string json = JsonUtility.ToJson(banco, true) + Environment.NewLine;

            try
            {
                File.WriteAllText(RutaPersistente, json, new UTF8Encoding(false));
            }
            catch (Exception excepcion)
            {
                Debug.LogError("No se pudo guardar el banco de preguntas: " + excepcion.Message);
                return false;
            }

    #if UNITY_EDITOR
            try
            {
                File.WriteAllText(RutaEditor, json, new UTF8Encoding(false));
            }
            catch (Exception excepcion)
            {
                Debug.LogWarning(
                    "No se pudo actualizar trivia_preguntas.json en Assets/Resources: " +
                    excepcion.Message
                );
            }
    #endif

            return true;
        }

        public static BancoPreguntasTrivia Convertir(BancoPreguntasJson banco)
        {
            List<PreguntaTrivia> preguntas = new List<PreguntaTrivia>();

            foreach (PreguntaTriviaJson pregunta in banco.preguntas)
            {
                preguntas.Add(ConvertirPregunta(pregunta));
            }

            return new BancoPreguntasTrivia(preguntas);
        }

        private static BancoPreguntasJson CargarDesdeArchivo(string ruta, string origen)
        {
            if (!File.Exists(ruta))
            {
                return null;
            }

            try
            {
                BancoPreguntasJson banco = JsonUtility.FromJson<BancoPreguntasJson>(
                    File.ReadAllText(ruta)
                );
                string error;

                if (ValidadorPreguntasTrivia.EsValido(banco, CantidadPreguntas, out error))
                {
                    return banco;
                }

                Debug.LogWarning("El banco de preguntas " + origen + " no es válido: " + error);
            }
            catch (Exception excepcion)
            {
                Debug.LogWarning(
                    "No se pudo leer el banco de preguntas " + origen + ": " + excepcion.Message
                );
            }

            return null;
        }

        private static BancoPreguntasJson CargarJson()
        {
    #if UNITY_EDITOR
            BancoPreguntasJson desdeEditor = CargarDesdeArchivo(RutaEditor, "de Assets/Resources");

            if (desdeEditor != null)
            {
                return desdeEditor;
            }
    #endif

            BancoPreguntasJson persistente = CargarDesdeArchivo(
                RutaPersistente,
                "persistente"
            );

            if (persistente != null)
            {
                return persistente;
            }

            TextAsset archivo = Resources.Load<TextAsset>(RutaBanco);

            if (archivo == null)
            {
                Debug.LogError("No se encontró el recurso " + RutaBanco + ".");
                return null;
            }

            try
            {
                BancoPreguntasJson local = JsonUtility.FromJson<BancoPreguntasJson>(archivo.text);
                string error;

                if (ValidadorPreguntasTrivia.EsValido(local, CantidadPreguntas, out error))
                {
                    return local;
                }

                Debug.LogError("El banco de preguntas local no es válido: " + error);
            }
            catch (Exception excepcion)
            {
                Debug.LogError("No se pudo leer el banco de preguntas local: " + excepcion.Message);
            }

            return null;
        }

        private static PreguntaTrivia ConvertirPregunta(PreguntaTriviaJson pregunta)
        {
            return new PreguntaTrivia(
                pregunta.texto,
                pregunta.opciones,
                pregunta.indiceCorrecto,
                pregunta.ronda
            );
        }
    }

    [Serializable]
    public class BancoPreguntasJson
    {
        public PreguntaTriviaJson[] preguntas;
    }

    [Serializable]
    public class PreguntaTriviaJson
    {
        public string texto;
        public string[] opciones;
        public int indiceCorrecto;
        public int ronda;
    }
}

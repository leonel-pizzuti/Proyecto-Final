using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace IncrementalExplosions.Trivia
{
    public class ProveedorPreguntasOpenAI : IProveedorPreguntasTrivia
    {
        private readonly ConfiguracionApiTrivia configuracion;

        public bool EstaConfigurado
        {
            get { return configuracion != null && configuracion.TieneUrl; }
        }

        public ProveedorPreguntasOpenAI(ConfiguracionApiTrivia configuracion)
        {
            this.configuracion = configuracion ?? new ConfiguracionApiTrivia();
        }

        public static ProveedorPreguntasOpenAI CrearDesdeRecursos()
        {
            return new ProveedorPreguntasOpenAI(ConfiguracionApiTrivia.Cargar());
        }

        public IEnumerator Obtener(int cantidadPreguntas,
                                  Action<BancoPreguntasJson> alExito,
                                  Action<string> alError)
        {
            if (!EstaConfigurado)
            {
                alError?.Invoke("La API de trivia no está configurada.");
                yield break;
            }

            string cuerpo = CrearCuerpo(cantidadPreguntas);

            using (UnityWebRequest solicitud = new UnityWebRequest(configuracion.url, "POST"))
            {
                solicitud.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(cuerpo));
                solicitud.downloadHandler = new DownloadHandlerBuffer();
                solicitud.SetRequestHeader("Content-Type", "application/json");
                solicitud.SetRequestHeader("Accept", "application/json");

                if (!string.IsNullOrWhiteSpace(configuracion.apiKey))
                {
                    solicitud.SetRequestHeader(
                        "Authorization",
                        "Bearer " + configuracion.apiKey.Trim()
                    );
                }

                solicitud.timeout = Mathf.Max(1, configuracion.timeoutSegundos);

                yield return solicitud.SendWebRequest();

                if (solicitud.result != UnityWebRequest.Result.Success)
                {
                    string detalle = ObtenerDetalleError(solicitud);
                    alError?.Invoke(detalle);
                    yield break;
                }

                string contenido = ExtraerContenido(solicitud.downloadHandler.text);
                string json = ExtraerJson(contenido);

                if (string.IsNullOrWhiteSpace(json))
                {
                    alError?.Invoke("La API no devolvió un JSON válido.");
                    yield break;
                }

                BancoPreguntasJson banco;

                try
                {
                    banco = JsonUtility.FromJson<BancoPreguntasJson>(json);
                }
                catch (Exception excepcion)
                {
                    alError?.Invoke("No se pudo interpretar la respuesta de la API: " + excepcion.Message);
                    yield break;
                }

                if (banco == null)
                {
                    alError?.Invoke("La API devolvió un banco de preguntas vacío.");
                    yield break;
                }

                alExito?.Invoke(banco);
            }
        }

        private string CrearCuerpo(int cantidadPreguntas)
        {
            SolicitudChat solicitud = new SolicitudChat
            {
                model = configuracion.modelo,
                temperature = 0.8f,
                max_tokens = 8000,
                messages = new[]
                {
                    new MensajeChat
                    {
                        role = "system",
                        content = "Sos un generador de preguntas de trivia. Respondés únicamente con JSON válido."
                    },
                    new MensajeChat
                    {
                        role = "user",
                        content = CrearPrompt(cantidadPreguntas)
                    }
                }
            };

            return JsonUtility.ToJson(solicitud);
        }

        private static string CrearPrompt(int cantidadPreguntas)
        {
            return "Generá exactamente " + cantidadPreguntas + " preguntas de trivia en español. " +
                   "Asigná a cada pregunta una ronda distinta del 1 al " + cantidadPreguntas + ", " +
                   "con dificultad creciente: la ronda 1 debe ser muy fácil y la ronda " +
                   cantidadPreguntas + " debe ser difícil. " +
                   "Cada pregunta debe tener exactamente 4 opciones de respuesta y un único índice correcto. " +
                   "Devolvé únicamente un objeto JSON válido, sin markdown, sin comentarios y sin texto adicional. " +
                   "El formato exacto debe ser: " +
                   "{\"preguntas\":[{\"texto\":\"Texto de la pregunta\"," +
                   "\"opciones\":[\"Opción A\",\"Opción B\",\"Opción C\",\"Opción D\"]," +
                   "\"indiceCorrecto\":0,\"ronda\":1}]}";
        }

        private static string ObtenerDetalleError(UnityWebRequest solicitud)
        {
            string respuesta = solicitud.downloadHandler != null
                ? solicitud.downloadHandler.text
                : string.Empty;

            if (!string.IsNullOrWhiteSpace(respuesta))
            {
                return "Error de la API (" + solicitud.responseCode + "): " + respuesta;
            }

            return "Error de la API (" + solicitud.responseCode + "): " + solicitud.error;
        }

        private static string ExtraerContenido(string respuesta)
        {
            if (string.IsNullOrWhiteSpace(respuesta))
            {
                return null;
            }

            RespuestaChat respuestaChat;

            try
            {
                respuestaChat = JsonUtility.FromJson<RespuestaChat>(respuesta);
            }
            catch
            {
                return respuesta;
            }

            if (respuestaChat == null ||
                respuestaChat.choices == null ||
                respuestaChat.choices.Length == 0 ||
                respuestaChat.choices[0].message == null)
            {
                return respuesta;
            }

            return respuestaChat.choices[0].message.content;
        }

        private static string ExtraerJson(string contenido)
        {
            if (string.IsNullOrWhiteSpace(contenido))
            {
                return null;
            }

            int inicio = contenido.IndexOf('{');
            int fin = contenido.LastIndexOf('}');

            if (inicio < 0 || fin <= inicio)
            {
                return null;
            }

            return contenido.Substring(inicio, fin - inicio + 1);
        }

        [Serializable]
        private class SolicitudChat
        {
            public string model;
            public MensajeChat[] messages;
            public float temperature;
            public int max_tokens;
        }

        [Serializable]
        private class MensajeChat
        {
            public string role;
            public string content;
        }

    #pragma warning disable 0649
        [Serializable]
        private class RespuestaChat
        {
            public OpcionChat[] choices;
        }

        [Serializable]
        private class OpcionChat
        {
            public MensajeChat message;
        }
    #pragma warning restore 0649
    }
}

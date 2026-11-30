using System;
using UnityEngine;

using IncrementalExplosions.Partida;
using IncrementalExplosions.UI;

namespace IncrementalExplosions.Trivia
{
    public class VistaTrivia
    {
        public event Action AlParticipar;
        public event Action AlNoParticipar;
        public event Action<int> AlResponder;
        public event Action AlContinuar;

        private GameObject panelActual;
        private string claveActual;

        public void MostrarInvitacion(int numeroRonda, int gananciasRonda, int dineroActual)
        {
            string clave = $"Invitacion|{numeroRonda}|{gananciasRonda}|{dineroActual}";
            CreadorUI creador = Iniciar(clave, "Trivia", 520f, 380f);

            if (creador == null)
            {
                return;
            }

            creador.AgregarTexto($"Ronda {numeroRonda}");
            creador.AgregarTexto($"Ganancias obtenidas en esta ronda: {gananciasRonda}");
            creador.AgregarTexto($"Dinero actual: {dineroActual}");
            creador.AgregarEspacio(10f);
            creador.AgregarTexto("Si respondés bien, duplicás las ganancias de la ronda.");
            creador.AgregarTexto("Si respondés mal, se reducen a la mitad.");
            creador.AgregarTexto("Si no participás, conservás las ganancias originales.");
            creador.AgregarEspacio(10f);
            creador.AgregarBoton("Participar", () => AlParticipar?.Invoke(), 38f);
            creador.AgregarBoton("No participar", () => AlNoParticipar?.Invoke(), 38f);
        }

        public void MostrarPregunta(int numeroRonda, int gananciasRonda, PreguntaTrivia pregunta)
        {
            string clave = pregunta == null
                ? $"PreguntaVacia|{numeroRonda}|{gananciasRonda}"
                : $"Pregunta|{numeroRonda}|{gananciasRonda}|{pregunta.Ronda}|{pregunta.Texto}";
            CreadorUI creador = Iniciar(clave, "Trivia", 620f, 520f);

            if (creador == null)
            {
                return;
            }

            if (pregunta == null)
            {
                creador.AgregarTexto($"Ronda {numeroRonda}");
                creador.AgregarTexto("No hay pregunta disponible para esta ronda.");
                return;
            }

            creador.AgregarTexto($"Ronda {numeroRonda} | Pregunta {pregunta.Ronda}/50");
            creador.AgregarTexto($"Ganancias en juego: {gananciasRonda}");
            creador.AgregarEspacio(10f);
            creador.AgregarTexto(pregunta.Texto, 100f, 18, FontStyle.Bold);
            creador.AgregarEspacio(10f);

            for (int i = 0; i < pregunta.Opciones.Count; i++)
            {
                int indice = i;
                string letra = ((char)('A' + i)).ToString();
                creador.AgregarBoton($"{letra}. {pregunta.Opciones[i]}", () => AlResponder?.Invoke(indice), 36f);
            }
        }

        public void MostrarResultado(int numeroRonda,
                                     int gananciasRonda,
                                     PreguntaTrivia pregunta,
                                     ResultadoTrivia resultado,
                                     int dineroActual)
        {
            string clave = $"Resultado|{numeroRonda}|{gananciasRonda}|{resultado}|{dineroActual}|{(pregunta == null ? 0 : pregunta.IndiceCorrecto)}";
            CreadorUI creador = Iniciar(clave, "Resultado de la trivia", 560f, 400f);

            if (creador == null)
            {
                return;
            }

            creador.AgregarTexto($"Ronda {numeroRonda}");
            creador.AgregarTexto($"Ganancias de la ronda: {gananciasRonda}");
            creador.AgregarEspacio(10f);

            if (resultado == ResultadoTrivia.Correcta)
            {
                creador.AgregarTexto($"¡Correcto! Las ganancias pasan a {gananciasRonda * 2}.");
            }
            else if (resultado == ResultadoTrivia.Incorrecta)
            {
                creador.AgregarTexto($"Incorrecto. Las ganancias pasan a {gananciasRonda / 2}.");
            }
            else
            {
                creador.AgregarTexto($"No participaste. Conservás {gananciasRonda}.");
            }

            if (pregunta != null)
            {
                creador.AgregarEspacio(10f);
                creador.AgregarTexto($"Respuesta correcta: {pregunta.Opciones[pregunta.IndiceCorrecto]}");
            }

            creador.AgregarEspacio(10f);
            creador.AgregarTexto($"Dinero disponible: {dineroActual}");
            creador.AgregarBoton("Continuar", () => AlContinuar?.Invoke(), 40f);
        }

        public void Ocultar()
        {
            FabricaUI.Destruir(panelActual);
            panelActual = null;
            claveActual = null;
        }

        private CreadorUI Iniciar(string clave, string titulo, float ancho, float alto)
        {
            if (panelActual != null && clave == claveActual)
            {
                return null;
            }

            Ocultar();
            panelActual = FabricaUI.CrearPanel(titulo, ancho, alto);
            claveActual = clave;
            return new CreadorUI(FabricaUI.ObtenerContenido(panelActual));
        }
    }
}

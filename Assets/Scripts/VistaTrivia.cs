using System;
using UnityEngine;

public class VistaTrivia
{
    public event Action AlParticipar;
    public event Action AlNoParticipar;
    public event Action<int> AlResponder;
    public event Action AlContinuar;

    private GUIStyle estiloPregunta;

    public void MostrarInvitacion(int numeroRonda, int gananciasRonda, int dineroActual)
    {
        CrearPanel("Trivia", 520f, 380f);

        GUILayout.Label($"Ronda {numeroRonda}");
        GUILayout.Label($"Ganancias obtenidas en esta ronda: {gananciasRonda}");
        GUILayout.Label($"Dinero actual: {dineroActual}");
        GUILayout.Space(10f);
        GUILayout.Label("Si respondés bien, duplicás las ganancias de la ronda.");
        GUILayout.Label("Si respondés mal, se reducen a la mitad.");
        GUILayout.Label("Si no participás, conservás las ganancias originales.");
        GUILayout.Space(10f);

        if (GUILayout.Button("Participar", GUILayout.Height(38f)))
        {
            AlParticipar?.Invoke();
        }

        if (GUILayout.Button("No participar", GUILayout.Height(38f)))
        {
            AlNoParticipar?.Invoke();
        }

        GUILayout.EndArea();
    }

    public void MostrarPregunta(int numeroRonda, int gananciasRonda, PreguntaTrivia pregunta)
    {
        CrearPanel("Trivia", 620f, 520f);

        GUILayout.Label($"Ronda {numeroRonda} | Pregunta {pregunta.Ronda}/50");
        GUILayout.Label($"Ganancias en juego: {gananciasRonda}");
        GUILayout.Space(10f);
        GUILayout.Label(pregunta.Texto, ObtenerEstiloPregunta());
        GUILayout.Space(10f);

        for (int i = 0; i < pregunta.Opciones.Count; i++)
        {
            string letra = ((char)('A' + i)).ToString();

            if (GUILayout.Button($"{letra}. {pregunta.Opciones[i]}", GUILayout.Height(36f)))
            {
                AlResponder?.Invoke(i);
            }
        }

        GUILayout.EndArea();
    }

    public void MostrarResultado(int numeroRonda,
                                 int gananciasRonda,
                                 PreguntaTrivia pregunta,
                                 ResultadoTrivia resultado,
                                 int dineroActual)
    {
        CrearPanel("Resultado de la trivia", 560f, 400f);

        GUILayout.Label($"Ronda {numeroRonda}");
        GUILayout.Label($"Ganancias de la ronda: {gananciasRonda}");
        GUILayout.Space(10f);

        if (resultado == ResultadoTrivia.Correcta)
        {
            GUILayout.Label($"¡Correcto! Las ganancias pasan a {gananciasRonda * 2}.");
        }
        else if (resultado == ResultadoTrivia.Incorrecta)
        {
            GUILayout.Label($"Incorrecto. Las ganancias pasan a {gananciasRonda / 2}.");
        }
        else
        {
            GUILayout.Label($"No participaste. Conservás {gananciasRonda}.");
        }

        if (pregunta != null)
        {
            GUILayout.Space(10f);
            GUILayout.Label($"Respuesta correcta: {pregunta.Opciones[pregunta.IndiceCorrecto]}");
        }

        GUILayout.Space(10f);
        GUILayout.Label($"Dinero disponible: {dineroActual}");
        GUILayout.FlexibleSpace();

        if (GUILayout.Button("Continuar", GUILayout.Height(40f)))
        {
            AlContinuar?.Invoke();
        }

        GUILayout.EndArea();
    }

    private void CrearPanel(string titulo, float ancho, float alto)
    {
        GUI.color = new Color(0f, 0f, 0f, 0.75f);
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        ancho = Mathf.Min(ancho, Screen.width * 0.9f);
        alto = Mathf.Min(alto, Screen.height * 0.9f);

        Rect area = new Rect(
            (Screen.width - ancho) / 2f,
            (Screen.height - alto) / 2f,
            ancho,
            alto
        );

        GUI.Box(area, titulo);
        GUILayout.BeginArea(new Rect(area.x + 20f, area.y + 30f, area.width - 40f, area.height - 50f));
    }

    private GUIStyle ObtenerEstiloPregunta()
    {
        if (estiloPregunta == null)
        {
            estiloPregunta = new GUIStyle(GUI.skin.label)
            {
                wordWrap = true,
                fontSize = 16,
                fontStyle = FontStyle.Bold
            };
        }

        return estiloPregunta;
    }
}

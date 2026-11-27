using System;
using UnityEngine;

public class VistaFinPartida
{
    public event Action AlReiniciar;

    public void Mostrar(bool victoria, int ronda, int dinero)
    {
        GUI.color = new Color(0f, 0f, 0f, 0.8f);
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        float ancho = Mathf.Min(600f, Screen.width * 0.9f);
        float alto = Mathf.Min(320f, Screen.height * 0.9f);
        Rect area = new Rect(
            (Screen.width - ancho) / 2f,
            (Screen.height - alto) / 2f,
            ancho,
            alto
        );

        string titulo = victoria ? "¡Victoria!" : "Game Over";
        GUI.Box(area, titulo);
        GUILayout.BeginArea(new Rect(area.x + 20f, area.y + 30f, area.width - 40f, area.height - 50f));

        if (victoria)
        {
            GUILayout.Label("Completaste la progresión y pagaste el último impuesto.");
        }
        else
        {
            GUILayout.Label("No pudiste pagar el impuesto exigido.");
        }

        GUILayout.Space(10f);
        GUILayout.Label($"Ronda alcanzada: {ronda}");
        GUILayout.Label($"Dinero final: {dinero}");

        GUILayout.FlexibleSpace();

        if (GUILayout.Button("Jugar de nuevo", GUILayout.Height(40f)))
        {
            AlReiniciar?.Invoke();
        }

        GUILayout.EndArea();
    }
}

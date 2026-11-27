using System;
using UnityEngine;

public class VistaImpuesto
{
    public event Action AlContinuar;

    public void Mostrar(int monto, bool pagado, int dineroRestante)
    {
        GUI.color = new Color(0f, 0f, 0f, 0.7f);
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        float ancho = Mathf.Min(600f, Screen.width * 0.9f);
        float alto = Mathf.Min(300f, Screen.height * 0.9f);
        Rect area = new Rect(
            (Screen.width - ancho) / 2f,
            (Screen.height - alto) / 2f,
            ancho,
            alto
        );

        GUI.Box(area, "Impuesto");
        GUILayout.BeginArea(new Rect(area.x + 20f, area.y + 30f, area.width - 40f, area.height - 50f));

        GUILayout.Label($"Impuesto exigido: {monto} monedas");
        GUILayout.Space(10f);

        if (pagado)
        {
            GUILayout.Label($"Impuesto pagado. Dinero restante: {dineroRestante}");
        }
        else
        {
            GUILayout.Label("No tenés dinero suficiente para pagar el impuesto.");
            GUILayout.Label("La partida termina.");
        }

        GUILayout.FlexibleSpace();

        string textoBoton = pagado ? "Continuar" : "Ver resultado";

        if (GUILayout.Button(textoBoton, GUILayout.Height(40f)))
        {
            AlContinuar?.Invoke();
        }

        GUILayout.EndArea();
    }
}

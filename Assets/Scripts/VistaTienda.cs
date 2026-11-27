using System;
using System.Collections.Generic;
using UnityEngine;

public class VistaTienda
{
    public event Action<int> AlComprar;
    public event Action AlContinuar;

    public void Mostrar(int dinero,
                        List<MejoraVista> mejoras,
                        int montoProximoImpuesto,
                        int rondasHastaProximoImpuesto)
    {
        GUI.color = new Color(0f, 0f, 0f, 0.7f);
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        float ancho = Mathf.Min(700f, Screen.width * 0.9f);
        float alto = Mathf.Min(500f, Screen.height * 0.9f);
        Rect area = new Rect(
            (Screen.width - ancho) / 2f,
            (Screen.height - alto) / 2f,
            ancho,
            alto
        );

        GUI.Box(area, "Tienda");
        GUILayout.BeginArea(new Rect(area.x + 20f, area.y + 30f, area.width - 40f, area.height - 50f));

        GUILayout.Label($"Dinero disponible: {dinero}");
        MostrarInformacionImpuesto(montoProximoImpuesto, rondasHastaProximoImpuesto);
        GUILayout.Space(10f);

        for (int i = 0; i < mejoras.Count; i++)
        {
            MejoraVista mejora = mejoras[i];

            GUILayout.BeginHorizontal();
            GUILayout.Label($"{mejora.Nombre} | Nivel {mejora.Nivel} | Actual: {mejora.ValorActual} | Precio: {mejora.Precio}");

            bool estadoAnterior = GUI.enabled;
            GUI.enabled = mejora.PuedeComprar;

            if (GUILayout.Button("Comprar", GUILayout.Width(100f)))
            {
                AlComprar?.Invoke(i);
            }

            GUI.enabled = estadoAnterior;
            GUILayout.EndHorizontal();
        }

        GUILayout.FlexibleSpace();

        if (GUILayout.Button("Comenzar siguiente ronda", GUILayout.Height(40f)))
        {
            AlContinuar?.Invoke();
        }

        GUILayout.EndArea();
    }

    private void MostrarInformacionImpuesto(int montoProximoImpuesto, int rondasHastaProximoImpuesto)
    {
        string textoRondas = rondasHastaProximoImpuesto == 1
            ? "1 ronda"
            : $"{rondasHastaProximoImpuesto} rondas";

        GUILayout.Label($"Próximo impuesto: {montoProximoImpuesto} monedas en {textoRondas}");
    }
}

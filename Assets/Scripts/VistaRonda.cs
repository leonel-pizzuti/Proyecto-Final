using UnityEngine;
using UnityEngine.UI;

public class VistaRonda
{
    private Text texto;

    public void Mostrar(int numeroRonda, float tiempoRestante, int cantidadEnemigos)
    {
        if (texto == null)
        {
            texto = FabricaUI.CrearTexto(
                FabricaUI.ObtenerLienzo().transform,
                string.Empty,
                18,
                FontStyle.Bold,
                TextAnchor.UpperLeft
            );

            RectTransform rect = texto.rectTransform;
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(10f, -10f);
            rect.sizeDelta = new Vector2(600f, 30f);
        }

        texto.text = $"Ronda {numeroRonda} | Tiempo: {tiempoRestante:0.0}s | Enemigos: {cantidadEnemigos}";
    }
}

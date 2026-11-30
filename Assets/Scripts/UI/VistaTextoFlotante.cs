using UnityEngine;
using UnityEngine.UI;

namespace IncrementalExplosions.UI
{
    public static class VistaTextoFlotante
    {
        private const float Duracion = 0.8f;
        private const float Desplazamiento = 50f;

        private static RectTransform contenedor;

        public static void Mostrar(string texto, Vector3 posicionMundo, Color color)
        {
            RectTransform contenedorActual = ObtenerContenedor();

            if (contenedorActual == null)
            {
                return;
            }

            Text textoUI = FabricaUI.CrearTexto(
                contenedorActual,
                texto,
                22,
                FontStyle.Bold,
                TextAnchor.MiddleCenter
            );

            RectTransform rect = textoUI.rectTransform;
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(200f, 50f);
            rect.anchoredPosition = Vector2.zero;
            textoUI.color = color;
            textoUI.horizontalOverflow = HorizontalWrapMode.Overflow;
            textoUI.verticalOverflow = VerticalWrapMode.Overflow;

            TextoFlotanteUI animador = textoUI.gameObject.AddComponent<TextoFlotanteUI>();
            animador.Configurar(
                textoUI,
                contenedorActual,
                posicionMundo,
                color,
                Duracion,
                Desplazamiento
            );
        }

        private static RectTransform ObtenerContenedor()
        {
            if (contenedor != null)
            {
                return contenedor;
            }

            Canvas lienzo = FabricaUI.ObtenerLienzo();

            if (lienzo == null)
            {
                return null;
            }

            GameObject objeto = new GameObject("TextosFlotantes", typeof(RectTransform));
            contenedor = objeto.GetComponent<RectTransform>();
            contenedor.SetParent(lienzo.transform, false);
            contenedor.anchorMin = Vector2.zero;
            contenedor.anchorMax = Vector2.one;
            contenedor.offsetMin = Vector2.zero;
            contenedor.offsetMax = Vector2.zero;
            contenedor.pivot = new Vector2(0.5f, 0.5f);
            contenedor.SetAsFirstSibling();
            return contenedor;
        }
    }
}

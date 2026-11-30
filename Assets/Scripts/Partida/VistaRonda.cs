using UnityEngine;
using UnityEngine.UI;

using IncrementalExplosions.UI;

namespace IncrementalExplosions.Partida
{
    public class VistaRonda
    {
        private Text textoRonda;
        private Text textoTiempo;
        private Text textoDinero;

        public void Mostrar(int numeroRonda, float tiempoRestante, int dinero)
        {
            if (textoRonda == null)
            {
                CrearBarra();
            }

            textoRonda.text = $"Ronda {numeroRonda}";
            textoTiempo.text = $"Tiempo: {tiempoRestante:0.0}s";
            textoDinero.text = $"Dinero: {dinero}";
        }

        private void CrearBarra()
        {
            GameObject barra = FabricaUI.CrearContenedor(
                "HudPartida",
                FabricaUI.ObtenerLienzo().transform
            );

            RectTransform rectBarra = barra.GetComponent<RectTransform>();
            AjustarAnchoAlMapa(rectBarra);
            rectBarra.pivot = new Vector2(0.5f, 1f);
            rectBarra.sizeDelta = new Vector2(0f, 44f);
            rectBarra.anchoredPosition = new Vector2(0f, -18f);

            Image fondo = barra.AddComponent<Image>();
            fondo.color = new Color(0.32f, 0.19f, 0.09f, 0.95f);
            fondo.raycastTarget = false;

            HorizontalLayoutGroup layout = barra.AddComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(18, 18, 8, 8);
            layout.spacing = 32f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            textoRonda = CrearEtiqueta(barra.transform, 120f);
            textoTiempo = CrearEtiqueta(barra.transform, 170f);
            textoDinero = CrearEtiqueta(barra.transform, 170f);
        }

        private void AjustarAnchoAlMapa(RectTransform rectBarra)
        {
            float xMin = 0.27f;
            float xMax = 0.78f;

            Camera camara = Camera.main;
            GameObject mapa = GameObject.Find("Mapa");
            Renderer rendererMapa = mapa != null ? mapa.GetComponent<Renderer>() : null;

            if (camara != null && rendererMapa != null)
            {
                Bounds limites = rendererMapa.bounds;
                Vector3 izquierda = new Vector3(limites.min.x, limites.center.y, limites.center.z);
                Vector3 derecha = new Vector3(limites.max.x, limites.center.y, limites.center.z);

                float xIzquierda = camara.WorldToViewportPoint(izquierda).x;
                float xDerecha = camara.WorldToViewportPoint(derecha).x;

                xMin = Mathf.Min(xIzquierda, xDerecha);
                xMax = Mathf.Max(xIzquierda, xDerecha);
            }

            rectBarra.anchorMin = new Vector2(xMin, 1f);
            rectBarra.anchorMax = new Vector2(xMax, 1f);
        }

        private Text CrearEtiqueta(Transform padre, float ancho)
        {
            Text texto = FabricaUI.CrearTexto(
                padre,
                string.Empty,
                18,
                FontStyle.Bold,
                TextAnchor.MiddleCenter,
                new Color(0.97f, 0.93f, 0.78f, 1f)
            );

            texto.horizontalOverflow = HorizontalWrapMode.Overflow;
            texto.verticalOverflow = VerticalWrapMode.Overflow;

            Shadow sombra = texto.gameObject.AddComponent<Shadow>();
            sombra.effectColor = new Color(0f, 0f, 0f, 0.5f);
            sombra.effectDistance = new Vector2(1f, -1f);

            LayoutElement elemento = texto.gameObject.AddComponent<LayoutElement>();
            elemento.minWidth = ancho;
            elemento.preferredWidth = ancho;
            elemento.flexibleWidth = 0f;
            elemento.minHeight = 24f;
            elemento.preferredHeight = 24f;
            elemento.flexibleHeight = 0f;

            return texto;
        }
    }
}

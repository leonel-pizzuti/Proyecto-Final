using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace IncrementalExplosions.UI
{
    public static class FabricaUI
    {
        private static Canvas lienzo;
        private static EventSystem evento;
        private static Font fuente;

        public static Canvas ObtenerLienzo()
        {
            if (lienzo != null)
            {
                return lienzo;
            }

            lienzo = UnityEngine.Object.FindObjectOfType<Canvas>();

            if (lienzo == null)
            {
                GameObject objeto = new GameObject("LienzoUI");
                lienzo = objeto.AddComponent<Canvas>();
                lienzo.renderMode = RenderMode.ScreenSpaceOverlay;
                lienzo.sortingOrder = 100;

                CanvasScaler escalador = objeto.AddComponent<CanvasScaler>();
                escalador.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                escalador.referenceResolution = new Vector2(1280f, 720f);
                escalador.matchWidthOrHeight = 0.5f;

                objeto.AddComponent<GraphicRaycaster>();
            }

            AsegurarEventSystem();
            return lienzo;
        }

        public static GameObject CrearPanel(string titulo, float ancho, float alto)
        {
            GameObject raiz = CrearContenedor("Ventana " + titulo, ObtenerLienzo().transform);
            Estirar(raiz.GetComponent<RectTransform>());

            GameObject oscurecimiento = CrearImagen("Fondo", raiz.transform, new Color(0f, 0f, 0f, 0.75f));
            Estirar(oscurecimiento.GetComponent<RectTransform>());

            GameObject panel = CrearImagen("Panel", raiz.transform, new Color(0.12f, 0.12f, 0.14f, 0.96f));
            RectTransform rectPanel = panel.GetComponent<RectTransform>();
            rectPanel.anchorMin = new Vector2(0.5f, 0.5f);
            rectPanel.anchorMax = new Vector2(0.5f, 0.5f);
            rectPanel.pivot = new Vector2(0.5f, 0.5f);
            rectPanel.sizeDelta = new Vector2(ancho, alto);
            rectPanel.anchoredPosition = Vector2.zero;

            Text texto = CrearTexto(panel.transform, titulo, 22, FontStyle.Bold, TextAnchor.MiddleCenter);
            RectTransform rectTitulo = texto.rectTransform;
            rectTitulo.anchorMin = new Vector2(0f, 1f);
            rectTitulo.anchorMax = new Vector2(1f, 1f);
            rectTitulo.pivot = new Vector2(0.5f, 1f);
            rectTitulo.sizeDelta = new Vector2(0f, 44f);
            rectTitulo.anchoredPosition = Vector2.zero;

            GameObject contenido = new GameObject("Contenido", typeof(RectTransform));
            contenido.transform.SetParent(panel.transform, false);
            RectTransform rectContenido = contenido.GetComponent<RectTransform>();
            rectContenido.anchorMin = Vector2.zero;
            rectContenido.anchorMax = Vector2.one;
            rectContenido.offsetMin = new Vector2(20f, 20f);
            rectContenido.offsetMax = new Vector2(-20f, -60f);

            return raiz;
        }

        public static Transform ObtenerContenido(GameObject ventana)
        {
            return ventana.transform.Find("Panel/Contenido");
        }

        public static Text CrearTexto(Transform padre,
                                      string texto,
                                      int tamano,
                                      FontStyle estilo,
                                      TextAnchor alineacion)
        {
            GameObject objeto = new GameObject("Texto");
            objeto.transform.SetParent(padre, false);

            Text textoUI = objeto.AddComponent<Text>();
            textoUI.text = texto;
            textoUI.font = ObtenerFuente();
            textoUI.fontSize = tamano;
            textoUI.fontStyle = estilo;
            textoUI.alignment = alineacion;
            textoUI.color = Color.white;
            textoUI.horizontalOverflow = HorizontalWrapMode.Wrap;
            textoUI.verticalOverflow = VerticalWrapMode.Overflow;
            textoUI.raycastTarget = false;

            return textoUI;
        }

        public static Button CrearBoton(Transform padre,
                                        string texto,
                                        Action accion,
                                        float altura,
                                        bool interactuable)
        {
            GameObject objeto = CrearImagen("Boton " + texto, padre, new Color(0.24f, 0.34f, 0.5f, 1f));

            Button boton = objeto.AddComponent<Button>();
            boton.targetGraphic = objeto.GetComponent<Image>();
            boton.interactable = interactuable;
            ConfigurarColores(boton);

            Text textoUI = CrearTexto(objeto.transform, texto, 18, FontStyle.Bold, TextAnchor.MiddleCenter);
            Estirar(textoUI.rectTransform);

            boton.onClick.AddListener(() => accion());

            return boton;
        }

        public static GameObject CrearContenedor(string nombre, Transform padre)
        {
            GameObject objeto = new GameObject(nombre, typeof(RectTransform));
            objeto.transform.SetParent(padre, false);
            return objeto;
        }

        public static void Destruir(GameObject objeto)
        {
            if (objeto == null)
            {
                return;
            }

            objeto.SetActive(false);
            UnityEngine.Object.Destroy(objeto);
        }

        private static GameObject CrearImagen(string nombre, Transform padre, Color color)
        {
            GameObject objeto = new GameObject(nombre);
            objeto.transform.SetParent(padre, false);

            Image imagen = objeto.AddComponent<Image>();
            imagen.color = color;

            return objeto;
        }

        private static void Estirar(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static Font ObtenerFuente()
        {
            if (fuente == null)
            {
                fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            return fuente;
        }

        private static void AsegurarEventSystem()
        {
            if (evento != null)
            {
                return;
            }

            evento = UnityEngine.Object.FindObjectOfType<EventSystem>();

            if (evento != null)
            {
                return;
            }

            GameObject objeto = new GameObject("EventSystem");
            evento = objeto.AddComponent<EventSystem>();
            objeto.AddComponent<StandaloneInputModule>();
        }

        private static void ConfigurarColores(Button boton)
        {
            ColorBlock colores = boton.colors;
            colores.normalColor = new Color(0.24f, 0.34f, 0.5f, 1f);
            colores.highlightedColor = new Color(0.32f, 0.45f, 0.65f, 1f);
            colores.pressedColor = new Color(0.18f, 0.26f, 0.4f, 1f);
            colores.selectedColor = colores.highlightedColor;
            colores.disabledColor = new Color(0.25f, 0.25f, 0.25f, 0.6f);
            colores.colorMultiplier = 1f;
            colores.fadeDuration = 0.1f;
            boton.colors = colores;
        }
    }
}

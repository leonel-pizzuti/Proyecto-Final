using System;
using UnityEngine;
using UnityEngine.UI;

namespace IncrementalExplosions.UI
{
    public class CreadorUI
    {
        private static readonly Color ColorTexto = new Color(0.16f, 0.1f, 0.06f, 1f);

        private readonly Transform contenido;

        public CreadorUI(Transform contenido)
        {
            this.contenido = contenido;

            VerticalLayoutGroup layout = contenido.GetComponent<VerticalLayoutGroup>();

            if (layout == null)
            {
                layout = contenido.gameObject.AddComponent<VerticalLayoutGroup>();
            }

            layout.padding = new RectOffset(6, 6, 4, 4);
            layout.spacing = 6f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
        }

        public Text AgregarTexto(string texto,
                                 float altura = 30f,
                                 int tamano = 18,
                                 FontStyle estilo = FontStyle.Normal,
                                 TextAnchor alineacion = TextAnchor.UpperLeft)
        {
            Text textoUI = FabricaUI.CrearTexto(contenido, texto, tamano, estilo, alineacion, ColorTexto);
            textoUI.horizontalOverflow = HorizontalWrapMode.Wrap;
            textoUI.verticalOverflow = VerticalWrapMode.Overflow;

            AgregarSombra(textoUI.gameObject);
            AgregarAltura(textoUI.gameObject, altura);

            return textoUI;
        }

        public Button AgregarBoton(string texto,
                                   Action accion,
                                   float altura = 40f,
                                   bool interactuable = true)
        {
            Button boton = FabricaUI.CrearBoton(contenido, texto, accion, altura, interactuable);
            AgregarAltura(boton.gameObject, altura);

            return boton;
        }

        public Button AgregarFilaBoton(string texto,
                                       string textoBoton,
                                       Action accion,
                                       bool interactuable = true)
        {
            GameObject fila = FabricaUI.CrearContenedor("Fila", contenido);

            Text etiqueta = FabricaUI.CrearTexto(
                fila.transform,
                texto,
                17,
                FontStyle.Normal,
                TextAnchor.MiddleLeft,
                ColorTexto
            );

            RectTransform rectEtiqueta = etiqueta.rectTransform;
            rectEtiqueta.anchorMin = new Vector2(0f, 0f);
            rectEtiqueta.anchorMax = new Vector2(0.72f, 1f);
            rectEtiqueta.offsetMin = new Vector2(2f, 0f);
            rectEtiqueta.offsetMax = new Vector2(-8f, 0f);
            etiqueta.horizontalOverflow = HorizontalWrapMode.Wrap;
            etiqueta.verticalOverflow = VerticalWrapMode.Truncate;

            AgregarSombra(etiqueta.gameObject);

            Button boton = FabricaUI.CrearBoton(fila.transform, textoBoton, accion, 38f, interactuable);
            RectTransform rectBoton = boton.GetComponent<RectTransform>();
            rectBoton.anchorMin = new Vector2(0.74f, 0.1f);
            rectBoton.anchorMax = new Vector2(1f, 0.9f);
            rectBoton.offsetMin = Vector2.zero;
            rectBoton.offsetMax = Vector2.zero;

            AgregarAltura(fila, 52f);

            return boton;
        }

        public void AgregarEspacio(float altura)
        {
            GameObject espacio = FabricaUI.CrearContenedor("Espacio", contenido);
            AgregarAltura(espacio, altura);
        }

        private static void AgregarAltura(GameObject objeto, float altura)
        {
            LayoutElement elemento = objeto.GetComponent<LayoutElement>();

            if (elemento == null)
            {
                elemento = objeto.AddComponent<LayoutElement>();
            }

            elemento.minHeight = altura;
            elemento.preferredHeight = altura;
            elemento.flexibleHeight = 0f;
        }

        private static void AgregarSombra(GameObject objeto)
        {
            Shadow sombra = objeto.AddComponent<Shadow>();
            sombra.effectColor = new Color(0f, 0f, 0f, 0.25f);
            sombra.effectDistance = new Vector2(1f, -1f);
        }
    }
}

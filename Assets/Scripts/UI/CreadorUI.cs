using System;
using UnityEngine;
using UnityEngine.UI;

namespace IncrementalExplosions.UI
{
    public class CreadorUI
    {
        private readonly Transform contenido;
        private float desplazamiento;

        public CreadorUI(Transform contenido)
        {
            this.contenido = contenido;
        }

        public Text AgregarTexto(string texto,
                                 float altura = 30f,
                                 int tamano = 18,
                                 FontStyle estilo = FontStyle.Normal,
                                 TextAnchor alineacion = TextAnchor.UpperLeft)
        {
            Text textoUI = FabricaUI.CrearTexto(contenido, texto, tamano, estilo, alineacion);
            Colocar(textoUI.rectTransform, altura);
            return textoUI;
        }

        public Button AgregarBoton(string texto,
                                   Action accion,
                                   float altura = 40f,
                                   bool interactuable = true)
        {
            Button boton = FabricaUI.CrearBoton(contenido, texto, accion, altura, interactuable);
            Colocar(boton.GetComponent<RectTransform>(), altura);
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
                TextAnchor.MiddleLeft
            );
            etiqueta.rectTransform.anchorMin = new Vector2(0f, 0f);
            etiqueta.rectTransform.anchorMax = new Vector2(0.72f, 1f);
            etiqueta.rectTransform.offsetMin = Vector2.zero;
            etiqueta.rectTransform.offsetMax = new Vector2(-8f, 0f);

            Button boton = FabricaUI.CrearBoton(fila.transform, textoBoton, accion, 36f, interactuable);
            RectTransform rectBoton = boton.GetComponent<RectTransform>();
            rectBoton.anchorMin = new Vector2(0.74f, 0f);
            rectBoton.anchorMax = Vector2.one;
            rectBoton.offsetMin = Vector2.zero;
            rectBoton.offsetMax = Vector2.zero;

            Colocar(fila.GetComponent<RectTransform>(), 44f);
            return boton;
        }

        public void AgregarEspacio(float altura)
        {
            desplazamiento += altura;
        }

        private void Colocar(RectTransform rect, float altura)
        {
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.offsetMin = new Vector2(0f, -desplazamiento - altura);
            rect.offsetMax = new Vector2(0f, -desplazamiento);
            desplazamiento += altura;
        }
    }
}

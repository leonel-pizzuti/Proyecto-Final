using UnityEngine;
using UnityEngine.UI;

namespace IncrementalExplosions.UI
{
    public class TextoFlotanteUI : MonoBehaviour
    {
        private Text texto;
        private RectTransform contenedor;
        private Vector3 posicionMundo;
        private Color color;
        private float duracion;
        private float desplazamiento;
        private float tiempo;
        private Camera camara;

        public void Configurar(Text texto,
                               RectTransform contenedor,
                               Vector3 posicionMundo,
                               Color color,
                               float duracion,
                               float desplazamiento)
        {
            this.texto = texto;
            this.contenedor = contenedor;
            this.posicionMundo = posicionMundo;
            this.color = color;
            this.duracion = duracion;
            this.desplazamiento = desplazamiento;
            camara = Camera.main;
            Actualizar(0f);
        }

        private void Update()
        {
            tiempo += Time.deltaTime;
            float progreso = Mathf.Clamp01(tiempo / duracion);
            Actualizar(progreso);

            if (progreso >= 1f)
            {
                Destroy(gameObject);
            }
        }

        private void Actualizar(float progreso)
        {
            if (camara == null)
            {
                camara = Camera.main;
            }

            if (camara == null || texto == null || contenedor == null)
            {
                return;
            }

            Vector3 puntoPantalla = camara.WorldToScreenPoint(posicionMundo);

            if (puntoPantalla.z < 0f)
            {
                texto.enabled = false;
                return;
            }

            texto.enabled = true;

            Vector2 puntoConDesplazamiento = new Vector2(
                puntoPantalla.x,
                puntoPantalla.y + progreso * desplazamiento
            );
            Vector2 puntoLocal;

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                contenedor,
                puntoConDesplazamiento,
                null,
                out puntoLocal
            );

            texto.rectTransform.anchoredPosition = puntoLocal;

            Color colorActual = color;
            colorActual.a = 1f - progreso;
            texto.color = colorActual;
        }
    }
}

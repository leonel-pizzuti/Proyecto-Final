using System;
using UnityEngine;

namespace IncrementalExplosions.UI
{
    public class VistaPausa
    {
        public event Action AlReanudar;
        public event Action AlMenuPrincipal;

        private GameObject panelActual;
        private string claveActual;

        public void Mostrar()
        {
            const string clave = "Pausa";
            CreadorUI creador = Iniciar(clave, "Pausa", 520f, 340f);

            if (creador == null)
            {
                return;
            }

            creador.AgregarTexto(
                "Partida en pausa.",
                36f,
                18,
                FontStyle.Normal,
                TextAnchor.MiddleCenter
            );
            creador.AgregarEspacio(10f);
            creador.AgregarBoton("Reanudar", () => AlReanudar?.Invoke(), 44f);
            creador.AgregarBoton("Menu principal", () => AlMenuPrincipal?.Invoke(), 44f);
        }

        public void Ocultar()
        {
            FabricaUI.Destruir(panelActual);
            panelActual = null;
            claveActual = null;
        }

        private CreadorUI Iniciar(string clave, string titulo, float ancho, float alto)
        {
            if (panelActual != null && clave == claveActual)
            {
                return null;
            }

            Ocultar();
            panelActual = FabricaUI.CrearPanel(titulo, ancho, alto);
            claveActual = clave;
            return new CreadorUI(FabricaUI.ObtenerContenido(panelActual));
        }
    }
}

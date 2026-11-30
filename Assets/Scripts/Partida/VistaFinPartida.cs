using System;
using UnityEngine;

using IncrementalExplosions.UI;

namespace IncrementalExplosions.Partida
{
    public class VistaFinPartida
    {
        public event Action AlReiniciar;

        private GameObject panelActual;
        private string claveActual;

        public void Mostrar(bool victoria, int ronda, int dinero)
        {
            string clave = $"Fin|{victoria}|{ronda}|{dinero}";
            string titulo = victoria ? "¡Victoria!" : "Game Over";
            CreadorUI creador = Iniciar(clave, titulo, 600f, 320f);

            if (creador == null)
            {
                return;
            }

            if (victoria)
            {
                creador.AgregarTexto("Completaste la progresión y pagaste el último impuesto.");
            }
            else
            {
                creador.AgregarTexto("No pudiste pagar el impuesto exigido.");
            }

            creador.AgregarEspacio(10f);
            creador.AgregarTexto($"Ronda alcanzada: {ronda}");
            creador.AgregarTexto($"Dinero final: {dinero}");
            creador.AgregarBoton("Jugar de nuevo", () => AlReiniciar?.Invoke(), 40f);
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

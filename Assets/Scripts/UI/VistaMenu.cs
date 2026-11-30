using System;
using UnityEngine;

namespace IncrementalExplosions.UI
{
    public class VistaMenu
    {
        public event Action AlNuevaPartida;
        public event Action AlContinuar;

        private GameObject panelActual;
        private string claveActual;

        public void Mostrar(bool hayPartidaGuardada)
        {
            Mostrar(hayPartidaGuardada, string.Empty);
        }

        public void Mostrar(bool hayPartidaGuardada, string mensaje)
        {
            string clave = $"Menu|{hayPartidaGuardada}|{mensaje}";
            CreadorUI creador = Iniciar(clave, "Incremental Explosions", 620f, 420f);

            if (creador == null)
            {
                return;
            }

            creador.AgregarTexto(
                "Sobreviví, explotá enemigos y administrá tus monedas.",
                50f,
                18,
                FontStyle.Normal,
                TextAnchor.MiddleCenter
            );

            if (!string.IsNullOrEmpty(mensaje))
            {
                creador.AgregarTexto(mensaje, 34f, 16, FontStyle.Bold, TextAnchor.MiddleCenter);
            }

            creador.AgregarTexto(
                hayPartidaGuardada
                    ? "Hay una partida guardada disponible."
                    : "No hay partida guardada.",
                30f,
                16,
                FontStyle.Normal,
                TextAnchor.MiddleCenter
            );
            creador.AgregarEspacio(10f);
            creador.AgregarBoton("Nueva partida", () => AlNuevaPartida?.Invoke(), 44f);
            creador.AgregarBoton("Continuar partida", () => AlContinuar?.Invoke(), 44f, hayPartidaGuardada);
        }

        public void MostrarCargando(string mensaje)
        {
            string clave = $"Cargando|{mensaje}";
            CreadorUI creador = Iniciar(clave, "Incremental Explosions", 620f, 420f);

            if (creador == null)
            {
                return;
            }

            creador.AgregarTexto(
                mensaje,
                60f,
                18,
                FontStyle.Bold,
                TextAnchor.MiddleCenter
            );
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

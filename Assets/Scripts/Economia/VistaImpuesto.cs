using System;
using UnityEngine;

using IncrementalExplosions.UI;

namespace IncrementalExplosions.Economia
{
    public class VistaImpuesto
    {
        public event Action AlContinuar;

        private GameObject panelActual;
        private string claveActual;

        public void Mostrar(int monto, bool pagado, int dineroRestante)
        {
            string clave = $"Impuesto|{monto}|{pagado}|{dineroRestante}";
            CreadorUI creador = Iniciar(clave, "Impuesto", 680f, 340f);

            if (creador == null)
            {
                return;
            }

            creador.AgregarTexto($"Impuesto exigido: {monto} monedas");
            creador.AgregarEspacio(10f);

            if (pagado)
            {
                creador.AgregarTexto($"Impuesto pagado. Dinero restante: {dineroRestante}");
            }
            else
            {
                creador.AgregarTexto("No tenés dinero suficiente para pagar el impuesto.");
                creador.AgregarTexto("La partida termina.");
            }

            string textoBoton = pagado ? "Continuar" : "Ver resultado";
            creador.AgregarBoton(textoBoton, () => AlContinuar?.Invoke(), 40f);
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

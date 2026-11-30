using System;
using System.Collections.Generic;
using UnityEngine;

using IncrementalExplosions.UI;

namespace IncrementalExplosions.Economia
{
    public class VistaTienda
    {
        public event Action<int> AlComprar;
        public event Action AlContinuar;

        private GameObject panelActual;
        private string claveActual;

        public void Mostrar(int dinero,
                            List<MejoraVista> mejoras,
                            int montoProximoImpuesto,
                            int rondasHastaProximoImpuesto)
        {
            string clave = $"Tienda|{dinero}|{montoProximoImpuesto}|{rondasHastaProximoImpuesto}";

            foreach (MejoraVista mejora in mejoras)
            {
                clave += $"|{mejora.Nombre}|{mejora.Nivel}|{mejora.ValorActual}|{mejora.Precio}|{mejora.PuedeComprar}";
            }

            CreadorUI creador = Iniciar(clave, "Tienda", 700f, 500f);

            if (creador == null)
            {
                return;
            }

            creador.AgregarTexto($"Dinero disponible: {dinero}");

            string textoRondas = rondasHastaProximoImpuesto == 1
                ? "1 ronda"
                : $"{rondasHastaProximoImpuesto} rondas";
            creador.AgregarTexto($"Próximo impuesto: {montoProximoImpuesto} monedas en {textoRondas}");
            creador.AgregarEspacio(10f);

            for (int i = 0; i < mejoras.Count; i++)
            {
                MejoraVista mejora = mejoras[i];
                int indice = i;
                string precio = mejora.EstaAlMaximo ? "MAX" : mejora.Precio.ToString();
                string etiquetaBoton = mejora.EstaAlMaximo ? "Máximo" : "Comprar";
                string texto = $"{mejora.Nombre} | Nivel {mejora.Nivel} | Actual: {mejora.ValorActual} | Precio: {precio}";
                creador.AgregarFilaBoton(texto, etiquetaBoton, () => AlComprar?.Invoke(indice), mejora.PuedeComprar);
            }

            creador.AgregarBoton("Comenzar siguiente ronda", () => AlContinuar?.Invoke(), 40f);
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

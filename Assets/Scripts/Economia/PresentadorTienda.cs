using System;
using System.Collections.Generic;

using IncrementalExplosions.Jugadores;

namespace IncrementalExplosions.Economia
{
    public class PresentadorTienda
    {
        private readonly Tienda tienda;
        private readonly Jugador jugador;
        private readonly ProgresionImpuestos progresionImpuestos;
        private readonly Func<int> obtenerRondaActual;
        private readonly VistaTienda vista;
        private readonly Action alContinuar;

        public PresentadorTienda(Tienda tienda,
                                 Jugador jugador,
                                 ProgresionImpuestos progresionImpuestos,
                                 Func<int> obtenerRondaActual,
                                 VistaTienda vista,
                                 Action alContinuar)
        {
            this.tienda = tienda;
            this.jugador = jugador;
            this.progresionImpuestos = progresionImpuestos;
            this.obtenerRondaActual = obtenerRondaActual;
            this.vista = vista;
            this.alContinuar = alContinuar;
        }

        public void ActualizarVista()
        {
            List<MejoraVista> mejoras = new List<MejoraVista>();

            foreach (Mejora mejora in tienda.Mejoras)
            {
                mejoras.Add(new MejoraVista(
                    mejora.Nombre,
                    mejora.ObtenerValorActual(),
                    mejora.Nivel,
                    mejora.PrecioActual,
                    !mejora.EstaAlMaximo && jugador.Dinero >= mejora.PrecioActual,
                    mejora.EstaAlMaximo
                ));
            }

            int rondaActual = obtenerRondaActual();
            int proximoCobro = progresionImpuestos.ObtenerProximoCobro(rondaActual + 1);
            int montoProximoImpuesto = progresionImpuestos.ObtenerMonto(proximoCobro);
            int rondasHastaProximoImpuesto = proximoCobro - rondaActual;

            vista.Mostrar(
                jugador.Dinero,
                mejoras,
                montoProximoImpuesto,
                rondasHastaProximoImpuesto
            );
        }

        public void Ocultar()
        {
            vista.Ocultar();
        }

        public void Comprar(int indice)
        {
            tienda.IntentarComprar(tienda.Mejoras[indice], jugador);
        }

        public void Continuar()
        {
            alContinuar?.Invoke();
        }
    }
}

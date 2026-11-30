using System;
using System.Collections.Generic;

using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Monedas
{
    public class GeneradorBotin
    {
        private readonly ControladorBotin controladorBotin;
        private readonly ControladorMonedas controladorMonedas;

        public GeneradorBotin(ControladorBotin controladorBotin, ControladorMonedas controladorMonedas)
        {
            this.controladorBotin = controladorBotin;
            this.controladorMonedas = controladorMonedas;
        }

        public void GenerarAlrededor(Posicion posicion,
                                     int radioBotin,
                                     IFabricaMonedaUnity fabricaMoneda,
                                     int cantidadMaxima = int.MaxValue)
        {
            List<Celda> celdas = controladorBotin.ObtenerCeldasVaciasEnRadio(posicion, radioBotin);
            int cantidad = Math.Min(cantidadMaxima, celdas.Count);

            for (int i = 0; i < cantidad; i++)
            {
                CrearMoneda(celdas[i], fabricaMoneda);
            }
        }

        private void CrearMoneda(Celda celda, IFabricaMonedaUnity fabricaMoneda)
        {
            ResultadoCreacionMoneda resultado = fabricaMoneda.Crear(celda, controladorMonedas);

            celda.AgregarEntidad(resultado.Moneda);
            controladorMonedas.Registrar(resultado.Moneda);
            resultado.Presentador.ActualizarVista();
        }
    }
}

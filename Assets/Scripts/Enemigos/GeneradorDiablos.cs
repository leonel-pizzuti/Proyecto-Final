using System;
using System.Collections.Generic;

using IncrementalExplosions.Monedas;
using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public class GeneradorDiablos
    {
        private readonly IFabricaEnemigoUnity fabricaDiablo;
        private readonly ControladorAparicion controladorAparicion;
        private readonly ControladorEntidades controladorEntidades;
        private readonly ControladorEnemigos controladorEnemigos;
        private readonly GeneradorBotin generadorBotin;
        private readonly ColaGeneracionDiablos cola;

        public GeneradorDiablos(IFabricaEnemigoUnity fabricaDiablo,
                                ControladorAparicion controladorAparicion,
                                ControladorEntidades controladorEntidades,
                                ControladorEnemigos controladorEnemigos,
                                GeneradorBotin generadorBotin,
                                ColaGeneracionDiablos cola)
        {
            this.fabricaDiablo = fabricaDiablo;
            this.controladorAparicion = controladorAparicion;
            this.controladorEntidades = controladorEntidades;
            this.controladorEnemigos = controladorEnemigos;
            this.generadorBotin = generadorBotin;
            this.cola = cola;
        }

        public void Encolar(Posicion posicion)
        {
            cola.Encolar(posicion);
        }

        public void Procesar()
        {
            foreach (Posicion posicion in cola.ExtraerPendientes())
            {
                Generar(posicion);
            }
        }

        public void Limpiar()
        {
            cola.Limpiar();
        }

        private void Generar(Posicion posicion)
        {
            List<Celda> celdas = controladorAparicion.ObtenerCeldasLibresCercanas(posicion, 2);

            foreach (Celda celda in celdas)
            {
                Action<Posicion, int> alMorir = (posicionMuerte, _) =>
                    generadorBotin.GenerarAlrededor(
                        posicionMuerte,
                        2,
                        fabricaDiablo.FabricaMonedaBotin,
                        2
                    );

                ResultadoCreacionEnemigo resultado = fabricaDiablo.Crear(
                    celda,
                    controladorEntidades,
                    controladorEnemigos,
                    alMorir
                );

                celda.AgregarEntidad(resultado.Enemigo);
                controladorEnemigos.AgregarEnemigo(resultado.Enemigo);
                resultado.Presentador.ActualizarVista();
            }
        }
    }
}

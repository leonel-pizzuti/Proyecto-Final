using System;

using IncrementalExplosions.Monedas;
using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public class ControladorAparicionEnemigos
    {
        private readonly CatalogoEnemigos catalogoEnemigos;
        private readonly ControladorAparicion controladorAparicion;
        private readonly ControladorEntidades controladorEntidades;
        private readonly ControladorEnemigos controladorEnemigos;
        private readonly GeneradorBotin generadorBotin;
        private readonly GeneradorDiablos generadorDiablos;
        private readonly Func<int> obtenerNumeroRonda;

        public ControladorAparicionEnemigos(CatalogoEnemigos catalogoEnemigos,
                                            ControladorAparicion controladorAparicion,
                                            ControladorEntidades controladorEntidades,
                                            ControladorEnemigos controladorEnemigos,
                                            GeneradorBotin generadorBotin,
                                            GeneradorDiablos generadorDiablos,
                                            Func<int> obtenerNumeroRonda)
        {
            this.catalogoEnemigos = catalogoEnemigos;
            this.controladorAparicion = controladorAparicion;
            this.controladorEntidades = controladorEntidades;
            this.controladorEnemigos = controladorEnemigos;
            this.generadorBotin = generadorBotin;
            this.generadorDiablos = generadorDiablos;
            this.obtenerNumeroRonda = obtenerNumeroRonda;
        }

        public void IniciarHorda(int cantidadEnemigos)
        {
            for (int i = 0; i < cantidadEnemigos; i++)
            {
                CrearEnemigoAleatorio();
            }
        }

        public void ProcesarGeneracionDiablos()
        {
            generadorDiablos.Procesar();
        }

        public void Limpiar()
        {
            generadorDiablos.Limpiar();
        }

        private void CrearEnemigoAleatorio()
        {
            IFabricaEnemigoUnity fabrica = catalogoEnemigos.ObtenerAleatoriaDisponible(obtenerNumeroRonda());
            Celda celda = controladorAparicion.ObtenerCeldaLibre();

            if (celda == null)
            {
                return;
            }

            IFabricaMonedaUnity fabricaMonedaBotin = fabrica.FabricaMonedaBotin;
            Action<Posicion, int> alMorir = (posicion, radioBotin) =>
                generadorBotin.GenerarAlrededor(posicion, radioBotin, fabricaMonedaBotin);

            ResultadoCreacionEnemigo resultado = fabrica.Crear(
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

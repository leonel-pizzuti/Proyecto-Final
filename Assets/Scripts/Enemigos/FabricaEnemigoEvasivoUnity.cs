using System;
using UnityEngine;

using IncrementalExplosions.Monedas;
using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public class FabricaEnemigoEvasivoUnity : IFabricaEnemigoUnity
    {
        private readonly int vida;
        private readonly float velocidad;
        private readonly GameObject prefabEnemigoEvasivo;
        private readonly Func<Posicion> obtenerPosicionJugador;
        private readonly IFabricaMonedaUnity fabricaMonedaBotin;

        public int RondaDesde
        {
            get { return 6; }
        }

        public IFabricaMonedaUnity FabricaMonedaBotin
        {
            get { return fabricaMonedaBotin; }
        }

        public FabricaEnemigoEvasivoUnity(int vida,
                                          float velocidad,
                                          GameObject prefabEnemigoEvasivo,
                                          Func<Posicion> obtenerPosicionJugador,
                                          IFabricaMonedaUnity fabricaMonedaBotin)
        {
            this.vida = vida;
            this.velocidad = velocidad;
            this.prefabEnemigoEvasivo = prefabEnemigoEvasivo;
            this.obtenerPosicionJugador = obtenerPosicionJugador;
            this.fabricaMonedaBotin = fabricaMonedaBotin;
        }

        public ResultadoCreacionEnemigo Crear(Celda celda,
                                              ControladorEntidades controladorEntidades,
                                              ControladorEnemigos controladorEnemigos,
                                              Action<Posicion, int> alMorir)
        {
            MovimientoEvasivo movimiento = new MovimientoEvasivo(
                obtenerPosicionJugador,
                controladorEntidades
            );
            EnemigoEvasivo enemigo = new EnemigoEvasivo(celda, vida, velocidad, movimiento);

            GameObject objetoEnemigo = UnityEngine.Object.Instantiate(prefabEnemigoEvasivo);
            objetoEnemigo.name = "EnemigoEvasivo";

            VistaEnemigoEvasivo vistaEnemigo = new VistaEnemigoEvasivo(objetoEnemigo.transform);
            PresentadorEnemigoEvasivo presentadorEnemigo = new PresentadorEnemigoEvasivo(
                vistaEnemigo,
                controladorEntidades,
                enemigo,
                controladorEnemigos,
                alMorir
            );

            enemigo.AsignarPresentador(presentadorEnemigo);

            return new ResultadoCreacionEnemigo(enemigo, presentadorEnemigo);
        }
    }
}

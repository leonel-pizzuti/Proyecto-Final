using System;
using UnityEngine;

using IncrementalExplosions.Monedas;
using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public class FabricaEnemigoAvaroUnity : IFabricaEnemigoUnity
    {
        private readonly int vida;
        private readonly float velocidad;
        private readonly GameObject prefabEnemigoAvaro;
        private readonly ControladorMonedas controladorMonedas;
        private readonly IFabricaMonedaUnity fabricaMonedaBotin;

        public int RondaDesde
        {
            get { return 11; }
        }

        public IFabricaMonedaUnity FabricaMonedaBotin
        {
            get { return fabricaMonedaBotin; }
        }

        public FabricaEnemigoAvaroUnity(int vida,
                                        float velocidad,
                                        GameObject prefabEnemigoAvaro,
                                        ControladorMonedas controladorMonedas,
                                        IFabricaMonedaUnity fabricaMonedaBotin)
        {
            this.vida = vida;
            this.velocidad = velocidad;
            this.prefabEnemigoAvaro = prefabEnemigoAvaro;
            this.controladorMonedas = controladorMonedas;
            this.fabricaMonedaBotin = fabricaMonedaBotin;
        }

        public ResultadoCreacionEnemigo Crear(Celda celda,
                                              ControladorEntidades controladorEntidades,
                                              ControladorEnemigos controladorEnemigos,
                                              Action<Posicion, int> alMorir)
        {
            MovimientoAvaro movimiento = new MovimientoAvaro(controladorMonedas, controladorEntidades);
            EnemigoAvaro enemigo = new EnemigoAvaro(celda, vida, velocidad, movimiento);

            GameObject objetoEnemigo = UnityEngine.Object.Instantiate(prefabEnemigoAvaro);
            objetoEnemigo.name = "EnemigoAvaro";

            VistaEnemigoAvaro vistaEnemigo = new VistaEnemigoAvaro(objetoEnemigo.transform);
            PresentadorEnemigoAvaro presentadorEnemigo = new PresentadorEnemigoAvaro(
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

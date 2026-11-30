using System;
using UnityEngine;

using IncrementalExplosions.Monedas;
using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public class FabricaEnemigoTanqueUnity : IFabricaEnemigoUnity
    {
        private readonly int vida;
        private readonly float velocidad;
        private readonly GameObject prefabEnemigoTanque;
        private readonly IFabricaMonedaUnity fabricaMonedaBotin;

        public int RondaDesde
        {
            get { return 16; }
        }

        public IFabricaMonedaUnity FabricaMonedaBotin
        {
            get { return fabricaMonedaBotin; }
        }

        public FabricaEnemigoTanqueUnity(int vida,
                                         float velocidad,
                                         GameObject prefabEnemigoTanque,
                                         IFabricaMonedaUnity fabricaMonedaBotin)
        {
            this.vida = vida;
            this.velocidad = velocidad;
            this.prefabEnemigoTanque = prefabEnemigoTanque;
            this.fabricaMonedaBotin = fabricaMonedaBotin;
        }

        public ResultadoCreacionEnemigo Crear(Celda celda,
                                              ControladorEntidades controladorEntidades,
                                              ControladorEnemigos controladorEnemigos,
                                              Action<Posicion, int> alMorir)
        {
            EnemigoTanque enemigo = new EnemigoTanque(celda, vida, velocidad, new MovimientoAleatorio());

            GameObject objetoEnemigo = UnityEngine.Object.Instantiate(prefabEnemigoTanque);
            objetoEnemigo.name = "EnemigoTanque";

            VistaEnemigoTanque vistaEnemigo = new VistaEnemigoTanque(objetoEnemigo.transform);
            PresentadorEnemigoTanque presentadorEnemigo = new PresentadorEnemigoTanque(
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

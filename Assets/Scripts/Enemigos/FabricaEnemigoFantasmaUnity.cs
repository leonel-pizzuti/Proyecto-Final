using System;
using UnityEngine;

using IncrementalExplosions.Monedas;
using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public class FabricaEnemigoFantasmaUnity : IFabricaEnemigoUnity
    {
        private readonly int vida;
        private readonly float velocidad;
        private readonly GameObject prefabEnemigoFantasma;
        private readonly float duracionVisible;
        private readonly float duracionInvisible;
        private readonly IFabricaMonedaUnity fabricaMonedaBotin;

        public int RondaDesde
        {
            get { return 21; }
        }

        public IFabricaMonedaUnity FabricaMonedaBotin
        {
            get { return fabricaMonedaBotin; }
        }

        public FabricaEnemigoFantasmaUnity(int vida,
                                           float velocidad,
                                           GameObject prefabEnemigoFantasma,
                                           float duracionVisible,
                                           float duracionInvisible,
                                           IFabricaMonedaUnity fabricaMonedaBotin)
        {
            this.vida = vida;
            this.velocidad = velocidad;
            this.prefabEnemigoFantasma = prefabEnemigoFantasma;
            this.duracionVisible = duracionVisible;
            this.duracionInvisible = duracionInvisible;
            this.fabricaMonedaBotin = fabricaMonedaBotin;
        }

        public ResultadoCreacionEnemigo Crear(Celda celda,
                                              ControladorEntidades controladorEntidades,
                                              ControladorEnemigos controladorEnemigos,
                                              Action<Posicion, int> alMorir)
        {
            EnemigoFantasma enemigo = new EnemigoFantasma(
                celda,
                vida,
                velocidad,
                new MovimientoAleatorio(),
                duracionVisible,
                duracionInvisible
            );

            GameObject objetoEnemigo = UnityEngine.Object.Instantiate(prefabEnemigoFantasma);
            objetoEnemigo.name = "EnemigoFantasma";

            VistaEnemigoFantasma vistaEnemigo = new VistaEnemigoFantasma(objetoEnemigo.transform);
            PresentadorEnemigoFantasma presentadorEnemigo = new PresentadorEnemigoFantasma(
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

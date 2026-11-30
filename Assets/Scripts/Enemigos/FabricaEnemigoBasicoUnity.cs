using System;
using UnityEngine;

using IncrementalExplosions.Monedas;
using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public class FabricaEnemigoBasicoUnity : IFabricaEnemigoUnity
    {
        private readonly int vida;
        private readonly float velocidad;
        private readonly GameObject prefabEnemigoBasico;
        private readonly IFabricaMonedaUnity fabricaMonedaBotin;

        public int RondaDesde
        {
            get { return 1; }
        }

        public IFabricaMonedaUnity FabricaMonedaBotin
        {
            get { return fabricaMonedaBotin; }
        }

        public FabricaEnemigoBasicoUnity(int vida,
                                         float velocidad,
                                         GameObject prefabEnemigoBasico,
                                         IFabricaMonedaUnity fabricaMonedaBotin)
        {
            this.vida = vida;
            this.velocidad = velocidad;
            this.prefabEnemigoBasico = prefabEnemigoBasico;
            this.fabricaMonedaBotin = fabricaMonedaBotin;
        }

        public ResultadoCreacionEnemigo Crear(Celda celda,
                                              ControladorEntidades controladorEntidades,
                                              ControladorEnemigos controladorEnemigos,
                                              Action<Posicion, int> alMorir)
        {
            EnemigoBasico enemigo = new EnemigoBasico(celda, vida, velocidad, new MovimientoAleatorio());

            GameObject objetoEnemigo = UnityEngine.Object.Instantiate(prefabEnemigoBasico);
            objetoEnemigo.name = "EnemigoBasico";

            VistaEnemigoBasico vistaEnemigo = new VistaEnemigoBasico(objetoEnemigo.transform);
            PresentadorEnemigoBasico presentadorEnemigo = new PresentadorEnemigoBasico(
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

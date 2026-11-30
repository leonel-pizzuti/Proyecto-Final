using System;
using UnityEngine;

using IncrementalExplosions.Monedas;
using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public class FabricaEnemigoBossUnity : IFabricaEnemigoUnity
    {
        private readonly int vida;
        private readonly float velocidad;
        private readonly GameObject prefabEnemigoBoss;
        private readonly Action<Posicion> alExplotar;

        public int RondaDesde
        {
            get { return 41; }
        }

        public IFabricaMonedaUnity FabricaMonedaBotin
        {
            get { return null; }
        }

        public FabricaEnemigoBossUnity(int vida,
                                       float velocidad,
                                       GameObject prefabEnemigoBoss,
                                       Action<Posicion> alExplotar)
        {
            this.vida = vida;
            this.velocidad = velocidad;
            this.prefabEnemigoBoss = prefabEnemigoBoss;
            this.alExplotar = alExplotar;
        }

        public ResultadoCreacionEnemigo Crear(Celda celda,
                                              ControladorEntidades controladorEntidades,
                                              ControladorEnemigos controladorEnemigos,
                                              Action<Posicion, int> alMorir)
        {
            EnemigoBoss enemigo = new EnemigoBoss(celda, vida, velocidad, new MovimientoAleatorio());

            GameObject objetoEnemigo = UnityEngine.Object.Instantiate(prefabEnemigoBoss);
            objetoEnemigo.name = "EnemigoBoss";

            VistaEnemigoBoss vistaEnemigo = new VistaEnemigoBoss(objetoEnemigo.transform);
            PresentadorEnemigoBoss presentadorEnemigo = new PresentadorEnemigoBoss(
                vistaEnemigo,
                controladorEntidades,
                enemigo,
                controladorEnemigos,
                alExplotar
            );

            enemigo.AsignarPresentador(presentadorEnemigo);

            return new ResultadoCreacionEnemigo(enemigo, presentadorEnemigo);
        }
    }
}

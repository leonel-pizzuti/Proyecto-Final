using System;
using UnityEngine;

using IncrementalExplosions.Monedas;
using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public class FabricaEnemigoDiabloUnity : IFabricaEnemigoUnity
    {
        private readonly int vida;
        private readonly float velocidad;
        private readonly GameObject prefabEnemigoDiablo;
        private readonly IFabricaMonedaUnity fabricaMonedaBotin;

        public int RondaDesde
        {
            get { return 31; }
        }

        public IFabricaMonedaUnity FabricaMonedaBotin
        {
            get { return fabricaMonedaBotin; }
        }

        public FabricaEnemigoDiabloUnity(int vida,
                                         float velocidad,
                                         GameObject prefabEnemigoDiablo,
                                         IFabricaMonedaUnity fabricaMonedaBotin)
        {
            this.vida = vida;
            this.velocidad = velocidad;
            this.prefabEnemigoDiablo = prefabEnemigoDiablo;
            this.fabricaMonedaBotin = fabricaMonedaBotin;
        }

        public ResultadoCreacionEnemigo Crear(Celda celda,
                                              ControladorEntidades controladorEntidades,
                                              ControladorEnemigos controladorEnemigos,
                                              Action<Posicion, int> alMorir)
        {
            EnemigoDiablo enemigo = new EnemigoDiablo(celda, vida, velocidad, new MovimientoAleatorio());

            GameObject objetoEnemigo = UnityEngine.Object.Instantiate(prefabEnemigoDiablo);
            objetoEnemigo.name = "EnemigoDiablo";

            VistaEnemigoDiablo vistaEnemigo = new VistaEnemigoDiablo(objetoEnemigo.transform);
            PresentadorEnemigoDiablo presentadorEnemigo = new PresentadorEnemigoDiablo(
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

using System;
using UnityEngine;

using IncrementalExplosions.Monedas;
using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public class FabricaEnemigoMuerteUnity : IFabricaEnemigoUnity
    {
        private readonly int vida;
        private readonly float velocidad;
        private readonly GameObject prefabEnemigoMuerte;
        private readonly Action<Posicion> alGenerarEnemigos;

        public int RondaDesde
        {
            get { return 31; }
        }

        public IFabricaMonedaUnity FabricaMonedaBotin
        {
            get { return null; }
        }

        public FabricaEnemigoMuerteUnity(int vida,
                                         float velocidad,
                                         GameObject prefabEnemigoMuerte,
                                         Action<Posicion> alGenerarEnemigos)
        {
            this.vida = vida;
            this.velocidad = velocidad;
            this.prefabEnemigoMuerte = prefabEnemigoMuerte;
            this.alGenerarEnemigos = alGenerarEnemigos;
        }

        public ResultadoCreacionEnemigo Crear(Celda celda,
                                              ControladorEntidades controladorEntidades,
                                              ControladorEnemigos controladorEnemigos,
                                              Action<Posicion, int> alMorir)
        {
            EnemigoMuerte enemigo = new EnemigoMuerte(celda, vida, velocidad, new MovimientoAleatorio());

            GameObject objetoEnemigo = UnityEngine.Object.Instantiate(prefabEnemigoMuerte);
            objetoEnemigo.name = "EnemigoMuerte";

            VistaEnemigoMuerte vistaEnemigo = new VistaEnemigoMuerte(objetoEnemigo.transform);
            PresentadorEnemigoMuerte presentadorEnemigo = new PresentadorEnemigoMuerte(
                vistaEnemigo,
                controladorEntidades,
                enemigo,
                controladorEnemigos,
                alGenerarEnemigos
            );

            enemigo.AsignarPresentador(presentadorEnemigo);

            return new ResultadoCreacionEnemigo(enemigo, presentadorEnemigo);
        }
    }
}

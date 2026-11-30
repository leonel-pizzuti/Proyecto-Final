using System;
using UnityEngine;

using IncrementalExplosions.Monedas;
using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public class FabricaEnemigoCuranderoUnity : IFabricaEnemigoUnity
    {
        private readonly int vida;
        private readonly float velocidad;
        private readonly GameObject prefabEnemigoCurandero;
        private readonly float intervaloCuracion;
        private readonly Action<Posicion> alGenerarBotin;

        public int RondaDesde
        {
            get { return 36; }
        }

        public IFabricaMonedaUnity FabricaMonedaBotin
        {
            get { return null; }
        }

        public FabricaEnemigoCuranderoUnity(int vida,
                                            float velocidad,
                                            GameObject prefabEnemigoCurandero,
                                            float intervaloCuracion,
                                            Action<Posicion> alGenerarBotin)
        {
            this.vida = vida;
            this.velocidad = velocidad;
            this.prefabEnemigoCurandero = prefabEnemigoCurandero;
            this.intervaloCuracion = intervaloCuracion;
            this.alGenerarBotin = alGenerarBotin;
        }

        public ResultadoCreacionEnemigo Crear(Celda celda,
                                              ControladorEntidades controladorEntidades,
                                              ControladorEnemigos controladorEnemigos,
                                              Action<Posicion, int> alMorir)
        {
            EnemigoCurandero enemigo = new EnemigoCurandero(
                celda,
                vida,
                velocidad,
                new MovimientoAleatorio(),
                intervaloCuracion
            );

            GameObject objetoEnemigo = UnityEngine.Object.Instantiate(prefabEnemigoCurandero);
            objetoEnemigo.name = "EnemigoCurandero";

            VistaEnemigoCurandero vistaEnemigo = new VistaEnemigoCurandero(objetoEnemigo.transform);
            PresentadorEnemigoCurandero presentadorEnemigo = new PresentadorEnemigoCurandero(
                vistaEnemigo,
                controladorEntidades,
                enemigo,
                controladorEnemigos,
                alGenerarBotin
            );

            enemigo.AsignarPresentador(presentadorEnemigo);

            return new ResultadoCreacionEnemigo(enemigo, presentadorEnemigo);
        }
    }
}

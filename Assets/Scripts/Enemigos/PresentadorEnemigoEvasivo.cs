using System;

using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public class PresentadorEnemigoEvasivo : PresentadorEnemigo
    {
        public PresentadorEnemigoEvasivo(VistaEnemigoEvasivo vistaEnemigoEvasivo,
                                         ControladorEntidades controladorEntidades,
                                         EnemigoEvasivo enemigoEvasivo,
                                         ControladorEnemigos controladorEnemigos,
                                         Action<Posicion, int> alMorir)
        {
            vistaEnemigo = vistaEnemigoEvasivo;
            this.controladorEntidades = controladorEntidades;
            enemigo = enemigoEvasivo;
            this.controladorEnemigos = controladorEnemigos;
            this.alMorir = alMorir;
        }
    }
}

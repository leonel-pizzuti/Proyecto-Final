using System;

using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public class PresentadorEnemigoAvaro : PresentadorEnemigo
    {
        public PresentadorEnemigoAvaro(VistaEnemigoAvaro vistaEnemigoAvaro,
                                       ControladorEntidades controladorEntidades,
                                       EnemigoAvaro enemigoAvaro,
                                       ControladorEnemigos controladorEnemigos,
                                       Action<Posicion, int> alMorir)
        {
            vistaEnemigo = vistaEnemigoAvaro;
            this.controladorEntidades = controladorEntidades;
            enemigo = enemigoAvaro;
            this.controladorEnemigos = controladorEnemigos;
            this.alMorir = alMorir;
        }
    }
}

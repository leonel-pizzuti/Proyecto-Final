using System;

using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public class PresentadorEnemigoBasico : PresentadorEnemigo
    {
        public PresentadorEnemigoBasico(VistaEnemigoBasico vistaEnemigoBasico,
                                        ControladorEntidades controladorEntidades,
                                        EnemigoBasico enemigoBasico,
                                        ControladorEnemigos controladorEnemigos,
                                        Action<Posicion, int> alMorir)
        {
            vistaEnemigo = vistaEnemigoBasico;
            this.controladorEntidades = controladorEntidades;
            enemigo = enemigoBasico;
            this.controladorEnemigos = controladorEnemigos;
            this.alMorir = alMorir;
        }
    }
}

using System;

using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public class PresentadorEnemigoDiablo : PresentadorEnemigo
    {
        public PresentadorEnemigoDiablo(VistaEnemigoDiablo vistaEnemigoDiablo,
                                        ControladorEntidades controladorEntidades,
                                        EnemigoDiablo enemigoDiablo,
                                        ControladorEnemigos controladorEnemigos,
                                        Action<Posicion, int> alMorir)
        {
            vistaEnemigo = vistaEnemigoDiablo;
            this.controladorEntidades = controladorEntidades;
            enemigo = enemigoDiablo;
            this.controladorEnemigos = controladorEnemigos;
            this.alMorir = alMorir;
        }
    }
}

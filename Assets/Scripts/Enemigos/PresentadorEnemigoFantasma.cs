using System;

using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public class PresentadorEnemigoFantasma : PresentadorEnemigo
    {
        private readonly VistaEnemigoFantasma vistaFantasma;

        public PresentadorEnemigoFantasma(VistaEnemigoFantasma vistaEnemigoFantasma,
                                          ControladorEntidades controladorEntidades,
                                          EnemigoFantasma enemigoFantasma,
                                          ControladorEnemigos controladorEnemigos,
                                          Action<Posicion, int> alMorir)
        {
            vistaFantasma = vistaEnemigoFantasma;
            vistaEnemigo = vistaEnemigoFantasma;
            this.controladorEntidades = controladorEntidades;
            enemigo = enemigoFantasma;
            this.controladorEnemigos = controladorEnemigos;
            this.alMorir = alMorir;

            vistaFantasma.EstablecerVisible(enemigoFantasma.EsVisible);
        }

        public override void ActualizarVisibilidad(bool visible)
        {
            vistaFantasma.EstablecerVisible(visible);
        }
    }
}

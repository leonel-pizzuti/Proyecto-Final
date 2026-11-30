using System;

using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public class PresentadorEnemigoBoss : PresentadorEnemigo
    {
        private readonly Action<Posicion> alExplotar;

        public PresentadorEnemigoBoss(VistaEnemigoBoss vistaEnemigoBoss,
                                      ControladorEntidades controladorEntidades,
                                      EnemigoBoss enemigoBoss,
                                      ControladorEnemigos controladorEnemigos,
                                      Action<Posicion> alExplotar)
        {
            vistaEnemigo = vistaEnemigoBoss;
            this.controladorEntidades = controladorEntidades;
            enemigo = enemigoBoss;
            this.controladorEnemigos = controladorEnemigos;
            this.alExplotar = alExplotar;
        }

        public override void Morir()
        {
            Posicion posicion = enemigo.celda.posicion;
            Descartar();
            alExplotar?.Invoke(posicion);
        }
    }
}

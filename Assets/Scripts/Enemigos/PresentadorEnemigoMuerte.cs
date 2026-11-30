using System;

using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public class PresentadorEnemigoMuerte : PresentadorEnemigo
    {
        private readonly Action<Posicion> alGenerarEnemigos;

        public PresentadorEnemigoMuerte(VistaEnemigoMuerte vistaEnemigoMuerte,
                                        ControladorEntidades controladorEntidades,
                                        EnemigoMuerte enemigoMuerte,
                                        ControladorEnemigos controladorEnemigos,
                                        Action<Posicion> alGenerarEnemigos)
        {
            vistaEnemigo = vistaEnemigoMuerte;
            this.controladorEntidades = controladorEntidades;
            enemigo = enemigoMuerte;
            this.controladorEnemigos = controladorEnemigos;
            this.alGenerarEnemigos = alGenerarEnemigos;
        }

        public override void Morir()
        {
            Posicion posicion = enemigo.celda.posicion;
            Descartar();
            alGenerarEnemigos?.Invoke(posicion);
        }
    }
}

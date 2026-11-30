using System;

using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public class PresentadorEnemigoCurandero : PresentadorEnemigo
    {
        private readonly Action<Posicion> alGenerarBotin;

        public PresentadorEnemigoCurandero(VistaEnemigoCurandero vistaEnemigoCurandero,
                                           ControladorEntidades controladorEntidades,
                                           EnemigoCurandero enemigoCurandero,
                                           ControladorEnemigos controladorEnemigos,
                                           Action<Posicion> alGenerarBotin)
        {
            vistaEnemigo = vistaEnemigoCurandero;
            this.controladorEntidades = controladorEntidades;
            enemigo = enemigoCurandero;
            this.controladorEnemigos = controladorEnemigos;
            this.alGenerarBotin = alGenerarBotin;
        }

        public override void Curar()
        {
            foreach (Enemigo objetivo in controladorEnemigos.ObtenerEnemigosAlrededor(enemigo.celda.posicion, 1))
            {
                objetivo.RecibirCuracion(1);
            }
        }

        public override void Morir()
        {
            Posicion posicion = enemigo.celda.posicion;
            Descartar();
            alGenerarBotin?.Invoke(posicion);
        }
    }
}

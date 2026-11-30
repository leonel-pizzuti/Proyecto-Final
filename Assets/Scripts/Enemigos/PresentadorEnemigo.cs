using System;

using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public abstract class PresentadorEnemigo : PresentadorEntidad
    {
        protected Enemigo enemigo;
        protected VistaEntidadEnemigo vistaEnemigo;
        protected ControladorEnemigos controladorEnemigos;
        protected Action<Posicion, int> alMorir;

        public void MoverEnemigo(Direccion direccion)
        {
            if (controladorEntidades.MoverEntidad(enemigo, direccion))
            {
                ActualizarVista();
            }
        }

        public void ActualizarVista()
        {
            vistaEnemigo.ActualizarVista(enemigo.celda.posicion);
        }

        public void MostrarDanio(int cantidad)
        {
            vistaEnemigo.MostrarDanio(cantidad);
        }

        public void MostrarCuracion(int cantidad)
        {
            vistaEnemigo.MostrarCuracion(cantidad);
        }

        public virtual void Curar()
        {
        }

        public virtual void ActualizarVisibilidad(bool visible)
        {
        }

        public virtual void Teletransportar()
        {
        }

        public virtual void Morir()
        {
            Posicion posicion = enemigo.celda.posicion;
            int radioBotin = enemigo.RadioBotin;
            Descartar();
            alMorir?.Invoke(posicion, radioBotin);
        }

        public void Descartar()
        {
            enemigo.celda.RemoverEntidad(enemigo);
            controladorEnemigos.RemoverEnemigo(enemigo);
            vistaEnemigo.Destruir();
        }
    }
}

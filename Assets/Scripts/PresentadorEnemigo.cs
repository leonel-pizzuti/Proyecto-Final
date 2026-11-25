using System;

public abstract class PresentadorEnemigo : PresentadorEntidad
{
    protected Enemigo enemigo;
    protected VistaEntidadEnemigo vistaEnemigo;
    protected ManejadorPartida manejadorPartida;
    protected Action<Posicion> alMorir;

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

    public void Morir()
    {
        if (enemigo == null || enemigo.celda == null)
        {
            return;
        }

        Posicion posicion = enemigo.celda.posicion;
        enemigo.celda.RemoverEntidad(enemigo);
        enemigo.celda = null;

        if (manejadorPartida != null)
        {
            manejadorPartida.RemoverEnemigo(enemigo);
        }

        if (vistaEnemigo != null)
        {
            vistaEnemigo.Destruir();
        }

        alMorir?.Invoke(posicion);
    }
}
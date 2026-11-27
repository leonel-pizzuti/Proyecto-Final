using System;

public abstract class PresentadorEnemigo : PresentadorEntidad
{
    protected Enemigo enemigo;
    protected VistaEntidadEnemigo vistaEnemigo;
    protected ControladorEnemigos controladorEnemigos;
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
        Posicion posicion = enemigo.celda.posicion;
        Descartar();
        alMorir?.Invoke(posicion);
    }

    public void Descartar()
    {
        enemigo.celda.RemoverEntidad(enemigo);
        controladorEnemigos.RemoverEnemigo(enemigo);
        vistaEnemigo.Destruir();
    }
}
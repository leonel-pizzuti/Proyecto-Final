public abstract class PresentadorEnemigo : PresentadorEntidad
{
    protected Enemigo enemigo;
    protected VistaEntidadEnemigo vistaEnemigo;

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
}
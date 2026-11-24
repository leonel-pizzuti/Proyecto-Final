public abstract class PresentadorEnemigo : PresentadorEntidad
{
    protected Enemigo enemigo;
    public void MoverEnemigo(Direccion direccion)
    {
        controladorEntidades.MoverEntidad(enemigo, direccion);
        vistaEntidad.ActualizarVista();
    }
}
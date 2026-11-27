public abstract class VistaMoneda : VistaEntidad
{
    public abstract void ActualizarVista(Posicion posicion);

    public abstract void ActualizarAnimacion(float deltaTiempo);

    public abstract void Destruir();
}

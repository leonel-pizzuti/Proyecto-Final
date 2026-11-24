public abstract class Enemigo : Entidad
{
    protected float tiempoAcumulado;
    protected float velocidad;
    protected PresentadorEnemigo presentadorEnemigo;
    protected IEstrategiaMovimiento estrategia;

    protected void ActualizarPosicion(float deltaTiempo)
    {
        tiempoAcumulado += deltaTiempo;
        float intervalo = 1f / velocidad;
        if(tiempoAcumulado >= intervalo)
        {
            tiempoAcumulado -= intervalo;
            Direccion direccion = estrategia.DecidirMovimiento(this);
            presentadorEnemigo.MoverEnemigo(direccion);
        }  
    }
}
public abstract class Enemigo : Entidad
{
    protected int vida;
    protected float tiempoAcumulado;
    protected float velocidad;
    protected PresentadorEnemigo presentadorEnemigo;
    protected IEstrategiaMovimiento estrategia;

    public int Vida
    {
        get { return vida; }
    }

    public bool EstaMuerto
    {
        get { return vida <= 0; }
    }

    public virtual int RadioBotin
    {
        get { return 1; }
    }

    public void AsignarPresentador(PresentadorEnemigo presentador)
    {
        presentadorEnemigo = presentador;
    }

    public void Descartar()
    {
        presentadorEnemigo.Descartar();
    }

    public override void RecibirDanio(int cantidad)
    {
        if (!EstaMuerto)
        {
            vida -= cantidad;
            
            if(vida <= 0)
            {
                vida = 0;
                presentadorEnemigo.Morir();
            }
        }
    }

    public override bool PuedeMoverseA(Celda celda)
    {
        return celda.EstaVacia() || celda.Contiene(this);
    }

    public virtual void ActualizarPosicion(float deltaTiempo)
    {
        tiempoAcumulado += deltaTiempo;
        float intervalo = 1f / velocidad;

        if (tiempoAcumulado >= intervalo)
        {
            tiempoAcumulado -= intervalo;
            Direccion direccion = estrategia.DecidirMovimiento(this);
            presentadorEnemigo.MoverEnemigo(direccion);
        }
    }
}
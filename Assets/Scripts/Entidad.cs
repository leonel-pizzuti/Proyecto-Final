public abstract class Entidad
{
    public Celda celda { get ; set; }

    public abstract void Colisionar(Entidad entidad);

    public virtual bool PuedeMoverseA(Celda celda)
    {
        return true;
    }
}
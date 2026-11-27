using UnityEngine;

public abstract class VistaEntidadEnemigo : VistaEntidad
{
    protected readonly Transform transformEnemigo;

    protected VistaEntidadEnemigo(Transform transformEnemigo)
    {
        this.transformEnemigo = transformEnemigo;
    }

    public virtual void ActualizarVista(Posicion posicion)
    {
        transformEnemigo.position = new Vector3(posicion.X, 0.5f, posicion.Y);
    }

    public virtual void Destruir()
    {
        Object.Destroy(transformEnemigo.gameObject);
    }
}

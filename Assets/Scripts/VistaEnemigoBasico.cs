using UnityEngine;

public class VistaEnemigoBasico : VistaEntidadEnemigo
{
    private readonly Transform transformEnemigo;

    public VistaEnemigoBasico(Transform transformEnemigo)
    {
        this.transformEnemigo = transformEnemigo;
    }

    public override void ActualizarVista(Posicion posicion)
    {
        transformEnemigo.position = new Vector3(posicion.X, 0.5f, posicion.Y);
    }

    public override void Destruir()
    {
        Object.Destroy(transformEnemigo.gameObject);
    }
}

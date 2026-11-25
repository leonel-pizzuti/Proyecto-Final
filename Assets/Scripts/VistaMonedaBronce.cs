using UnityEngine;

public class VistaMonedaBronce : VistaMoneda
{
    private readonly Transform transformMoneda;

    public VistaMonedaBronce(Transform transformMoneda)
    {
        this.transformMoneda = transformMoneda;
        transformMoneda.localScale = new Vector3(0.35f, 0.05f, 0.35f);

        Renderer renderer = transformMoneda.GetComponent<Renderer>();

        if (renderer != null)
        {
            renderer.material.color = new Color(0.8f, 0.45f, 0.2f);
        }
    }

    public override void ActualizarVista(Posicion posicion)
    {
        transformMoneda.position = new Vector3(posicion.X, 0.1f, posicion.Y);
    }

    public override void Destruir()
    {
        Object.Destroy(transformMoneda.gameObject);
    }
}

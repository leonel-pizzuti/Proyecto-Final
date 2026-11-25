using UnityEngine;

public class VistaExplosion : VistaEntidad
{
    private readonly Transform transformExplosion;
    private readonly float duracion;

    public VistaExplosion(Transform transformExplosion, float duracion)
    {
        this.transformExplosion = transformExplosion;
        this.duracion = duracion;
    }

    public void Mostrar(Posicion centro, int radio)
    {
        transformExplosion.position = new Vector3(centro.X, 0.5f, centro.Y);

        CrearBloque(Vector3.zero);

        for (int i = 1; i <= radio; i++)
        {
            CrearBloque(new Vector3(i, 0f, 0f));
            CrearBloque(new Vector3(-i, 0f, 0f));
            CrearBloque(new Vector3(0f, 0f, i));
            CrearBloque(new Vector3(0f, 0f, -i));
        }

        Object.Destroy(transformExplosion.gameObject, duracion);
    }

    private void CrearBloque(Vector3 posicionLocal)
    {
        GameObject bloque = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bloque.transform.SetParent(transformExplosion, false);
        bloque.transform.localPosition = posicionLocal;
        bloque.transform.localScale = new Vector3(0.9f, 0.1f, 0.9f);

        Renderer renderer = bloque.GetComponent<Renderer>();

        if (renderer != null)
        {
            renderer.material.color = new Color(1f, 0.5f, 0f);
        }
    }
}

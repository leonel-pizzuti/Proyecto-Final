using UnityEngine;

public class VistaExplosion : VistaEntidad
{
    private readonly Transform transformExplosion;
    private readonly float duracion;
    private readonly GameObject prefabBloqueExplosion;

    public VistaExplosion(Transform transformExplosion, float duracion, GameObject prefabBloqueExplosion)
    {
        this.transformExplosion = transformExplosion;
        this.duracion = duracion;
        this.prefabBloqueExplosion = prefabBloqueExplosion;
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
        GameObject bloque = UnityEngine.Object.Instantiate(prefabBloqueExplosion);
        bloque.transform.SetParent(transformExplosion, false);
        bloque.transform.localPosition = posicionLocal;
    }
}

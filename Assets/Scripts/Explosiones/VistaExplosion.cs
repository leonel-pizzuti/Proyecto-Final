using UnityEngine;

using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Explosiones
{
    public class VistaExplosion : VistaEntidad
    {
        private const int OrdenVisualExplosion = 2;

        private readonly Transform transformExplosion;
        private readonly float duracion;
        private readonly GameObject prefabBloqueExplosion;
        private readonly FormaExplosion forma;

        public VistaExplosion(Transform transformExplosion,
                              float duracion,
                              GameObject prefabBloqueExplosion,
                              FormaExplosion forma = FormaExplosion.Cruz)
        {
            this.transformExplosion = transformExplosion;
            this.duracion = duracion;
            this.prefabBloqueExplosion = prefabBloqueExplosion;
            this.forma = forma;
        }

        public void Mostrar(Posicion centro, int radio)
        {
            transformExplosion.position = new Vector3(centro.X, 0.5f, centro.Y);

            foreach (Posicion desplazamiento in Explosion.ObtenerDesplazamientos(radio, forma))
            {
                CrearBloque(new Vector3(desplazamiento.X, 0f, desplazamiento.Y));
            }

            Object.Destroy(transformExplosion.gameObject, duracion);
        }

        private void CrearBloque(Vector3 posicionLocal)
        {
            GameObject bloque = UnityEngine.Object.Instantiate(prefabBloqueExplosion);
            bloque.transform.SetParent(transformExplosion, false);
            bloque.transform.localPosition = posicionLocal;

            SpriteRenderer renderizador = bloque.GetComponent<SpriteRenderer>();

            if (renderizador != null)
            {
                renderizador.sortingOrder = OrdenVisualExplosion;
            }
        }
    }
}

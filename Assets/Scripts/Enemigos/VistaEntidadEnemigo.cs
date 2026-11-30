using UnityEngine;

using IncrementalExplosions.Nucleo;
using IncrementalExplosions.UI;

namespace IncrementalExplosions.Enemigos
{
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

        public void MostrarDanio(int cantidad)
        {
            VistaTextoFlotante.Mostrar(
                "-" + cantidad,
                transformEnemigo.position + Vector3.up * 0.8f,
                new Color(1f, 0.35f, 0.35f)
            );
        }

        public void MostrarCuracion(int cantidad)
        {
            VistaTextoFlotante.Mostrar(
                "+" + cantidad,
                transformEnemigo.position + Vector3.up * 0.8f,
                new Color(0.35f, 1f, 0.45f)
            );
        }

        public virtual void Destruir()
        {
            Object.Destroy(transformEnemigo.gameObject);
        }
    }
}

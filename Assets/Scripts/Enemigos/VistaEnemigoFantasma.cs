using UnityEngine;

namespace IncrementalExplosions.Enemigos
{
    public class VistaEnemigoFantasma : VistaEntidadEnemigo
    {
        private readonly SpriteRenderer spriteRenderer;

        public VistaEnemigoFantasma(Transform transformEnemigo) : base(transformEnemigo)
        {
            spriteRenderer = transformEnemigo.GetComponent<SpriteRenderer>();
        }

        public void EstablecerVisible(bool visible)
        {
            spriteRenderer.enabled = visible;
        }
    }
}

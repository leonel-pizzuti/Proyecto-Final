using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public class EnemigoFantasma : Enemigo
    {
        private readonly float duracionVisible;
        private readonly float duracionInvisible;
        private float tiempoEstado;
        private bool visible = true;

        public bool EsVisible
        {
            get { return visible; }
        }

        public EnemigoFantasma(Celda celda,
                               int vida,
                               float velocidad,
                               IEstrategiaMovimiento estrategia,
                               float duracionVisible,
                               float duracionInvisible)
        {
            this.celda = celda;
            InicializarVida(vida);
            this.velocidad = velocidad;
            this.estrategia = estrategia;
            this.duracionVisible = duracionVisible;
            this.duracionInvisible = duracionInvisible;
        }

        public override void ActualizarPosicion(float deltaTiempo)
        {
            base.ActualizarPosicion(deltaTiempo);
            ActualizarVisibilidad(deltaTiempo);
        }

        public override void Colisionar(Entidad entidad)
        {
        }

        private void ActualizarVisibilidad(float deltaTiempo)
        {
            tiempoEstado += deltaTiempo;
            float duracionActual = visible ? duracionVisible : duracionInvisible;

            if (tiempoEstado >= duracionActual)
            {
                tiempoEstado -= duracionActual;
                visible = !visible;
                presentadorEnemigo.ActualizarVisibilidad(visible);
            }
        }
    }
}

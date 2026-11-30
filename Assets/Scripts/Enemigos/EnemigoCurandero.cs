using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public class EnemigoCurandero : Enemigo
    {
        private readonly float intervaloCuracion;
        private float tiempoCuracion;

        public EnemigoCurandero(Celda celda,
                                int vida,
                                float velocidad,
                                IEstrategiaMovimiento estrategia,
                                float intervaloCuracion)
        {
            this.celda = celda;
            InicializarVida(vida);
            this.velocidad = velocidad;
            this.estrategia = estrategia;
            this.intervaloCuracion = intervaloCuracion;
        }

        public override void ActualizarPosicion(float deltaTiempo)
        {
            base.ActualizarPosicion(deltaTiempo);

            if (intervaloCuracion <= 0f)
            {
                return;
            }

            tiempoCuracion += deltaTiempo;

            if (tiempoCuracion >= intervaloCuracion)
            {
                tiempoCuracion -= intervaloCuracion;
                presentadorEnemigo.Curar();
            }
        }

        public override void Colisionar(Entidad entidad)
        {
        }
    }
}

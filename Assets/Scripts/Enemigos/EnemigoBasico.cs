using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public class EnemigoBasico : Enemigo
    {
        public EnemigoBasico(Celda celda, int vida, float velocidad, IEstrategiaMovimiento estrategia)
        {
            this.celda = celda;
            InicializarVida(vida);
            this.velocidad = velocidad;
            this.estrategia = estrategia;
        }

        public override void Colisionar(Entidad entidad)
        {
        }
    }
}

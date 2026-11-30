using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public class EnemigoTanque : Enemigo
    {
        public override int RadioBotin
        {
            get { return 2; }
        }

        public EnemigoTanque(Celda celda, int vida, float velocidad, IEstrategiaMovimiento estrategia)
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

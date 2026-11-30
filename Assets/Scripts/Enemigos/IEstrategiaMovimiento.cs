using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public interface IEstrategiaMovimiento
    {
        public Direccion DecidirMovimiento(Enemigo enemigo);
    }
}

using IncrementalExplosions.Jugadores;
using IncrementalExplosions.Monedas;
using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public class EnemigoAvaro : Enemigo
    {
        public override bool PuedeRecolectarMonedas
        {
            get { return true; }
        }

        public EnemigoAvaro(Celda celda, int vida, float velocidad, IEstrategiaMovimiento estrategia)
        {
            this.celda = celda;
            InicializarVida(vida);
            this.velocidad = velocidad;
            this.estrategia = estrategia;
        }

        public override void Colisionar(Entidad entidad)
        {
        }

        public override bool PuedeMoverseA(Celda celda)
        {
            if (base.PuedeMoverseA(celda))
            {
                return true;
            }

            bool contieneMoneda = false;

            foreach (Entidad entidad in celda.ObtenerEntidades())
            {
                if (entidad is Enemigo || entidad is Jugador)
                {
                    return false;
                }

                if (entidad is Moneda)
                {
                    contieneMoneda = true;
                }
            }

            return contieneMoneda;
        }
    }
}

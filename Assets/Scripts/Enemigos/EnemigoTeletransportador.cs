using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public class EnemigoTeletransportador : Enemigo
    {
        private readonly float intervaloTeletransporte;
        private float tiempoTeletransporte;

        public EnemigoTeletransportador(Celda celda,
                                        int vida,
                                        float velocidad,
                                        IEstrategiaMovimiento estrategia,
                                        float intervaloTeletransporte)
        {
            this.celda = celda;
            InicializarVida(vida);
            this.velocidad = velocidad;
            this.estrategia = estrategia;
            this.intervaloTeletransporte = intervaloTeletransporte;
        }

        public void TeletransportarA(Celda destino)
        {
            //Asumimos que siempre va a poder teletransportarse
            celda.RemoverEntidad(this);
            destino.AgregarEntidad(this);
            celda = destino;
        }

        public override void ActualizarPosicion(float deltaTiempo)
        {
            base.ActualizarPosicion(deltaTiempo);
            tiempoTeletransporte += deltaTiempo;

            if (tiempoTeletransporte >= intervaloTeletransporte)
            {
                tiempoTeletransporte -= intervaloTeletransporte;
                presentadorEnemigo.Teletransportar();
            }
        }

        public override void Colisionar(Entidad entidad)
        {
        }
    }
}

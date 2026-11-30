using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public abstract class Enemigo : Entidad
    {
        protected int vida;
        protected int vidaMaxima;
        protected float tiempoAcumulado;
        protected float velocidad;
        protected PresentadorEnemigo presentadorEnemigo;
        protected IEstrategiaMovimiento estrategia;

        public int Vida
        {
            get { return vida; }
        }

        public int VidaMaxima
        {
            get { return vidaMaxima; }
        }

        public bool EstaMuerto
        {
            get { return vida <= 0; }
        }

        public virtual int RadioBotin
        {
            get { return 1; }
        }

        public void AsignarPresentador(PresentadorEnemigo presentador)
        {
            presentadorEnemigo = presentador;
        }

        protected void InicializarVida(int vidaInicial)
        {
            vida = vidaInicial;
            vidaMaxima = vidaInicial;
        }

        public void Descartar()
        {
            presentadorEnemigo.Descartar();
        }

        public override void RecibirDanio(int cantidad)
        {
            if (!EstaMuerto)
            {
                vida -= cantidad;
                presentadorEnemigo.MostrarDanio(cantidad);

                if(vida <= 0)
                {
                    vida = 0;
                    presentadorEnemigo.Morir();
                }
            }
        }

        public void RecibirCuracion(int cantidad)
        {
            if (EstaMuerto || vida >= vidaMaxima)
            {
                return;
            }

            int curacion = cantidad;

            if (vida + curacion > vidaMaxima)
            {
                curacion = vidaMaxima - vida;
            }

            vida += curacion;
            presentadorEnemigo.MostrarCuracion(curacion);
        }

        public override bool PuedeMoverseA(Celda celda)
        {
            return celda.EstaVacia() || celda.Contiene(this);
        }

        public virtual void ActualizarPosicion(float deltaTiempo)
        {
            tiempoAcumulado += deltaTiempo;
            float intervalo = 1f / velocidad;

            if (tiempoAcumulado >= intervalo)
            {
                tiempoAcumulado -= intervalo;
                Direccion direccion = estrategia.DecidirMovimiento(this);
                presentadorEnemigo.MoverEnemigo(direccion);
            }
        }
    }
}

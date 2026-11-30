namespace IncrementalExplosions.Partida
{
    public class Ronda
    {
        private float tiempoRestante;

        public int Numero { get; }

        public float TiempoRestante
        {
            get { return tiempoRestante; }
        }

        public bool EstaFinalizada
        {
            get { return tiempoRestante <= 0f; }
        }

        public Ronda(int numero, float duracion)
        {
            Numero = numero;
            tiempoRestante = duracion;
        }

        public void Actualizar(float deltaTiempo)
        {
            if (!EstaFinalizada)
            {
                tiempoRestante -= deltaTiempo;
                if (tiempoRestante < 0f)
                {
                    tiempoRestante = 0f;
                }
            }
        }
    }
}

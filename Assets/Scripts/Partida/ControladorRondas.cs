using System;

using IncrementalExplosions.Enemigos;

namespace IncrementalExplosions.Partida
{
    public class ControladorRondas
    {
        private readonly ProgresionRondas progresion;
        private readonly ControladorEnemigos controladorEnemigos;
        private Ronda rondaActual;

        public event Action<int> AlIniciarRonda;
        public event Action<int> AlIniciarHorda;
        public event Action AlFinalizarRonda;

        public int NumeroRonda
        {
            get { return rondaActual.Numero; }
        }

        public float TiempoRestante
        {
            get { return rondaActual.TiempoRestante; }
        }

        public bool EstaFinalizada
        {
            get { return rondaActual.EstaFinalizada; }
        }

        public int CantidadEnemigosHorda { get; private set; }

        public ControladorRondas(ProgresionRondas progresion, ControladorEnemigos controladorEnemigos)
        {
            this.progresion = progresion;
            this.controladorEnemigos = controladorEnemigos;
        }

        public void Iniciar(int numeroRonda)
        {
            progresion.Reiniciar();
            progresion.EstablecerNumeroRonda(numeroRonda);
            IniciarRondaActual();
        }

        public void Actualizar(float deltaTiempo)
        {
            if (!EstaFinalizada)
            {
                rondaActual.Actualizar(deltaTiempo);

                if (rondaActual.EstaFinalizada)
                {
                    AlFinalizarRonda?.Invoke();
                } else if (controladorEnemigos.EstaVacia)
                {
                    IniciarHorda();
                }
            }
        }

        public void IniciarSiguienteRonda()
        {
            progresion.Avanzar();
            IniciarRondaActual();
        }

        private void IniciarRondaActual()
        {
            rondaActual = new Ronda(progresion.NumeroRonda, progresion.ObtenerDuracion());
            CantidadEnemigosHorda = progresion.ObtenerCantidadEnemigos();

            AlIniciarRonda?.Invoke(rondaActual.Numero);
            IniciarHorda();
        }

        private void IniciarHorda()
        {
            AlIniciarHorda?.Invoke(CantidadEnemigosHorda);
        }
    }
}

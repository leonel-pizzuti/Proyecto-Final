using System;

using IncrementalExplosions.Economia;

namespace IncrementalExplosions.Partida
{
    public class ControladorPartida
    {
        private readonly ControladorRondas controladorRondas;
        private readonly FaseCombate faseCombate;
        private readonly FaseTienda faseTienda;
        private readonly ProgresionImpuestos progresionImpuestos;
        private readonly int rondaFinal;
        private readonly Func<int, FaseTrivia> crearFaseTrivia;
        private readonly Func<int, FaseImpuesto> crearFaseImpuesto;
        private readonly Func<bool, FaseFinPartida> crearFaseFinPartida;
        private IFasePartida faseActual;
        private FaseTrivia faseTriviaActual;
        private FaseImpuesto faseImpuestoActual;
        private ResultadoPartida resultado;

        public bool PermiteEntradaJugador
        {
            get { return faseActual != null && faseActual.PermiteEntradaJugador; }
        }

        public bool EstaEnTienda
        {
            get { return faseActual == faseTienda; }
        }

        public bool EstaEnTrivia
        {
            get { return faseTriviaActual != null && faseActual == faseTriviaActual; }
        }

        public bool EstaEnImpuesto
        {
            get { return faseImpuestoActual != null && faseActual == faseImpuestoActual; }
        }

        public bool EstaFinalizada
        {
            get { return resultado != ResultadoPartida.Ninguno; }
        }

        public ResultadoPartida Resultado
        {
            get { return resultado; }
        }

        public ControladorPartida(ControladorRondas controladorRondas,
                                  FaseCombate faseCombate,
                                  FaseTienda faseTienda,
                                  ProgresionImpuestos progresionImpuestos,
                                  int rondaFinal,
                                  Func<int, FaseTrivia> crearFaseTrivia,
                                  Func<int, FaseImpuesto> crearFaseImpuesto,
                                  Func<bool, FaseFinPartida> crearFaseFinPartida)
        {
            this.controladorRondas = controladorRondas;
            this.faseCombate = faseCombate;
            this.faseTienda = faseTienda;
            this.progresionImpuestos = progresionImpuestos;
            this.rondaFinal = rondaFinal;
            this.crearFaseTrivia = crearFaseTrivia;
            this.crearFaseImpuesto = crearFaseImpuesto;
            this.crearFaseFinPartida = crearFaseFinPartida;
            faseActual = faseCombate;

            controladorRondas.AlFinalizarRonda += ContinuarDespuesDeCombate;
        }

        public void Iniciar(int numeroRonda)
        {
            faseActual.Iniciar();
            controladorRondas.Iniciar(numeroRonda);
        }

        public void Actualizar(float deltaTiempo)
        {
            faseActual?.Actualizar(deltaTiempo);
        }

        public void ActualizarVista()
        {
            faseActual?.ActualizarVista();
        }

        public void ContinuarDesdeTienda()
        {
            if (!EstaEnTienda)
            {
                return;
            }

            IniciarSiguienteRonda();
        }

        public void ContinuarDespuesDeTrivia()
        {
            if (!EstaEnTrivia)
            {
                return;
            }

            int numeroRonda = controladorRondas.NumeroRonda;

            if (progresionImpuestos.DebeCobrar(numeroRonda))
            {
                int monto = progresionImpuestos.ObtenerMonto(numeroRonda);
                faseImpuestoActual = crearFaseImpuesto(monto);
                CambiarFase(faseImpuestoActual);
                return;
            }

            CambiarFase(faseTienda);
        }

        public void ContinuarDespuesDeImpuesto(bool pagado)
        {
            if (!EstaEnImpuesto)
            {
                return;
            }

            if (!pagado)
            {
                FinalizarPartida(false);
                return;
            }

            if (controladorRondas.NumeroRonda >= rondaFinal)
            {
                FinalizarPartida(true);
                return;
            }

            CambiarFase(faseTienda);
        }

        private void IniciarSiguienteRonda()
        {
            controladorRondas.IniciarSiguienteRonda();
            CambiarFase(faseCombate);
        }

        private void ContinuarDespuesDeCombate()
        {
            int numeroRonda = controladorRondas.NumeroRonda;
            faseTriviaActual = crearFaseTrivia(numeroRonda);
            CambiarFase(faseTriviaActual);
        }

        private void FinalizarPartida(bool victoria)
        {
            resultado = victoria ? ResultadoPartida.Victoria : ResultadoPartida.Derrota;
            CambiarFase(crearFaseFinPartida(victoria));
        }

        private void CambiarFase(IFasePartida nuevaFase)
        {
            faseActual?.Finalizar();
            faseActual = nuevaFase;
            faseActual.Iniciar();
        }
    }
}

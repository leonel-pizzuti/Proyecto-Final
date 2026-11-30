using System;

using IncrementalExplosions.Enemigos;
using IncrementalExplosions.Monedas;

namespace IncrementalExplosions.Partida
{
    public class FaseCombate : IFasePartida
    {
        private readonly ControladorRondas controladorRondas;
        private readonly ControladorEnemigos controladorEnemigos;
        private readonly ControladorMonedas controladorMonedas;
        private readonly Action<float> actualizarCombate;

        public bool PermiteEntradaJugador
        {
            get { return true; }
        }

        public FaseCombate(ControladorRondas controladorRondas,
                           ControladorEnemigos controladorEnemigos,
                           ControladorMonedas controladorMonedas,
                           Action<float> actualizarCombate)
        {
            this.controladorRondas = controladorRondas;
            this.controladorEnemigos = controladorEnemigos;
            this.controladorMonedas = controladorMonedas;
            this.actualizarCombate = actualizarCombate;
        }

        public void Iniciar()
        {
        }

        public void Actualizar(float deltaTiempo)
        {
            controladorRondas.Actualizar(deltaTiempo);

            if (!controladorRondas.EstaFinalizada)
            {
                controladorEnemigos.Actualizar(deltaTiempo);
                actualizarCombate(deltaTiempo);
            }
        }

        public void ActualizarVista()
        {
        }

        public void Finalizar()
        {
            controladorEnemigos.Limpiar();
            controladorMonedas.Limpiar();
        }
    }
}

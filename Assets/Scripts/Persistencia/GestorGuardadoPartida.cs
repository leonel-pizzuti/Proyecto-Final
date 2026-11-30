using System;

namespace IncrementalExplosions.Persistencia
{
    public class GestorGuardadoPartida
    {
        private readonly ServicioPartidaGuardada servicio;
        private readonly Func<bool> partidaIniciada;
        private readonly Func<bool> partidaFinalizada;
        private readonly Func<int> obtenerNumeroRonda;
        private readonly Func<bool> estaEnTienda;
        private readonly int rondaFinal;

        public bool HayPartidaGuardada
        {
            get { return servicio.HayPartidaGuardada; }
        }

        public GestorGuardadoPartida(ServicioPartidaGuardada servicio,
                                     Func<bool> partidaIniciada,
                                     Func<bool> partidaFinalizada,
                                     Func<int> obtenerNumeroRonda,
                                     Func<bool> estaEnTienda,
                                     int rondaFinal)
        {
            this.servicio = servicio;
            this.partidaIniciada = partidaIniciada;
            this.partidaFinalizada = partidaFinalizada;
            this.obtenerNumeroRonda = obtenerNumeroRonda;
            this.estaEnTienda = estaEnTienda;
            this.rondaFinal = rondaFinal;
        }

        public void GuardarRondaActual()
        {
            if (!PuedeGuardar())
            {
                return;
            }

            servicio.Guardar(obtenerNumeroRonda());
        }

        public void GuardarSiguienteRonda()
        {
            if (!PuedeGuardar())
            {
                return;
            }

            int siguienteRonda = obtenerNumeroRonda() + 1;

            if (siguienteRonda > rondaFinal)
            {
                return;
            }

            servicio.Guardar(siguienteRonda);
        }

        public void GuardarEnPausa()
        {
            if (!partidaIniciada() || !estaEnTienda())
            {
                return;
            }

            GuardarSiguienteRonda();
        }

        public bool IntentarRestaurar(out int rondaActual)
        {
            return servicio.IntentarRestaurar(out rondaActual);
        }

        public void Eliminar()
        {
            servicio.Eliminar();
        }

        private bool PuedeGuardar()
        {
            return partidaIniciada() && !partidaFinalizada();
        }
    }
}

using IncrementalExplosions.Economia;
using IncrementalExplosions.Jugadores;

namespace IncrementalExplosions.Persistencia
{
    public class ServicioPartidaGuardada
    {
        private readonly IRepositorioPartida repositorio;
        private readonly Jugador jugador;
        private readonly Tienda tienda;
        private readonly ProgresionImpuestos progresionImpuestos;
        private readonly int rondaFinal;

        public bool HayPartidaGuardada
        {
            get { return repositorio.Existe; }
        }

        public ServicioPartidaGuardada(IRepositorioPartida repositorio,
                                       Jugador jugador,
                                       Tienda tienda,
                                       ProgresionImpuestos progresionImpuestos,
                                       int rondaFinal)
        {
            this.repositorio = repositorio;
            this.jugador = jugador;
            this.tienda = tienda;
            this.progresionImpuestos = progresionImpuestos;
            this.rondaFinal = rondaFinal;
        }

        public void Guardar(int rondaActual)
        {
            PartidaGuardada partida = new PartidaGuardada
            {
                version = PartidaGuardada.VersionActual,
                rondaActual = rondaActual,
                dinero = jugador.Dinero,
                proximoImpuesto = progresionImpuestos.ObtenerMonto(
                    progresionImpuestos.ObtenerProximoCobro(rondaActual)
                )
            };

            foreach (Mejora mejora in tienda.Mejoras)
            {
                partida.mejoras.Add(new MejoraGuardada
                {
                    nombre = mejora.Nombre,
                    nivel = mejora.Nivel
                });
            }

            repositorio.Guardar(partida);
        }

        public bool IntentarRestaurar(out int rondaActual)
        {
            rondaActual = 0;

            if (!repositorio.IntentarCargar(out PartidaGuardada partida))
            {
                repositorio.Eliminar();
                return false;
            }

            jugador.RestaurarDinero(partida.dinero);

                foreach (MejoraGuardada guardada in partida.mejoras)
                {
                    Mejora mejora = tienda.ObtenerMejora(guardada.nombre);
                    mejora.EstablecerNivel(guardada.nivel);
                }

            rondaActual = partida.rondaActual;
            return true;
        }

        public void Eliminar()
        {
            repositorio.Eliminar();
        }
    }
}

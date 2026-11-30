using System;

using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public class PresentadorEnemigoTeletransportador : PresentadorEnemigo
    {
        private readonly ControladorAparicion controladorAparicion;
        private readonly EnemigoTeletransportador enemigoTeletransportador;

        public PresentadorEnemigoTeletransportador(
            VistaEnemigoTeletransportador vistaEnemigoTeletransportador,
            ControladorEntidades controladorEntidades,
            EnemigoTeletransportador enemigoTeletransportador,
            ControladorEnemigos controladorEnemigos,
            ControladorAparicion controladorAparicion,
            Action<Posicion, int> alMorir)
        {
            vistaEnemigo = vistaEnemigoTeletransportador;
            this.controladorEntidades = controladorEntidades;
            enemigo = enemigoTeletransportador;
            this.enemigoTeletransportador = enemigoTeletransportador;
            this.controladorEnemigos = controladorEnemigos;
            this.controladorAparicion = controladorAparicion;
            this.alMorir = alMorir;
        }

        public override void Teletransportar()
        {
            Celda destino = controladorAparicion.ObtenerCeldaLibre();
            enemigoTeletransportador.TeletransportarA(destino);
            ActualizarVista();
        }
    }
}

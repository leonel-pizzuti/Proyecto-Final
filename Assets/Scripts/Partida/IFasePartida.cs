namespace IncrementalExplosions.Partida
{
    public interface IFasePartida
    {
        bool PermiteEntradaJugador { get; }

        void Iniciar();

        void Actualizar(float deltaTiempo);

        void ActualizarVista();

        void Finalizar();
    }
}

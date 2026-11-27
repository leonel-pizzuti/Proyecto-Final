public interface IFasePartida
{
    bool PermiteEntradaJugador { get; }

    void Iniciar();

    void Actualizar(float deltaTiempo);

    void Finalizar();
}

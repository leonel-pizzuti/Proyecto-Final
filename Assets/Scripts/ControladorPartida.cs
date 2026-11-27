public class ControladorPartida
{
    private readonly ControladorRondas controladorRondas;
    private readonly FaseCombate faseCombate;
    private readonly FaseTienda faseTienda;
    private IFasePartida faseActual;

    public bool PermiteEntradaJugador
    {
        get { return faseActual.PermiteEntradaJugador; }
    }

    public bool EstaEnTienda
    {
        get { return faseActual == faseTienda; }
    }

    public ControladorPartida(ControladorRondas controladorRondas,
                              FaseCombate faseCombate,
                              FaseTienda faseTienda)
    {
        this.controladorRondas = controladorRondas;
        this.faseCombate = faseCombate;
        this.faseTienda = faseTienda;
        faseActual = faseCombate;

        controladorRondas.AlFinalizarRonda += AbrirTienda;
    }

    public void Iniciar()
    {
        faseActual.Iniciar();
        controladorRondas.Iniciar();
    }

    public void Actualizar(float deltaTiempo)
    {
        faseActual.Actualizar(deltaTiempo);
    }

    public void IniciarSiguienteRonda()
    {
        if (EstaEnTienda)
        {
            controladorRondas.IniciarSiguienteRonda();
            CambiarFase(faseCombate);
        }
    }

    private void AbrirTienda()
    {
        CambiarFase(faseTienda);
    }

    private void CambiarFase(IFasePartida nuevaFase)
    {
        faseActual.Finalizar();
        faseActual = nuevaFase;
        faseActual.Iniciar();
    }
}

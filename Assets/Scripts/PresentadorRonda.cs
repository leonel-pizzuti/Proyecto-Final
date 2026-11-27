public class PresentadorRonda
{
    private readonly ControladorRondas controladorRondas;
    private readonly ControladorEnemigos controladorEnemigos;
    private readonly VistaRonda vista;

    public PresentadorRonda(ControladorRondas controladorRondas,
                            ControladorEnemigos controladorEnemigos,
                            VistaRonda vista)
    {
        this.controladorRondas = controladorRondas;
        this.controladorEnemigos = controladorEnemigos;
        this.vista = vista;
    }

    public void ActualizarVista()
    {
        vista.Mostrar(
            controladorRondas.NumeroRonda,
            controladorRondas.TiempoRestante,
            controladorEnemigos.CantidadEnemigos
        );
    }
}

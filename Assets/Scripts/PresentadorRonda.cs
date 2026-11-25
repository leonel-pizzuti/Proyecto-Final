public class PresentadorRonda
{
    private readonly ControladorRondas controladorRondas;
    private readonly ManejadorPartida manejadorPartida;
    private readonly VistaRonda vista;

    public PresentadorRonda(ControladorRondas controladorRondas,
                            ManejadorPartida manejadorPartida,
                            VistaRonda vista)
    {
        this.controladorRondas = controladorRondas;
        this.manejadorPartida = manejadorPartida;
        this.vista = vista;
    }

    public void ActualizarVista()
    {
        vista.Mostrar(
            controladorRondas.NumeroRonda,
            controladorRondas.TiempoRestante,
            manejadorPartida.CantidadEnemigos
        );
    }
}

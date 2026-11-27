using System;

public class FaseCombate : IFasePartida
{
    private readonly ControladorRondas controladorRondas;
    private readonly ControladorEnemigos controladorEnemigos;
    private readonly ControladorMonedas controladorMonedas;
    private readonly Action<float> actualizarExplosiones;

    public bool PermiteEntradaJugador
    {
        get { return true; }
    }

    public FaseCombate(ControladorRondas controladorRondas,
                       ControladorEnemigos controladorEnemigos,
                       ControladorMonedas controladorMonedas,
                       Action<float> actualizarExplosiones)
    {
        this.controladorRondas = controladorRondas;
        this.controladorEnemigos = controladorEnemigos;
        this.controladorMonedas = controladorMonedas;
        this.actualizarExplosiones = actualizarExplosiones;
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
            actualizarExplosiones(deltaTiempo);    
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

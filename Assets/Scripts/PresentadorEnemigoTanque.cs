using System;

public class PresentadorEnemigoTanque : PresentadorEnemigo
{
    public PresentadorEnemigoTanque(VistaEnemigoTanque vistaEnemigoTanque,
                                    ControladorEntidades controladorEntidades,
                                    EnemigoTanque enemigoTanque,
                                    ControladorEnemigos controladorEnemigos,
                                    Action<Posicion, int> alMorir)
    {
        vistaEnemigo = vistaEnemigoTanque;
        this.controladorEntidades = controladorEntidades;
        enemigo = enemigoTanque;
        this.controladorEnemigos = controladorEnemigos;
        this.alMorir = alMorir;
    }
}

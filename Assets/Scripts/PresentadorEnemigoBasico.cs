using System;

public class PresentadorEnemigoBasico : PresentadorEnemigo
{
    public PresentadorEnemigoBasico(VistaEnemigoBasico vistaEnemigoBasico,
                                    ControladorEntidades controladorEntidades,
                                    EnemigoBasico enemigoBasico,
                                    ControladorEnemigos controladorEnemigos,
                                    Action<Posicion> alMorir)
    {
        vistaEnemigo = vistaEnemigoBasico;
        this.controladorEntidades = controladorEntidades;
        enemigo = enemigoBasico;
        this.controladorEnemigos = controladorEnemigos;
        this.alMorir = alMorir;
    }
}
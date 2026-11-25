using System;

public class PresentadorEnemigoBasico : PresentadorEnemigo
{
    public PresentadorEnemigoBasico(VistaEnemigoBasico vistaEnemigoBasico,
                                    ControladorEntidades controladorEntidades,
                                    EnemigoBasico enemigoBasico,
                                    ManejadorPartida manejadorPartida,
                                    Action<Posicion> alMorir)
    {
        vistaEnemigo = vistaEnemigoBasico;
        this.controladorEntidades = controladorEntidades;
        enemigo = enemigoBasico;
        this.manejadorPartida = manejadorPartida;
        this.alMorir = alMorir;
    }
}
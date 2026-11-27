using System;

public class PresentadorEnemigoAvaro : PresentadorEnemigo
{
    public PresentadorEnemigoAvaro(VistaEnemigoAvaro vistaEnemigoAvaro,
                                   ControladorEntidades controladorEntidades,
                                   EnemigoAvaro enemigoAvaro,
                                   ControladorEnemigos controladorEnemigos,
                                   Action<Posicion> alMorir)
    {
        vistaEnemigo = vistaEnemigoAvaro;
        this.controladorEntidades = controladorEntidades;
        enemigo = enemigoAvaro;
        this.controladorEnemigos = controladorEnemigos;
        this.alMorir = alMorir;
    }
}

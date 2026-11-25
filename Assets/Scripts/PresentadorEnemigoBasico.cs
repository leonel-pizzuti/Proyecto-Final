public class PresentadorEnemigoBasico : PresentadorEnemigo
{
    public PresentadorEnemigoBasico(VistaEnemigoBasico vistaEnemigoBasico,
                                    ControladorEntidades controladorEntidades,
                                    EnemigoBasico enemigoBasico)
    {
        vistaEnemigo = vistaEnemigoBasico;
        this.controladorEntidades = controladorEntidades;
        enemigo = enemigoBasico;
    }
}
public class PresentadorEnemigoBasico : PresentadorEnemigo
{
    public PresentadorEnemigoBasico(VistaEnemigoBasico vistaEnemigoBasico,
                                    ControladorEntidades controladorEntidades,
                                    EnemigoBasico enemigoBasico)
    {
        vistaEntidad = vistaEnemigoBasico;
        this.controladorEntidades = controladorEntidades;
        enemigo = enemigoBasico;
    }
}
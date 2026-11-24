public class EnemigoBasico : Enemigo
{
    public override void Colisionar(Entidad entidad)
    {
        
    }

    public EnemigoBasico(float tiempoAcumulado, float velocidad, 
                        PresentadorEnemigoBasico presentadorEnemigoBasico, 
                        MovimientoAleatorio movimientoAleatorio)
    {
        this.tiempoAcumulado = tiempoAcumulado;
        this.velocidad = velocidad;
        presentadorEnemigo = presentadorEnemigoBasico;
        estrategia = movimientoAleatorio;
    }
}
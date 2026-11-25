public class EnemigoBasico : Enemigo
{
    public EnemigoBasico(Celda celda, float velocidad, IEstrategiaMovimiento estrategia)
    {
        this.celda = celda;
        this.velocidad = velocidad;
        this.estrategia = estrategia;
    }

    public override void Colisionar(Entidad entidad)
    {
    }
}
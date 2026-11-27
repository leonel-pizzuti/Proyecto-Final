public class EnemigoEvasivo : Enemigo
{
    public EnemigoEvasivo(Celda celda, int vida, float velocidad, IEstrategiaMovimiento estrategia)
    {
        this.celda = celda;
        this.vida = vida;
        this.velocidad = velocidad;
        this.estrategia = estrategia;
    }

    public override void Colisionar(Entidad entidad)
    {
    }
}

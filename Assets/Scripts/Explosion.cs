using System.Collections.Generic;

public class Explosion : Entidad
{
    public int Radio { get; }
    public int Danio { get; }

    public Explosion(Celda celda, int radio, int danio)
    {
        this.celda = celda;
        Radio = radio;
        Danio = danio;
    }

    public override void Colisionar(Entidad entidad)
    {
        entidad.RecibirDanio(Danio);
    }

    public List<Posicion> ObtenerPosicionesAfectadas()
    {
        List<Posicion> posiciones = new List<Posicion>();

        /*if (celda == null)
        {
            return posiciones;
        }*/

        int x = celda.posicion.X;
        int y = celda.posicion.Y;

        posiciones.Add(new Posicion(x, y));

        for (int i = 1; i <= Radio; i++)
        {
            posiciones.Add(new Posicion(x + i, y));
            posiciones.Add(new Posicion(x - i, y));
            posiciones.Add(new Posicion(x, y + i));
            posiciones.Add(new Posicion(x, y - i));
        }

        return posiciones;
    }
}

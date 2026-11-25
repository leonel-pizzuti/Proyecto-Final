using System.Collections.Generic;

public class ManejadorPartida
{
    private readonly List<Enemigo> enemigos = new List<Enemigo>();

    public void AgregarEnemigo(Enemigo enemigo)
    {
        enemigos.Add(enemigo);
    }

    public void RemoverEnemigo(Enemigo enemigo)
    {
        enemigos.Remove(enemigo);
    }

    public void Actualizar(float deltaTiempo)
    {
        foreach (Enemigo enemigo in enemigos)
        {
            enemigo.ActualizarPosicion(deltaTiempo);
        }
    }
}
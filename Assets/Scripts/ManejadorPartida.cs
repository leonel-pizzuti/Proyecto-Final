using System.Collections.Generic;

public class ManejadorPartida
{
    private readonly List<Enemigo> enemigos;

    public void Actualizar(float deltaTiempo)
    {
        foreach (Enemigo enemigo in enemigos)
        {
            enemigo.ActualizarPosicion(deltaTiempo);
        }
    }
}
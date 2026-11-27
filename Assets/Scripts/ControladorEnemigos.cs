using System.Collections.Generic;

public class ControladorEnemigos
{
    private readonly List<Enemigo> enemigos = new List<Enemigo>();

    public int CantidadEnemigos
    {
        get { return enemigos.Count; }
    }

    public bool EstaVacia
    {
        get { return enemigos.Count == 0; }
    }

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

    public void Limpiar()
    {
        foreach (Enemigo enemigo in new List<Enemigo>(enemigos))
        {
            enemigo.Descartar();
        }

        enemigos.Clear();
    }
}
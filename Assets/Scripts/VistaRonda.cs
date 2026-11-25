using UnityEngine;

public class VistaRonda
{
    public void Mostrar(int numeroRonda, float tiempoRestante, int cantidadEnemigos)
    {
        GUI.Label(
            new Rect(10, 10, 500, 20),
            $"Ronda {numeroRonda} | Tiempo: {tiempoRestante:0.0}s | Enemigos: {cantidadEnemigos}"
        );
    }
}

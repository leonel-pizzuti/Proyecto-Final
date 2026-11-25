using System;

public class ProgresionRondas
{
    private readonly float duracionRonda;
    private readonly int enemigosBasePorHorda;
    private readonly int incrementoEnemigosPorRonda;
    private readonly int maximoEnemigosPorHorda;

    public int NumeroRonda { get; private set; }

    public ProgresionRondas(float duracionRonda,
                            int enemigosBasePorHorda,
                            int incrementoEnemigosPorRonda,
                            int maximoEnemigosPorHorda)
    {
        this.duracionRonda = duracionRonda;
        this.enemigosBasePorHorda = enemigosBasePorHorda;
        this.incrementoEnemigosPorRonda = incrementoEnemigosPorRonda;
        this.maximoEnemigosPorHorda = maximoEnemigosPorHorda;
    }

    public void Reiniciar()
    {
        NumeroRonda = 0;
    }

    public void Avanzar()
    {
        NumeroRonda++;
    }

    public float ObtenerDuracion()
    {
        return duracionRonda;
    }

    public int ObtenerCantidadEnemigos()
    {
        int cantidad = enemigosBasePorHorda + (NumeroRonda - 1) * incrementoEnemigosPorRonda;
        return Math.Min(cantidad, maximoEnemigosPorHorda);
    }
}

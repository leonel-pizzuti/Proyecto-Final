using System;

public class ControladorAparicion
{
    private const int IntentosMaximos = 100;

    private readonly Grilla grilla;
    private readonly Random random = new Random();

    public ControladorAparicion(Grilla grilla)
    {
        this.grilla = grilla;
    }

    public Celda ObtenerCeldaLibre()
    {
        for (int intento = 0; intento < IntentosMaximos; intento++)
        {
            int x = random.Next(grilla.Tamano);
            int y = random.Next(grilla.Tamano);
            Celda celda = grilla.ObtenerCelda(x, y);

            if (celda.EstaVacia())
            {
                return celda;
            }
        }

        return null;
    }
}

using System;
using Unity.VisualScripting;

public class MovimientoAleatorio : IEstrategiaMovimiento
{
    private Random random;
    private Direccion direccion;

    public Direccion DecidirMovimiento(Enemigo enemigo)
    {
        int opcion = random.Next(1, 6);
        switch (opcion)
        {
            case 1:
                direccion = Direccion.Nula;
                break;
            case 2:
                direccion = Direccion.Arriba;
                break;
            case 3:
                direccion = Direccion.Abajo;
                break;
            case 4:
                direccion = Direccion.Izquierda;
                break;
            case 5:
                direccion = Direccion.Derecha;
                break;
        }
        
        return direccion;
    }
}
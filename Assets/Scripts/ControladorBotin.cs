using System.Collections.Generic;

public class ControladorBotin
{
    private static readonly Direccion[] DireccionesAdyacentes =
    {
        Direccion.Arriba,
        Direccion.Abajo,
        Direccion.Izquierda,
        Direccion.Derecha
    };

    private readonly Grilla grilla;

    public ControladorBotin(Grilla grilla)
    {
        this.grilla = grilla;
    }

    public List<Celda> ObtenerCeldasAdyacentesVacias(Posicion posicion)
    {
        List<Celda> celdas = new List<Celda>();

        foreach (Direccion direccion in DireccionesAdyacentes)
        {
            Celda celda = grilla.ObtenerCelda(posicion.X + direccion.dx, posicion.Y + direccion.dy);

            if (celda != null && celda.EstaVacia())
            {
                celdas.Add(celda);
            }
        }

        return celdas;
    }
}

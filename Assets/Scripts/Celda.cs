using System.Collections.Generic;
using Unity.VisualScripting;

public class Celda
{
    public Posicion posicion { get; set; }
    private List<Entidad> entidades;

    public Celda(int x, int y)
    {
        posicion = new Posicion(x, y);
        entidades = new List<Entidad>();
    }

    public void AgregarEntidad(Entidad entidad)
    {
        entidades.Add(entidad);
    }

    public void RemoverEntidad(Entidad entidad)
    {
        entidades.Remove(entidad);
    }

}
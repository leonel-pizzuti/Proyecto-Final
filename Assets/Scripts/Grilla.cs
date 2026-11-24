public class Grilla
{
    private const int TAMANO = 20;
    private Celda[,] celdas;

    public Grilla()
    {
        celdas = new Celda[TAMANO, TAMANO];
        InicializarCeldas();
    }

    public Celda ObtenerCelda(int x, int y)
    {
        if (x < 0 || x >= TAMANO || y < 0 || y >= TAMANO)
        {
            return null;
        }

        return celdas[x, y];
    }

    private void InicializarCeldas()
    {
        for(int i = 0; i < TAMANO; i++)
        {
            for(int j = 0; j < TAMANO; j++)
            {
                celdas[i, j] = new Celda(i, j);
            }
        }
    }

    public bool IntentarMover(Entidad entidad, Direccion direccion)
    {
        Posicion posicionEntidad = entidad.celda.posicion;
        Posicion destino = new Posicion(posicionEntidad.X + direccion.dx, posicionEntidad.Y + direccion.dy);

        if (EsValida(destino))
        {
            celdas[posicionEntidad.X, posicionEntidad.Y].RemoverEntidad(entidad);
            celdas[destino.X, destino.Y].AgregarEntidad(entidad);
            entidad.celda = celdas[destino.X, destino.Y];
            return true;
        }

        return false;
    }

    private bool EsValida(Posicion posicion)
    {
        return (posicion.X >= 0 && posicion.X < TAMANO) && (posicion.Y >= 0 && posicion.Y < TAMANO);
    }
}
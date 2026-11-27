using System.Collections.Generic;

public class ControladorMonedas
{
    private readonly List<Moneda> monedas = new List<Moneda>();

    public void Registrar(Moneda moneda)
    {
        monedas.Add(moneda);
    }

    public void ActualizarAnimaciones(float deltaTiempo)
    {
        foreach (Moneda moneda in monedas)
        {
            moneda.ActualizarAnimacion(deltaTiempo);
        }
    }

    public void Recolectar(Moneda moneda, Entidad recolector)
    {
        monedas.Remove(moneda);
        moneda.celda.RemoverEntidad(moneda);
        recolector.RecibirMoneda(moneda);
    }

    public void Limpiar()
    {
        foreach (Moneda moneda in new List<Moneda>(monedas))
        {
            moneda.Descartar();
        }

        monedas.Clear();
    }
}

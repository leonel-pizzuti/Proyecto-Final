using System;
using System.Collections.Generic;

public class PresentadorTienda
{
    private readonly Tienda tienda;
    private readonly Jugador jugador;
    private readonly VistaTienda vista;
    private readonly Action alIniciarSiguienteRonda;

    public PresentadorTienda(Tienda tienda,
                             Jugador jugador,
                             VistaTienda vista,
                             Action alIniciarSiguienteRonda)
    {
        this.tienda = tienda;
        this.jugador = jugador;
        this.vista = vista;
        this.alIniciarSiguienteRonda = alIniciarSiguienteRonda;
    }

    public void ActualizarVista()
    {
        List<MejoraVista> mejoras = new List<MejoraVista>();

        foreach (Mejora mejora in tienda.Mejoras)
        {
            mejoras.Add(new MejoraVista(
                mejora.Nombre,
                mejora.ObtenerValorActual(),
                mejora.Nivel,
                mejora.PrecioActual,
                jugador.Dinero >= mejora.PrecioActual
            ));
        }

        vista.Mostrar(jugador.Dinero, mejoras);
    }

    public void Comprar(int indice)
    {
        tienda.IntentarComprar(tienda.Mejoras[indice], jugador);
    }

    public void IniciarSiguienteRonda()
    {
        alIniciarSiguienteRonda?.Invoke();
    }
}

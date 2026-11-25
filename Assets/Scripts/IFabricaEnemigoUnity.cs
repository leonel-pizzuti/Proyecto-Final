using System;

public interface IFabricaEnemigoUnity
{
    int RondaDesde { get; }

    ResultadoCreacionEnemigo Crear(Celda celda,
                                   ControladorEntidades controladorEntidades,
                                   ManejadorPartida manejadorPartida,
                                   Action<Posicion> alMorir);
}

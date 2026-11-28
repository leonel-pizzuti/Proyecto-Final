using System;
using UnityEngine;

public class FabricaEnemigoEvasivoUnity : IFabricaEnemigoUnity
{
    private readonly int vida;
    private readonly float velocidad;
    private readonly GameObject prefabEnemigoEvasivo;
    private readonly Func<Posicion> obtenerPosicionJugador;

    public int RondaDesde
    {
        get { return 6; }
    }

    public FabricaEnemigoEvasivoUnity(int vida,
                                      float velocidad,
                                      GameObject prefabEnemigoEvasivo,
                                      Func<Posicion> obtenerPosicionJugador)
    {
        this.vida = vida;
        this.velocidad = velocidad;
        this.prefabEnemigoEvasivo = prefabEnemigoEvasivo;
        this.obtenerPosicionJugador = obtenerPosicionJugador;
    }

    public ResultadoCreacionEnemigo Crear(Celda celda,
                                          ControladorEntidades controladorEntidades,
                                          ControladorEnemigos controladorEnemigos,
                                          Action<Posicion, int> alMorir)
    {
        MovimientoEvasivo movimiento = new MovimientoEvasivo(
            obtenerPosicionJugador,
            controladorEntidades
        );
        EnemigoEvasivo enemigo = new EnemigoEvasivo(celda, vida, velocidad, movimiento);

        GameObject objetoEnemigo = UnityEngine.Object.Instantiate(prefabEnemigoEvasivo);
        objetoEnemigo.name = "EnemigoEvasivo";

        VistaEnemigoEvasivo vistaEnemigo = new VistaEnemigoEvasivo(objetoEnemigo.transform);
        PresentadorEnemigoEvasivo presentadorEnemigo = new PresentadorEnemigoEvasivo(
            vistaEnemigo,
            controladorEntidades,
            enemigo,
            controladorEnemigos,
            alMorir
        );

        enemigo.AsignarPresentador(presentadorEnemigo);

        return new ResultadoCreacionEnemigo(enemigo, presentadorEnemigo);
    }
}

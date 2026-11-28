using System;
using UnityEngine;

public class FabricaEnemigoAvaroUnity : IFabricaEnemigoUnity
{
    private readonly int vida;
    private readonly float velocidad;
    private readonly GameObject prefabEnemigoAvaro;
    private readonly ControladorMonedas controladorMonedas;

    public int RondaDesde
    {
        get { return 11; }
    }

    public FabricaEnemigoAvaroUnity(int vida,
                                    float velocidad,
                                    GameObject prefabEnemigoAvaro,
                                    ControladorMonedas controladorMonedas)
    {
        this.vida = vida;
        this.velocidad = velocidad;
        this.prefabEnemigoAvaro = prefabEnemigoAvaro;
        this.controladorMonedas = controladorMonedas;
    }

    public ResultadoCreacionEnemigo Crear(Celda celda,
                                          ControladorEntidades controladorEntidades,
                                          ControladorEnemigos controladorEnemigos,
                                          Action<Posicion, int> alMorir)
    {
        MovimientoAvaro movimiento = new MovimientoAvaro(controladorMonedas, controladorEntidades);
        EnemigoAvaro enemigo = new EnemigoAvaro(celda, vida, velocidad, movimiento);

        GameObject objetoEnemigo = UnityEngine.Object.Instantiate(prefabEnemigoAvaro);
        objetoEnemigo.name = "EnemigoAvaro";

        VistaEnemigoAvaro vistaEnemigo = new VistaEnemigoAvaro(objetoEnemigo.transform);
        PresentadorEnemigoAvaro presentadorEnemigo = new PresentadorEnemigoAvaro(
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

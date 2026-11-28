using System;
using UnityEngine;

public class FabricaEnemigoTeletransportadorUnity : IFabricaEnemigoUnity
{
    private readonly int vida;
    private readonly float velocidad;
    private readonly GameObject prefabEnemigoTeletransportador;
    private readonly float intervaloTeletransporte;
    private readonly ControladorAparicion controladorAparicion;

    public int RondaDesde
    {
        get { return 25; }
    }

    public FabricaEnemigoTeletransportadorUnity(int vida,
                                                float velocidad,
                                                GameObject prefabEnemigoTeletransportador,
                                                float intervaloTeletransporte,
                                                ControladorAparicion controladorAparicion)
    {
        this.vida = vida;
        this.velocidad = velocidad;
        this.prefabEnemigoTeletransportador = prefabEnemigoTeletransportador;
        this.intervaloTeletransporte = intervaloTeletransporte;
        this.controladorAparicion = controladorAparicion;
    }

    public ResultadoCreacionEnemigo Crear(Celda celda,
                                          ControladorEntidades controladorEntidades,
                                          ControladorEnemigos controladorEnemigos,
                                          Action<Posicion, int> alMorir)
    {
        EnemigoTeletransportador enemigo = new EnemigoTeletransportador(
            celda,
            vida,
            velocidad,
            new MovimientoAleatorio(),
            intervaloTeletransporte
        );

        GameObject objetoEnemigo = UnityEngine.Object.Instantiate(prefabEnemigoTeletransportador);
        objetoEnemigo.name = "EnemigoTeletransportador";

        VistaEnemigoTeletransportador vistaEnemigo = new VistaEnemigoTeletransportador(objetoEnemigo.transform);
        PresentadorEnemigoTeletransportador presentadorEnemigo = new PresentadorEnemigoTeletransportador(
            vistaEnemigo,
            controladorEntidades,
            enemigo,
            controladorEnemigos,
            controladorAparicion,
            alMorir
        );

        enemigo.AsignarPresentador(presentadorEnemigo);

        return new ResultadoCreacionEnemigo(enemigo, presentadorEnemigo);
    }
}

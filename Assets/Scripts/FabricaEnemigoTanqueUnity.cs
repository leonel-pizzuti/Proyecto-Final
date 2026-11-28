using System;
using UnityEngine;

public class FabricaEnemigoTanqueUnity : IFabricaEnemigoUnity
{
    private readonly int vida;
    private readonly float velocidad;
    private readonly GameObject prefabEnemigoTanque;

    public int RondaDesde
    {
        get { return 16; }
    }

    public FabricaEnemigoTanqueUnity(int vida, float velocidad, GameObject prefabEnemigoTanque)
    {
        this.vida = vida;
        this.velocidad = velocidad;
        this.prefabEnemigoTanque = prefabEnemigoTanque;
    }

    public ResultadoCreacionEnemigo Crear(Celda celda,
                                          ControladorEntidades controladorEntidades,
                                          ControladorEnemigos controladorEnemigos,
                                          Action<Posicion, int> alMorir)
    {
        EnemigoTanque enemigo = new EnemigoTanque(celda, vida, velocidad, new MovimientoAleatorio());

        GameObject objetoEnemigo = UnityEngine.Object.Instantiate(prefabEnemigoTanque);
        objetoEnemigo.name = "EnemigoTanque";

        VistaEnemigoTanque vistaEnemigo = new VistaEnemigoTanque(objetoEnemigo.transform);
        PresentadorEnemigoTanque presentadorEnemigo = new PresentadorEnemigoTanque(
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

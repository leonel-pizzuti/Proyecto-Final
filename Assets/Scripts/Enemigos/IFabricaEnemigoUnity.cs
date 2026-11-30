using System;

using IncrementalExplosions.Monedas;
using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public interface IFabricaEnemigoUnity
    {
        int RondaDesde { get; }

        IFabricaMonedaUnity FabricaMonedaBotin { get; }

        ResultadoCreacionEnemigo Crear(Celda celda,
                                       ControladorEntidades controladorEntidades,
                                       ControladorEnemigos controladorEnemigos,
                                       Action<Posicion, int> alMorir);
    }
}

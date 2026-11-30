using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Monedas
{
    public interface IFabricaMonedaUnity
    {
        ResultadoCreacionMoneda Crear(Celda celda, ControladorMonedas controladorMonedas);
    }
}

using UnityEngine;

using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Monedas
{
    public class FabricaMonedaOroUnity : IFabricaMonedaUnity
    {
        public ResultadoCreacionMoneda Crear(Celda celda, ControladorMonedas controladorMonedas)
        {
            MonedaOro moneda = new MonedaOro(celda);

            GameObject objetoMoneda = new GameObject("MonedaOro");

            VistaMonedaOro vistaMoneda = new VistaMonedaOro(objetoMoneda.transform);
            PresentadorMonedaOro presentadorMoneda = new PresentadorMonedaOro(
                moneda,
                vistaMoneda,
                controladorMonedas
            );

            moneda.AsignarPresentador(presentadorMoneda);

            return new ResultadoCreacionMoneda(moneda, presentadorMoneda);
        }
    }
}

using UnityEngine;

using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Monedas
{
    public class FabricaMonedaPlataUnity : IFabricaMonedaUnity
    {
        public ResultadoCreacionMoneda Crear(Celda celda, ControladorMonedas controladorMonedas)
        {
            MonedaPlata moneda = new MonedaPlata(celda);

            GameObject objetoMoneda = new GameObject("MonedaPlata");

            VistaMonedaPlata vistaMoneda = new VistaMonedaPlata(objetoMoneda.transform);
            PresentadorMonedaPlata presentadorMoneda = new PresentadorMonedaPlata(
                moneda,
                vistaMoneda,
                controladorMonedas
            );

            moneda.AsignarPresentador(presentadorMoneda);

            return new ResultadoCreacionMoneda(moneda, presentadorMoneda);
        }
    }
}

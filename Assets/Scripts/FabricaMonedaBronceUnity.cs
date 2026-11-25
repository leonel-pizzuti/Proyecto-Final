using UnityEngine;

public class FabricaMonedaBronceUnity : IFabricaMonedaUnity
{
    public ResultadoCreacionMoneda Crear(Celda celda, ControladorMonedas controladorMonedas)
    {
        MonedaBronce moneda = new MonedaBronce(celda);

        GameObject objetoMoneda = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        objetoMoneda.name = "MonedaBronce";

        VistaMonedaBronce vistaMoneda = new VistaMonedaBronce(objetoMoneda.transform);
        PresentadorMonedaBronce presentadorMoneda = new PresentadorMonedaBronce(
            moneda,
            vistaMoneda,
            controladorMonedas
        );

        moneda.AsignarPresentador(presentadorMoneda);

        return new ResultadoCreacionMoneda(moneda, presentadorMoneda);
    }
}

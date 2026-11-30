namespace IncrementalExplosions.Monedas
{
    public class PresentadorMonedaPlata : PresentadorMoneda
    {
        public PresentadorMonedaPlata(MonedaPlata moneda,
                                      VistaMonedaPlata vista,
                                      ControladorMonedas controladorMonedas)
        {
            this.moneda = moneda;
            vistaMoneda = vista;
            this.controladorMonedas = controladorMonedas;
        }
    }
}

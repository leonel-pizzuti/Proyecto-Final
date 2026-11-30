namespace IncrementalExplosions.Monedas
{
    public class PresentadorMonedaOro : PresentadorMoneda
    {
        public PresentadorMonedaOro(MonedaOro moneda,
                                    VistaMonedaOro vista,
                                    ControladorMonedas controladorMonedas)
        {
            this.moneda = moneda;
            vistaMoneda = vista;
            this.controladorMonedas = controladorMonedas;
        }
    }
}

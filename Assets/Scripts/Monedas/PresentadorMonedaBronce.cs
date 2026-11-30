namespace IncrementalExplosions.Monedas
{
    public class PresentadorMonedaBronce : PresentadorMoneda
    {
        public PresentadorMonedaBronce(MonedaBronce moneda,
                                       VistaMonedaBronce vista,
                                       ControladorMonedas controladorMonedas)
        {
            this.moneda = moneda;
            vistaMoneda = vista;
            this.controladorMonedas = controladorMonedas;
        }
    }
}

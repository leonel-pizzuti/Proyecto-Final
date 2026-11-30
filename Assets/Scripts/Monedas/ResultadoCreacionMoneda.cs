namespace IncrementalExplosions.Monedas
{
    public class ResultadoCreacionMoneda
    {
        public Moneda Moneda { get; }
        public PresentadorMoneda Presentador { get; }

        public ResultadoCreacionMoneda(Moneda moneda, PresentadorMoneda presentador)
        {
            Moneda = moneda;
            Presentador = presentador;
        }
    }
}

using IncrementalExplosions.Monedas;
using IncrementalExplosions.Nucleo;
using IncrementalExplosions.Trivia;

namespace IncrementalExplosions.Jugadores
{
    public class Jugador : Entidad
    {
        public int Dinero { get; private set; }
        public int DineroObtenidoEnRonda { get; private set; }

        public override bool PuedeRecolectarMonedas
        {
            get { return true; }
        }

        public Jugador(Celda celda)
        {
            this.celda = celda;
        }

        public override void Colisionar(Entidad entidad)
        {
        }

        public override void RecibirMoneda(Moneda moneda)
        {
            Dinero += moneda.Valor;
            DineroObtenidoEnRonda += moneda.Valor;
        }

        public void IniciarRonda()
        {
            DineroObtenidoEnRonda = 0;
        }

        public void RestaurarDinero(int cantidad)
        {
            Dinero = cantidad;
        }

        public void AplicarResultadoTrivia(ResultadoTrivia resultado)
        {
            if (resultado == ResultadoTrivia.SinResponder)
            {
                return;
            }

            int gananciasFinales = resultado == ResultadoTrivia.Correcta
                ? DineroObtenidoEnRonda * 2
                : DineroObtenidoEnRonda / 2;

            Dinero += gananciasFinales - DineroObtenidoEnRonda;
        }

        public bool IntentarGastar(int cantidad)
        {
            if (Dinero < cantidad)
            {
                return false;
            }

            Dinero -= cantidad;
            return true;
        }
    }
}

using System;

using IncrementalExplosions.Jugadores;

namespace IncrementalExplosions.Trivia
{
    public class PresentadorTrivia
    {
        private BancoPreguntasTrivia banco;
        private readonly Jugador jugador;
        private readonly VistaTrivia vista;
        private EstadoTrivia estado;
        private int numeroRonda;
        private int gananciasRonda;
        private PreguntaTrivia pregunta;
        private ResultadoTrivia resultado;
        private Action alContinuar;

        public PresentadorTrivia(BancoPreguntasTrivia banco, Jugador jugador, VistaTrivia vista)
        {
            this.banco = banco;
            this.jugador = jugador;
            this.vista = vista;

            vista.AlParticipar += Participar;
            vista.AlNoParticipar += NoParticipar;
            vista.AlResponder += Responder;
            vista.AlContinuar += Continuar;
        }

        public void EstablecerBanco(BancoPreguntasTrivia nuevoBanco)
        {
            banco = nuevoBanco;
        }

        public void Configurar(int numeroRonda, int gananciasRonda, Action alContinuar)
        {
            this.numeroRonda = numeroRonda;
            this.gananciasRonda = gananciasRonda;
            this.alContinuar = alContinuar;
            pregunta = null;
            resultado = ResultadoTrivia.SinResponder;
            estado = EstadoTrivia.Invitacion;
        }

        public void ActualizarVista()
        {
            if (estado == EstadoTrivia.Invitacion)
            {
                vista.MostrarInvitacion(numeroRonda, gananciasRonda, jugador.Dinero);
            } else if (estado == EstadoTrivia.Pregunta)
            {
                vista.MostrarPregunta(numeroRonda, gananciasRonda, pregunta);
            } else // EstadoTrivia = Resultado
            {
                vista.MostrarResultado(numeroRonda, gananciasRonda, pregunta, resultado, jugador.Dinero);
            }

        }

        public void Ocultar()
        {
            vista.Ocultar();
        }

        public void Participar()
        {
            pregunta = banco.ObtenerParaRonda(numeroRonda);
            estado = EstadoTrivia.Pregunta;
        }

        public void NoParticipar()
        {
            resultado = ResultadoTrivia.SinResponder;
            jugador.AplicarResultadoTrivia(resultado);
            estado = EstadoTrivia.Resultado;
        }

        public void Responder(int indice)
        {
            resultado = pregunta.EsCorrecta(indice) ? ResultadoTrivia.Correcta : ResultadoTrivia.Incorrecta;
            jugador.AplicarResultadoTrivia(resultado);
            estado = EstadoTrivia.Resultado;
        }

        public void Continuar()
        {
            alContinuar?.Invoke();
        }
    }
}

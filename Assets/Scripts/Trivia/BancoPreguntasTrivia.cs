using System.Collections.Generic;

using IncrementalExplosions.Partida;

namespace IncrementalExplosions.Trivia
{
    public class BancoPreguntasTrivia
    {
        private readonly Dictionary<int, PreguntaTrivia> preguntasPorRonda;

        public BancoPreguntasTrivia(IEnumerable<PreguntaTrivia> preguntas)
        {
            preguntasPorRonda = new Dictionary<int, PreguntaTrivia>();

            foreach (PreguntaTrivia pregunta in preguntas)
            {
                preguntasPorRonda[pregunta.Ronda] = pregunta;
            }
        }

        public PreguntaTrivia ObtenerParaRonda(int numeroRonda)
        {
            PreguntaTrivia pregunta;
            preguntasPorRonda.TryGetValue(numeroRonda, out pregunta);
            return pregunta;
        }
    }
}

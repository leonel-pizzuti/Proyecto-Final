using System.Collections.Generic;

using IncrementalExplosions.Partida;

namespace IncrementalExplosions.Trivia
{
    public class PreguntaTrivia
    {
        private readonly List<string> opciones;

        public string Texto { get; private set; }
        public IReadOnlyList<string> Opciones { get { return opciones; } }
        public int IndiceCorrecto { get; private set; }
        public int Ronda { get; private set; }

        public PreguntaTrivia(string texto,
                              IEnumerable<string> opciones,
                              int indiceCorrecto,
                              int ronda)
        {
            this.opciones = new List<string>(opciones);

            Texto = texto;
            IndiceCorrecto = indiceCorrecto;
            Ronda = ronda;
        }

        public bool EsCorrecta(int indice)
        {
            return indice == IndiceCorrecto;
        }
    }
}

using System.Collections.Generic;

namespace IncrementalExplosions.Trivia
{
    public static class ValidadorPreguntasTrivia
    {
        public static bool EsValido(BancoPreguntasJson banco,
                                    int cantidadEsperada,
                                    out string error)
        {
            error = string.Empty;

            if (banco == null || banco.preguntas == null)
            {
                error = "El banco de preguntas está vacío.";
                return false;
            }

            if (banco.preguntas.Length != cantidadEsperada)
            {
                error = $"Se esperaban {cantidadEsperada} preguntas y se recibieron {banco.preguntas.Length}.";
                return false;
            }

            HashSet<int> rondas = new HashSet<int>();

            for (int i = 0; i < banco.preguntas.Length; i++)
            {
                PreguntaTriviaJson pregunta = banco.preguntas[i];

                if (pregunta == null)
                {
                    error = $"La pregunta {i + 1} es nula.";
                    return false;
                }

                if (string.IsNullOrWhiteSpace(pregunta.texto))
                {
                    error = $"La pregunta {i + 1} no tiene texto.";
                    return false;
                }

                if (pregunta.opciones == null || pregunta.opciones.Length != 4)
                {
                    error = $"La pregunta {i + 1} debe tener exactamente 4 opciones.";
                    return false;
                }

                for (int j = 0; j < pregunta.opciones.Length; j++)
                {
                    if (string.IsNullOrWhiteSpace(pregunta.opciones[j]))
                    {
                        error = $"La opción {j + 1} de la pregunta {i + 1} está vacía.";
                        return false;
                    }
                }

                if (pregunta.indiceCorrecto < 0 || pregunta.indiceCorrecto >= 4)
                {
                    error = $"La pregunta {i + 1} tiene un índice correcto inválido.";
                    return false;
                }

                if (pregunta.ronda < 1 || pregunta.ronda > cantidadEsperada)
                {
                    error = $"La pregunta {i + 1} tiene una ronda fuera de rango.";
                    return false;
                }

                if (!rondas.Add(pregunta.ronda))
                {
                    error = $"La ronda {pregunta.ronda} está repetida.";
                    return false;
                }
            }

            return true;
        }
    }
}

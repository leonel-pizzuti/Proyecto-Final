using System;
using System.Collections;

namespace IncrementalExplosions.Trivia
{
    public interface IProveedorPreguntasTrivia
    {
        bool EstaConfigurado { get; }

        IEnumerator Obtener(int cantidadPreguntas,
                            Action<BancoPreguntasJson> alExito,
                            Action<string> alError);
    }
}

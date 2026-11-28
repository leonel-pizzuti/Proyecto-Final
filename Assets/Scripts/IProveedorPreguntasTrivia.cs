using System;
using System.Collections;

public interface IProveedorPreguntasTrivia
{
    bool EstaConfigurado { get; }

    IEnumerator Obtener(int cantidadPreguntas,
                        Action<BancoPreguntasJson> alExito,
                        Action<string> alError);
}

using System;
using System.Collections;
using UnityEngine;

namespace IncrementalExplosions.Trivia
{
    public class ServicioTriviaJuego
    {
        private readonly CargadorPreguntasTrivia cargador;
        private readonly IProveedorPreguntasTrivia proveedor;
        private readonly PresentadorTrivia presentador;
        private readonly int cantidadPreguntas;

        public bool EstaConfigurado
        {
            get { return proveedor != null && proveedor.EstaConfigurado; }
        }

        public ServicioTriviaJuego(CargadorPreguntasTrivia cargador,
                                   IProveedorPreguntasTrivia proveedor,
                                   PresentadorTrivia presentador,
                                   int cantidadPreguntas)
        {
            this.cargador = cargador;
            this.proveedor = proveedor;
            this.presentador = presentador;
            this.cantidadPreguntas = cantidadPreguntas;
        }

        public IEnumerator ActualizarBanco()
        {
            BancoPreguntasJson bancoApi = null;
            string errorApi = string.Empty;

            yield return proveedor.Obtener(
                cantidadPreguntas,
                banco => bancoApi = banco,
                error => errorApi = error
            );

            string errorValidacion = string.Empty;
            bool bancoValido = bancoApi != null &&
                ValidadorPreguntasTrivia.EsValido(bancoApi, cantidadPreguntas, out errorValidacion);

            if (bancoValido)
            {
                AplicarBanco(bancoApi);
                yield break;
            }

            string detalle = !string.IsNullOrWhiteSpace(errorApi)
                ? errorApi
                : errorValidacion;

            Debug.LogWarning(
                "No se pudieron obtener preguntas nuevas de la API. " +
                "Se usará el banco local. " + detalle
            );
        }

        private void AplicarBanco(BancoPreguntasJson bancoApi)
        {
            Array.Sort(bancoApi.preguntas, (a, b) => a.ronda.CompareTo(b.ronda));

            if (!cargador.Guardar(bancoApi))
            {
                Debug.LogWarning(
                    "No se pudo guardar el banco de preguntas actualizado. " +
                    "Se usará el banco local."
                );
                return;
            }

            try
            {
                presentador.EstablecerBanco(cargador.Cargar());
            }
            catch (Exception excepcion)
            {
                Debug.LogError(
                    "No se pudo recargar el banco de preguntas actualizado: " +
                    excepcion.Message
                );
            }
        }
    }
}

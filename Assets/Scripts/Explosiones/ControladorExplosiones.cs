using System;
using System.Collections.Generic;
using UnityEngine;

using IncrementalExplosions.Economia;
using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Explosiones
{
    public class ControladorExplosiones
    {
        private readonly Grilla grilla;
        private readonly Func<Posicion> obtenerPosicionJugador;
        private readonly MejorasPartida mejoras;
        private readonly ConfiguracionExplosiones configuracion;
        private readonly List<Posicion> posicionesBoss = new List<Posicion>();
        private float tiempoTranscurrido;

        public ControladorExplosiones(Grilla grilla,
                                      Func<Posicion> obtenerPosicionJugador,
                                      MejorasPartida mejoras,
                                      ConfiguracionExplosiones configuracion)
        {
            this.grilla = grilla;
            this.obtenerPosicionJugador = obtenerPosicionJugador;
            this.mejoras = mejoras;
            this.configuracion = configuracion;
        }

        public void Reiniciar()
        {
            tiempoTranscurrido = 0f;
            posicionesBoss.Clear();
        }

        public void ReiniciarTemporizador()
        {
            tiempoTranscurrido = 0f;
        }

        public void Actualizar(float deltaTiempo)
        {
            ActualizarExplosiones(deltaTiempo);
            ProcesarExplosionesBoss();
        }

        public void EncolarExplosionBoss(Posicion posicion)
        {
            posicionesBoss.Add(posicion);
        }

        private void ActualizarExplosiones(float deltaTiempo)
        {
            float intervalo = ObtenerIntervaloExplosion();

            tiempoTranscurrido += deltaTiempo;

            while (tiempoTranscurrido >= intervalo)
            {
                tiempoTranscurrido -= intervalo;
                CrearExplosion();
            }
        }

        private float ObtenerIntervaloExplosion()
        {
            float intervalo = mejoras.Velocidad.ValorActual;

            if (intervalo <= 0f)
            {
                intervalo = configuracion.IntervaloMinimo;
            }

            return intervalo;
        }

        private void CrearExplosion()
        {
            Posicion posicion = obtenerPosicionJugador();
            Celda celda = grilla.ObtenerCelda(posicion.X, posicion.Y);

            Explosion explosion = new Explosion(
                celda,
                mejoras.Radio.ValorActual,
                ObtenerDanioExplosion(),
                FormaExplosion.Cruz
            );

            GameObject objetoExplosion = new GameObject("Explosion");
            VistaExplosion vistaExplosion = new VistaExplosion(
                objetoExplosion.transform,
                configuracion.Duracion,
                configuracion.PrefabBloque,
                FormaExplosion.Cruz
            );
            PresentadorExplosion presentadorExplosion = new PresentadorExplosion(explosion, vistaExplosion, grilla);

            presentadorExplosion.Explotar();
        }

        private int ObtenerDanioExplosion()
        {
            int danio = mejoras.Danio.ValorActual;

            if (UnityEngine.Random.value < mejoras.Suerte.ValorActual)
            {
                danio *= 2;
            }

            return danio;
        }

        private void ProcesarExplosionesBoss()
        {
            while (posicionesBoss.Count > 0)
            {
                Posicion posicion = posicionesBoss[0];
                posicionesBoss.RemoveAt(0);
                CrearExplosionBoss(posicion);
            }
        }

        private void CrearExplosionBoss(Posicion posicion)
        {
            Celda celda = grilla.ObtenerCelda(posicion.X, posicion.Y);

            if (celda == null)
            {
                return;
            }

            Explosion explosion = new Explosion(
                celda,
                configuracion.RadioBoss,
                configuracion.DanioBoss,
                FormaExplosion.Cuadrada
            );

            GameObject objetoExplosion = new GameObject("ExplosionBoss");
            VistaExplosion vistaExplosion = new VistaExplosion(
                objetoExplosion.transform,
                configuracion.Duracion,
                configuracion.PrefabBoss,
                FormaExplosion.Cuadrada
            );
            PresentadorExplosion presentadorExplosion = new PresentadorExplosion(
                explosion,
                vistaExplosion,
                grilla
            );

            presentadorExplosion.Explotar();
        }
    }
}

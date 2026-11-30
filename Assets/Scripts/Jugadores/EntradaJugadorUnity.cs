using System;
using UnityEngine;

namespace IncrementalExplosions.Jugadores
{
    public class EntradaJugadorUnity
    {
        private readonly Func<VistaJugador> obtenerVista;
        private readonly Action alternarPausa;

        public EntradaJugadorUnity(Func<VistaJugador> obtenerVista, Action alternarPausa)
        {
            this.obtenerVista = obtenerVista;
            this.alternarPausa = alternarPausa;
        }

        public void Procesar()
        {
            VistaJugador vista = obtenerVista();

            if (vista == null)
            {
                return;
            }

            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            {
                vista.MoverArriba();
            }
            else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
            {
                vista.MoverAbajo();
            }
            else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
            {
                vista.MoverIzquierda();
            }
            else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
            {
                vista.MoverDerecha();
            }
            else if (Input.GetKeyDown(KeyCode.Escape))
            {
                alternarPausa?.Invoke();
            }
        }
    }
}

using System;
using System.Collections.Generic;

using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Enemigos
{
    public class ControladorEnemigos
    {
        private readonly List<Enemigo> enemigos = new List<Enemigo>();

        public int CantidadEnemigos
        {
            get { return enemigos.Count; }
        }

        public bool EstaVacia
        {
            get { return enemigos.Count == 0; }
        }

        public void AgregarEnemigo(Enemigo enemigo)
        {
            enemigos.Add(enemigo);
        }

        public void RemoverEnemigo(Enemigo enemigo)
        {
            enemigos.Remove(enemigo);
        }

        public void Actualizar(float deltaTiempo)
        {
            foreach (Enemigo enemigo in enemigos)
            {
                enemigo.ActualizarPosicion(deltaTiempo);
            }
        }

        public List<Enemigo> ObtenerEnemigosAlrededor(Posicion posicion, int radio)
        {
            List<Enemigo> resultado = new List<Enemigo>();

            foreach (Enemigo enemigo in enemigos)
            {
                if (enemigo.EstaMuerto)
                {
                    continue;
                }

                int distanciaX = Math.Abs(enemigo.celda.posicion.X - posicion.X);
                int distanciaY = Math.Abs(enemigo.celda.posicion.Y - posicion.Y);

                if (distanciaX == 0 && distanciaY == 0)
                {
                    continue;
                }

                if (distanciaX <= radio && distanciaY <= radio)
                {
                    resultado.Add(enemigo);
                }
            }

            return resultado;
        }

        public void Limpiar()
        {
            foreach (Enemigo enemigo in new List<Enemigo>(enemigos))
            {
                enemigo.Descartar();
            }

            enemigos.Clear();
        }
    }
}

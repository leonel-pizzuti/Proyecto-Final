using IncrementalExplosions.Nucleo;

namespace IncrementalExplosions.Explosiones
{
    public class PresentadorExplosion : PresentadorEntidad
    {
        private readonly Explosion explosion;
        private readonly VistaExplosion vistaExplosion;
        private readonly Grilla grilla;

        public PresentadorExplosion(Explosion explosion, VistaExplosion vistaExplosion, Grilla grilla)
        {
            this.explosion = explosion;
            this.vistaExplosion = vistaExplosion;
            this.grilla = grilla;
        }

        public void Explotar()
        {
            vistaExplosion.Mostrar(explosion.celda.posicion, explosion.Radio);

            foreach (Posicion posicion in explosion.ObtenerPosicionesAfectadas())
            {
                Celda celda = grilla.ObtenerCelda(posicion.X, posicion.Y);

                if (celda != null)
                {
                    foreach (Entidad entidad in celda.ObtenerEntidades())
                    {
                        explosion.Colisionar(entidad);
                    }
                }
            }
        }
    }
}

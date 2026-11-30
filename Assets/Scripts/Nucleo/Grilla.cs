namespace IncrementalExplosions.Nucleo
{
    public class Grilla
    {
        private const int TAMANO = 20;
        private Celda[,] celdas;

        public int Tamano
        {
            get { return TAMANO; }
        }

        public Grilla()
        {
            celdas = new Celda[TAMANO, TAMANO];
            InicializarCeldas();
        }

        public Celda ObtenerCelda(int x, int y)
        {
            if (x < 0 || x >= TAMANO || y < 0 || y >= TAMANO)
            {
                return null;
            }

            return celdas[x, y];
        }

        private void InicializarCeldas()
        {
            for(int i = 0; i < TAMANO; i++)
            {
                for(int j = 0; j < TAMANO; j++)
                {
                    celdas[i, j] = new Celda(i, j);
                }
            }
        }

        public bool IntentarMover(Entidad entidad, Direccion direccion)
        {
            Posicion posicionEntidad = entidad.celda.posicion;
            Posicion destino = new Posicion(posicionEntidad.X + direccion.dx, posicionEntidad.Y + direccion.dy);
            Celda celdaDestino = ObtenerCelda(destino.X, destino.Y);

            if (celdaDestino == null)
            {
                return false;
            }

            if (!entidad.PuedeMoverseA(celdaDestino))
            {
                return false;
            }

            entidad.celda.RemoverEntidad(entidad);
            celdaDestino.AgregarEntidad(entidad);
            entidad.celda = celdaDestino;
            NotificarColisiones(entidad, celdaDestino);
            return true;
        }

        private void NotificarColisiones(Entidad entidad, Celda celda)
        {
            foreach (Entidad otra in celda.ObtenerEntidades())
            {
                if(otra != entidad){
                    entidad.Colisionar(otra);
                    otra.Colisionar(entidad);
                }
            }
        }
    }
}

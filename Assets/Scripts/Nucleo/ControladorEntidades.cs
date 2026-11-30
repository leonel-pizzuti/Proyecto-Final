namespace IncrementalExplosions.Nucleo
{
    public class ControladorEntidades
    {
        private Grilla grilla;

        public ControladorEntidades(Grilla grilla)
        {
            this.grilla = grilla;
        }

        public bool MoverEntidad(Entidad entidad, Direccion direccion)
        {
            return grilla.IntentarMover(entidad, direccion);
        }

        public bool PuedeMoverEntidad(Entidad entidad, Direccion direccion)
        {
            Posicion posicion = entidad.celda.posicion;
            Celda destino = grilla.ObtenerCelda(posicion.X + direccion.dx, posicion.Y + direccion.dy);
            return destino != null && entidad.PuedeMoverseA(destino);
        }
    }
}

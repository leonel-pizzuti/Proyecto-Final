namespace IncrementalExplosions.Nucleo
{
    public class Direccion
    {
        public static readonly Direccion Nula = new Direccion(0, 0);
        public static readonly Direccion Arriba = new Direccion(0, 1);
        public static readonly Direccion Abajo = new Direccion(0, -1);
        public static readonly Direccion Izquierda = new Direccion(-1, 0);
        public static readonly Direccion Derecha = new Direccion(1, 0);
        public int dx { get; }
        public int dy { get; }

        private Direccion(int deltaX, int deltaY)
        {
            dx = deltaX;
            dy = deltaY;
        }

    }
}

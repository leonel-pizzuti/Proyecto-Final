namespace IncrementalExplosions.Economia
{
    public class MejoraVista
    {
        public string Nombre { get; }
        public string ValorActual { get; }
        public int Nivel { get; }
        public int Precio { get; }
        public bool PuedeComprar { get; }
        public bool EstaAlMaximo { get; }

        public MejoraVista(string nombre,
                           string valorActual,
                           int nivel,
                           int precio,
                           bool puedeComprar,
                           bool estaAlMaximo)
        {
            Nombre = nombre;
            ValorActual = valorActual;
            Nivel = nivel;
            Precio = precio;
            PuedeComprar = puedeComprar;
            EstaAlMaximo = estaAlMaximo;
        }
    }
}

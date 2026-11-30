namespace IncrementalExplosions.Economia
{
    public class MejorasPartida
    {
        public MejoraRadio Radio { get; }
        public MejoraTiempo Tiempo { get; }
        public MejoraVelocidad Velocidad { get; }
        public MejoraDanio Danio { get; }
        public MejoraSuerte Suerte { get; }

        public MejorasPartida(MejoraRadio radio,
                              MejoraTiempo tiempo,
                              MejoraVelocidad velocidad,
                              MejoraDanio danio,
                              MejoraSuerte suerte)
        {
            Radio = radio;
            Tiempo = tiempo;
            Velocidad = velocidad;
            Danio = danio;
            Suerte = suerte;
        }
    }
}

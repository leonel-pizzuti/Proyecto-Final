namespace IncrementalExplosions.Enemigos
{
    public class ResultadoCreacionEnemigo
    {
        public Enemigo Enemigo { get; }
        public PresentadorEnemigo Presentador { get; }

        public ResultadoCreacionEnemigo(Enemigo enemigo, PresentadorEnemigo presentador)
        {
            Enemigo = enemigo;
            Presentador = presentador;
        }
    }
}

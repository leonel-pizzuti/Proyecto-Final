namespace IncrementalExplosions.Persistencia
{
    public interface IRepositorioPartida
    {
        bool Existe { get; }
        bool IntentarCargar(out PartidaGuardada partida);
        void Guardar(PartidaGuardada partida);
        void Eliminar();
    }
}

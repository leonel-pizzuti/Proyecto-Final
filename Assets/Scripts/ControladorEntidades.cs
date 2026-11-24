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
}
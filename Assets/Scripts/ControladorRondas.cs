using System;

public class ControladorRondas
{
    private readonly ProgresionRondas progresion;
    private readonly ManejadorPartida manejadorPartida;
    private Ronda rondaActual;

    public event Action<int> AlIniciarRonda;
    public event Action<int> AlIniciarHorda;
    public event Action AlFinalizarRonda;

    public int NumeroRonda
    {
        get { return rondaActual.Numero; }
    }

    public float TiempoRestante
    {
        get { return rondaActual.TiempoRestante; }
    }

    public int CantidadEnemigosHorda { get; private set; }

    public ControladorRondas(ProgresionRondas progresion, ManejadorPartida manejadorPartida)
    {
        this.progresion = progresion;
        this.manejadorPartida = manejadorPartida;
    }

    public void Iniciar()
    {
        progresion.Reiniciar();
        IniciarSiguienteRonda();
    }

    public void Actualizar(float deltaTiempo)
    {
        rondaActual.Actualizar(deltaTiempo);

        if (rondaActual.EstaFinalizada)
        {
            AlFinalizarRonda?.Invoke();
            IniciarSiguienteRonda();
            return;
        }

        if (manejadorPartida.EstaVacia)
        {
            IniciarHorda();
        }
    }

    private void IniciarSiguienteRonda()
    {
        progresion.Avanzar();
        rondaActual = new Ronda(progresion.NumeroRonda, progresion.ObtenerDuracion());
        CantidadEnemigosHorda = progresion.ObtenerCantidadEnemigos();

        AlIniciarRonda?.Invoke(rondaActual.Numero);
        IniciarHorda();
    }

    private void IniciarHorda()
    {
        AlIniciarHorda?.Invoke(CantidadEnemigosHorda);
    }
}

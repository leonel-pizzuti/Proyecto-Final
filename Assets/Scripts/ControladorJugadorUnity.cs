using UnityEngine;

public class ControladorJugadorUnity : MonoBehaviour
{
    private PresentadorJugador presentadorJugador;
    private VistaJugador vistaJugador;
    private Grilla grilla;
    private ControladorEntidades controladorEntidades;

    private void Start()
    {
        grilla = new Grilla();
        controladorEntidades = new ControladorEntidades(grilla);

        Celda celdaInicial = grilla.ObtenerCelda(0, 0);
        Jugador jugador = new Jugador(celdaInicial);
        presentadorJugador = new PresentadorJugador(jugador, controladorEntidades);
        vistaJugador = new VistaJugador(presentadorJugador);
        celdaInicial.AgregarEntidad(jugador);

        ActualizarVista();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            vistaJugador.MoverArriba();
            ActualizarVista();
        }
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            vistaJugador.MoverAbajo();
            ActualizarVista();
        }
        else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            vistaJugador.MoverIzquierda();
            ActualizarVista();
        }
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            vistaJugador.MoverDerecha();
            ActualizarVista();
        }
    }

    private void ActualizarVista()
    {
        Posicion posicion = presentadorJugador.ObtenerPosicion();
        transform.position = new Vector3(posicion.X, 0.5f, posicion.Y);
    }
}

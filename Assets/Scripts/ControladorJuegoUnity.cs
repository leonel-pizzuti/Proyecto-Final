using UnityEngine;

public class ControladorJuegoUnity : MonoBehaviour
{
    [SerializeField] private float velocidadEnemigoBasico = 1f;

    private ManejadorPartida manejadorPartida;
    private VistaJugador vistaJugador;

    private void Start()
    {
        Grilla grilla = new Grilla();
        ControladorEntidades controladorEntidades = new ControladorEntidades(grilla);
        manejadorPartida = new ManejadorPartida();

        CrearJugador(grilla, controladorEntidades);
        CrearEnemigoBasico(grilla, controladorEntidades);
    }

    private void Update()
    {
        ProcesarEntradaJugador();
        manejadorPartida.Actualizar(Time.deltaTime);
    }

    private void CrearJugador(Grilla grilla, ControladorEntidades controladorEntidades)
    {
        Celda celdaInicial = grilla.ObtenerCelda(0, 0);
        Jugador jugador = new Jugador(celdaInicial);
        PresentadorJugador presentadorJugador = new PresentadorJugador(jugador, controladorEntidades);

        vistaJugador = new VistaJugador(presentadorJugador, transform);
        celdaInicial.AgregarEntidad(jugador);
        vistaJugador.ActualizarVista();
    }

    private void CrearEnemigoBasico(Grilla grilla, ControladorEntidades controladorEntidades)
    {
        Celda celdaEnemigo = grilla.ObtenerCelda(5, 5);
        EnemigoBasico enemigo = new EnemigoBasico(
            celdaEnemigo,
            velocidadEnemigoBasico,
            new MovimientoAleatorio()
        );

        GameObject objetoEnemigo = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        objetoEnemigo.name = "EnemigoBasico";
        objetoEnemigo.transform.localScale = Vector3.one * 0.8f;

        VistaEnemigoBasico vistaEnemigo = new VistaEnemigoBasico(objetoEnemigo.transform);
        PresentadorEnemigoBasico presentadorEnemigo = new PresentadorEnemigoBasico(
            vistaEnemigo,
            controladorEntidades,
            enemigo
        );

        enemigo.AsignarPresentador(presentadorEnemigo);
        celdaEnemigo.AgregarEntidad(enemigo);
        manejadorPartida.AgregarEnemigo(enemigo);
        presentadorEnemigo.ActualizarVista();
    }

    private void ProcesarEntradaJugador()
    {
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            vistaJugador.MoverArriba();
        }
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            vistaJugador.MoverAbajo();
        }
        else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            vistaJugador.MoverIzquierda();
        }
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            vistaJugador.MoverDerecha();
        }
    }
}

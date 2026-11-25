using UnityEngine;

public class ControladorJuegoUnity : MonoBehaviour
{
    [SerializeField] private float intervaloExplosion = 1f;
    [SerializeField] private float duracionExplosion = 0.2f;
    [SerializeField] private int radioExplosion = 2;
    [SerializeField] private int danioExplosion = 1;
    [SerializeField] private int vidaEnemigoBasico = 3;
    [SerializeField] private float velocidadEnemigoBasico = 1f;

    private Grilla grilla;
    private ControladorMonedas controladorMonedas;
    private ControladorBotin controladorBotin;
    private ManejadorPartida manejadorPartida;
    private PresentadorJugador presentadorJugador;
    private VistaJugador vistaJugador;
    private float tiempoExplosion;

    private void Start()
    {
        grilla = new Grilla();
        ControladorEntidades controladorEntidades = new ControladorEntidades(grilla);
        controladorMonedas = new ControladorMonedas();
        controladorBotin = new ControladorBotin(grilla);
        manejadorPartida = new ManejadorPartida();

        CrearJugador(grilla, controladorEntidades);
        CrearEnemigoBasico(grilla, controladorEntidades);
    }

    private void Update()
    {
        ProcesarEntradaJugador();
        manejadorPartida.Actualizar(Time.deltaTime);
        ActualizarExplosiones(Time.deltaTime);
    }

    private void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 200, 20), $"Dinero: {presentadorJugador.ObtenerDinero()}");
    }

    private void CrearJugador(Grilla grilla, ControladorEntidades controladorEntidades)
    {
        Celda celdaInicial = grilla.ObtenerCelda(0, 0);
        Jugador jugador = new Jugador(celdaInicial);
        presentadorJugador = new PresentadorJugador(jugador, controladorEntidades);

        vistaJugador = new VistaJugador(presentadorJugador, transform);
        celdaInicial.AgregarEntidad(jugador);
        vistaJugador.ActualizarVista();
    }

    private void CrearEnemigoBasico(Grilla grilla, ControladorEntidades controladorEntidades)
    {
        Celda celdaEnemigo = grilla.ObtenerCelda(0, 3);
        EnemigoBasico enemigo = new EnemigoBasico(
            celdaEnemigo,
            vidaEnemigoBasico,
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
            enemigo,
            manejadorPartida,
            GenerarMonedasAlrededor
        );

        enemigo.AsignarPresentador(presentadorEnemigo);
        celdaEnemigo.AgregarEntidad(enemigo);
        manejadorPartida.AgregarEnemigo(enemigo);
        presentadorEnemigo.ActualizarVista();
    }

    private void ActualizarExplosiones(float deltaTiempo)
    {
        tiempoExplosion += deltaTiempo;

        if (tiempoExplosion >= intervaloExplosion)
        {
            tiempoExplosion -= intervaloExplosion;
            CrearExplosion();
        }

    }

    private void CrearExplosion()
    {
        Posicion posicion = presentadorJugador.ObtenerPosicion();
        Celda celda = grilla.ObtenerCelda(posicion.X, posicion.Y);

        Explosion explosion = new Explosion(celda, radioExplosion, danioExplosion);

        GameObject objetoExplosion = new GameObject("Explosion");
        VistaExplosion vistaExplosion = new VistaExplosion(objetoExplosion.transform, duracionExplosion);
        PresentadorExplosion presentadorExplosion = new PresentadorExplosion(explosion, vistaExplosion, grilla);

        presentadorExplosion.Explotar();
    }

    private void GenerarMonedasAlrededor(Posicion posicion)
    {
        foreach (Celda celda in controladorBotin.ObtenerCeldasAdyacentesVacias(posicion))
        {
            CrearMonedaBronceEn(celda);
        }
    }

    private void CrearMonedaBronceEn(Celda celdaMoneda)
    {
        MonedaBronce moneda = new MonedaBronce(celdaMoneda);

        GameObject objetoMoneda = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        objetoMoneda.name = "MonedaBronce";

        VistaMonedaBronce vistaMoneda = new VistaMonedaBronce(objetoMoneda.transform);
        PresentadorMonedaBronce presentadorMoneda = new PresentadorMonedaBronce(
            moneda,
            vistaMoneda,
            controladorMonedas
        );

        moneda.AsignarPresentador(presentadorMoneda);
        celdaMoneda.AgregarEntidad(moneda);
        presentadorMoneda.ActualizarVista();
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

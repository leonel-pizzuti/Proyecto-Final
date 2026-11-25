using System.Collections.Generic;
using UnityEngine;

public class ControladorJuegoUnity : MonoBehaviour
{
    [SerializeField] private float intervaloExplosion = 1f;
    [SerializeField] private float duracionExplosion = 0.2f;
    [SerializeField] private int radioExplosion = 2;
    [SerializeField] private int danioExplosion = 1;
    [SerializeField] private int vidaEnemigoBasico = 3;
    [SerializeField] private float velocidadEnemigoBasico = 1f;
    [SerializeField] private float duracionRonda = 20f;
    [SerializeField] private int enemigosBasePorHorda = 3;
    [SerializeField] private int incrementoEnemigosPorRonda = 1;
    [SerializeField] private int maximoEnemigosPorHorda = 10;

    private Grilla grilla;
    private ControladorEntidades controladorEntidades;
    private ControladorMonedas controladorMonedas;
    private ControladorBotin controladorBotin;
    private ControladorAparicion controladorAparicion;
    private ControladorRondas controladorRondas;
    private CatalogoEnemigos catalogoEnemigos;
    private IFabricaMonedaUnity fabricaMoneda;
    private ManejadorPartida manejadorPartida;
    private PresentadorJugador presentadorJugador;
    private VistaJugador vistaJugador;
    private PresentadorRonda presentadorRonda;
    private float tiempoExplosion;

    private void Start()
    {
        grilla = new Grilla();
        controladorEntidades = new ControladorEntidades(grilla);
        controladorMonedas = new ControladorMonedas();
        controladorBotin = new ControladorBotin(grilla);
        controladorAparicion = new ControladorAparicion(grilla);
        manejadorPartida = new ManejadorPartida();
        fabricaMoneda = new FabricaMonedaBronceUnity();
        catalogoEnemigos = new CatalogoEnemigos(new List<IFabricaEnemigoUnity>
        {
            new FabricaEnemigoBasicoUnity(vidaEnemigoBasico, velocidadEnemigoBasico)
        });

        CrearJugador();

        ProgresionRondas progresion = new ProgresionRondas(
            duracionRonda,
            enemigosBasePorHorda,
            incrementoEnemigosPorRonda,
            maximoEnemigosPorHorda
        );

        controladorRondas = new ControladorRondas(progresion, manejadorPartida);
        presentadorRonda = new PresentadorRonda(controladorRondas, manejadorPartida, new VistaRonda());

        controladorRondas.AlIniciarHorda += IniciarHorda;
        controladorRondas.AlFinalizarRonda += FinalizarRonda;
        controladorRondas.Iniciar();
    }

    private void OnDestroy()
    {
        controladorRondas.AlIniciarHorda -= IniciarHorda;
        controladorRondas.AlFinalizarRonda -= FinalizarRonda;
    }

    private void Update()
    {
        ProcesarEntradaJugador();
        controladorRondas.Actualizar(Time.deltaTime);
        manejadorPartida.Actualizar(Time.deltaTime);
        ActualizarExplosiones(Time.deltaTime);
    }

    private void OnGUI()
    {
        presentadorRonda.ActualizarVista();
        GUI.Label(new Rect(10, 30, 200, 20), $"Dinero: {presentadorJugador.ObtenerDinero()}");
    }

    private void CrearJugador()
    {
        Celda celdaInicial = grilla.ObtenerCelda(0, 0);
        Jugador jugador = new Jugador(celdaInicial);
        presentadorJugador = new PresentadorJugador(jugador, controladorEntidades);

        vistaJugador = new VistaJugador(presentadorJugador, transform);
        celdaInicial.AgregarEntidad(jugador);
        vistaJugador.ActualizarVista();
    }

    private void IniciarHorda(int cantidadEnemigos)
    {
        for (int i = 0; i < cantidadEnemigos; i++)
        {
            CrearEnemigoAleatorio();
        }
    }

    private void CrearEnemigoAleatorio()
    {
        IFabricaEnemigoUnity fabrica = catalogoEnemigos.ObtenerAleatoriaDisponible(controladorRondas.NumeroRonda);

        Celda celda = controladorAparicion.ObtenerCeldaLibre();

        if (celda == null)
        {
            return;
        }

        ResultadoCreacionEnemigo resultado = fabrica.Crear(
            celda,
            controladorEntidades,
            manejadorPartida,
            GenerarMonedasAlrededor
        );

        celda.AgregarEntidad(resultado.Enemigo);
        manejadorPartida.AgregarEnemigo(resultado.Enemigo);
        resultado.Presentador.ActualizarVista();
    }

    private void FinalizarRonda()
    {
        manejadorPartida.Limpiar();
        controladorMonedas.Limpiar();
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
            ResultadoCreacionMoneda resultado = fabricaMoneda.Crear(celda, controladorMonedas);

            celda.AgregarEntidad(resultado.Moneda);
            controladorMonedas.Registrar(resultado.Moneda);
            resultado.Presentador.ActualizarVista();
        }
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

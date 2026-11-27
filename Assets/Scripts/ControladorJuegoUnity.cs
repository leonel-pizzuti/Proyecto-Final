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
    [SerializeField] private float incrementoTiempoRonda = 5f;
    [SerializeField] private float reduccionIntervaloExplosion = 0.1f;
    [SerializeField] private float intervaloMinimoExplosion = 0.2f;
    [SerializeField] private int incrementoRadioExplosion = 1;
    [SerializeField] private int incrementoDanioExplosion = 1;
    [SerializeField] private float suerteBase = 0f;
    [SerializeField] private float incrementoSuerte = 0.05f;
    [SerializeField] private float suerteMaxima = 0.5f;

    private Grilla grilla;
    private ControladorEntidades controladorEntidades;
    private ControladorMonedas controladorMonedas;
    private ControladorBotin controladorBotin;
    private ControladorAparicion controladorAparicion;
    private ControladorRondas controladorRondas;
    private CatalogoEnemigos catalogoEnemigos;
    private IFabricaMonedaUnity fabricaMoneda;
    private ControladorEnemigos controladorEnemigos;
    private Jugador jugador;
    private PresentadorJugador presentadorJugador;
    private VistaJugador vistaJugador;
    private PresentadorRonda presentadorRonda;
    private MejoraRadio mejoraRadio;
    private MejoraTiempo mejoraTiempo;
    private MejoraVelocidad mejoraVelocidad;
    private MejoraDanio mejoraDanio;
    private MejoraSuerte mejoraSuerte;
    private Tienda tienda;
    private PresentadorTienda presentadorTienda;
    private VistaTienda vistaTienda;
    private ControladorPartida controladorPartida;
    private float tiempoExplosion;

    private void Start()
    {
        grilla = new Grilla();
        controladorEntidades = new ControladorEntidades(grilla);
        controladorMonedas = new ControladorMonedas();
        controladorBotin = new ControladorBotin(grilla);
        controladorAparicion = new ControladorAparicion(grilla);
        controladorEnemigos = new ControladorEnemigos();
        fabricaMoneda = new FabricaMonedaBronceUnity();
        catalogoEnemigos = new CatalogoEnemigos(new List<IFabricaEnemigoUnity>
        {
            new FabricaEnemigoBasicoUnity(vidaEnemigoBasico, velocidadEnemigoBasico)
        });

        CrearJugador();
        CrearTienda();

        ProgresionRondas progresion = new ProgresionRondas(
            () => mejoraTiempo.ValorActual,
            enemigosBasePorHorda,
            incrementoEnemigosPorRonda,
            maximoEnemigosPorHorda
        );

        controladorRondas = new ControladorRondas(progresion, controladorEnemigos);
        presentadorRonda = new PresentadorRonda(controladorRondas, controladorEnemigos, new VistaRonda());

        FaseCombate faseCombate = new FaseCombate(
            controladorRondas,
            controladorEnemigos,
            controladorMonedas,
            ActualizarExplosiones
        );

        controladorPartida = new ControladorPartida(controladorRondas, faseCombate, new FaseTienda());

        controladorRondas.AlIniciarHorda += IniciarHorda;
        controladorRondas.AlIniciarRonda += ReiniciarTiempoExplosion;

        controladorPartida.Iniciar();
    }

    private void OnDestroy()
    {
        if (controladorRondas != null)
        {
            controladorRondas.AlIniciarHorda -= IniciarHorda;
            controladorRondas.AlIniciarRonda -= ReiniciarTiempoExplosion;
        }

        if (vistaTienda != null && presentadorTienda != null)
        {
            vistaTienda.AlComprar -= presentadorTienda.Comprar;
            vistaTienda.AlIniciarSiguienteRonda -= presentadorTienda.IniciarSiguienteRonda;
        }
    }

    private void Update()
    {
        if (controladorPartida.PermiteEntradaJugador)
        {
            ProcesarEntradaJugador();
        }

        controladorPartida.Actualizar(Time.deltaTime);
    }

    private void OnGUI()
    {
        presentadorRonda.ActualizarVista();
        GUI.Label(new Rect(10, 30, 200, 20), $"Dinero: {presentadorJugador.ObtenerDinero()}");

        if (controladorPartida.EstaEnTienda)
        {
            presentadorTienda.ActualizarVista();
        }
    }

    private void CrearJugador()
    {
        Celda celdaInicial = grilla.ObtenerCelda(0, 0);
        jugador = new Jugador(celdaInicial);
        presentadorJugador = new PresentadorJugador(jugador, controladorEntidades);

        vistaJugador = new VistaJugador(presentadorJugador, transform);
        celdaInicial.AgregarEntidad(jugador);
        vistaJugador.ActualizarVista();
    }

    private void CrearTienda()
    {
        mejoraRadio = new MejoraRadio(radioExplosion, incrementoRadioExplosion, 20, 1.6);
        mejoraTiempo = new MejoraTiempo(duracionRonda, incrementoTiempoRonda, 25, 1.7);
        mejoraVelocidad = new MejoraVelocidad(
            intervaloExplosion,
            reduccionIntervaloExplosion,
            intervaloMinimoExplosion,
            30,
            1.8
        );
        mejoraDanio = new MejoraDanio(danioExplosion, incrementoDanioExplosion, 35, 1.9);
        mejoraSuerte = new MejoraSuerte(suerteBase, incrementoSuerte, suerteMaxima, 40, 2.0);

        tienda = new Tienda(new List<Mejora>
        {
            mejoraRadio,
            mejoraTiempo,
            mejoraVelocidad,
            mejoraDanio,
            mejoraSuerte
        });

        vistaTienda = new VistaTienda();
        presentadorTienda = new PresentadorTienda(
            tienda,
            jugador,
            vistaTienda,
            () => controladorPartida.IniciarSiguienteRonda()
        );

        vistaTienda.AlComprar += presentadorTienda.Comprar;
        vistaTienda.AlIniciarSiguienteRonda += presentadorTienda.IniciarSiguienteRonda;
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
            controladorEnemigos,
            GenerarMonedasAlrededor
        );

        celda.AgregarEntidad(resultado.Enemigo);
        controladorEnemigos.AgregarEnemigo(resultado.Enemigo);
        resultado.Presentador.ActualizarVista();
    }

    private void ReiniciarTiempoExplosion(int numeroRonda)
    {
        tiempoExplosion = 0f;
    }

    private void ActualizarExplosiones(float deltaTiempo)
    {
        float intervalo = mejoraVelocidad.ValorActual;

        if (intervalo <= 0f)
        {
            intervalo = intervaloMinimoExplosion;
        }

        tiempoExplosion += deltaTiempo;

        while (tiempoExplosion >= intervalo)
        {
            tiempoExplosion -= intervalo;
            CrearExplosion();
        }
    }

    private void CrearExplosion()
    {
        Posicion posicion = presentadorJugador.ObtenerPosicion();
        Celda celda = grilla.ObtenerCelda(posicion.X, posicion.Y);

        int danio = mejoraDanio.ValorActual;

        if (UnityEngine.Random.value < mejoraSuerte.ValorActual)
        {
            danio *= 2;
        }

        Explosion explosion = new Explosion(celda, mejoraRadio.ValorActual, danio);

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

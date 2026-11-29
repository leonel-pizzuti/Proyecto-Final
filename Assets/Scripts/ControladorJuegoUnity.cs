using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ControladorJuegoUnity : MonoBehaviour
{
    [SerializeField] private float intervaloExplosion = 1f;
    [SerializeField] private float duracionExplosion = 0.35f;
    [SerializeField] private int radioExplosion = 1;
    [SerializeField] private int danioExplosion = 1;
    [SerializeField] private GameObject prefabBloqueExplosion = null;
    [SerializeField] private GameObject prefabJugador = null;
    [SerializeField] private int vidaEnemigoBasico = 4;
    [SerializeField] private float velocidadEnemigoBasico = 1f;
    [SerializeField] private GameObject prefabEnemigoBasico = null;
    [SerializeField] private int vidaEnemigoEvasivo = 6;
    [SerializeField] private float velocidadEnemigoEvasivo = 1.6f;
    [SerializeField] private GameObject prefabEnemigoEvasivo = null;
    [SerializeField] private int vidaEnemigoAvaro = 9;
    [SerializeField] private float velocidadEnemigoAvaro = 1.6f;
    [SerializeField] private GameObject prefabEnemigoAvaro = null;
    [SerializeField] private int vidaEnemigoTanque = 26;
    [SerializeField] private float velocidadEnemigoTanque = 0.55f;
    [SerializeField] private GameObject prefabEnemigoTanque = null;
    [SerializeField] private int vidaEnemigoFantasma = 14;
    [SerializeField] private float velocidadEnemigoFantasma = 1.4f;
    [SerializeField] private GameObject prefabEnemigoFantasma = null;
    [SerializeField] private float duracionVisibleEnemigoFantasma = 3f;
    [SerializeField] private float duracionInvisibleEnemigoFantasma = 2f;
    [SerializeField] private int vidaEnemigoTeletransportador = 12;
    [SerializeField] private float velocidadEnemigoTeletransportador = 1.1f;
    [SerializeField] private GameObject prefabEnemigoTeletransportador = null;
    [SerializeField] private float intervaloTeletransporteEnemigoTeletransportador = 4f;
    [SerializeField] private int vidaEnemigoCurandero = 14;
    [SerializeField] private float velocidadEnemigoCurandero = 1.2f;
    [SerializeField] private GameObject prefabEnemigoCurandero = null;
    [SerializeField] private float intervaloCuracionCurandero = 3f;
    [SerializeField] private int vidaEnemigoMuerte = 18;
    [SerializeField] private float velocidadEnemigoMuerte = 1.3f;
    [SerializeField] private GameObject prefabEnemigoMuerte = null;
    [SerializeField] private int vidaEnemigoDiablo = 5;
    [SerializeField] private float velocidadEnemigoDiablo = 2.2f;
    [SerializeField] private GameObject prefabEnemigoDiablo = null;
    [SerializeField] private int vidaEnemigoBoss = 40;
    [SerializeField] private float velocidadEnemigoBoss = 0.7f;
    [SerializeField] private GameObject prefabEnemigoBoss = null;
    [SerializeField] private GameObject prefabExplosionBoss = null;
    [SerializeField] private int radioExplosionBoss = 2;
    [SerializeField] private int danioExplosionBoss = 10;
    [SerializeField] private float duracionRonda = 20f;
    [SerializeField] private int enemigosBasePorHorda = 3;
    [SerializeField] private int incrementoEnemigosPorRonda = 1;
    [SerializeField] private int maximoEnemigosPorHorda = 16;
    [SerializeField] private float incrementoTiempoRonda = 3f;
    [SerializeField] private float reduccionIntervaloExplosion = 0.08f;
    [SerializeField] private float intervaloMinimoExplosion = 0.4f;
    [SerializeField] private int incrementoRadioExplosion = 1;
    [SerializeField] private int incrementoDanioExplosion = 1;
    [SerializeField] private float suerteBase = 0f;
    [SerializeField] private float incrementoSuerte = 0.04f;
    [SerializeField] private float suerteMaxima = 0.3f;
    [SerializeField] private int impuestoBase = 150;
    [SerializeField] private float factorAumentoImpuesto = 1.22f;
    [SerializeField] private int rondasEntreImpuestos = 5;
    [SerializeField] private int rondaFinal = 50;

    private Grilla grilla;
    private ControladorEntidades controladorEntidades;
    private ControladorMonedas controladorMonedas;
    private ControladorBotin controladorBotin;
    private ControladorAparicion controladorAparicion;
    private ControladorRondas controladorRondas;
    private CatalogoEnemigos catalogoEnemigos;
    private IFabricaMonedaUnity fabricaMonedaBronce;
    private IFabricaMonedaUnity fabricaMonedaPlata;
    private IFabricaMonedaUnity fabricaMonedaOro;
    private IFabricaEnemigoUnity fabricaDiablo;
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
    private ProgresionImpuestos progresionImpuestos;
    private ControladorPartida controladorPartida;
    private ServicioPartidaGuardada servicioPartidaGuardada;
    private PresentadorMenu presentadorMenu;
    private PresentadorPausa presentadorPausa;
    private CargadorPreguntasTrivia cargadorPreguntasTrivia;
    private IProveedorPreguntasTrivia proveedorPreguntasTrivia;
    private PresentadorTrivia presentadorTrivia;
    private readonly List<Posicion> posicionesGeneracionDiablos = new List<Posicion>();
    private readonly List<Posicion> posicionesExplosionBoss = new List<Posicion>();
    private float tiempoExplosion;
    private bool partidaIniciada;
    private bool partidaFinalizadaGuardada;
    private bool cargandoPreguntas;
    private bool pausado;

    private void Start()
    {
        grilla = new Grilla();
        controladorEntidades = new ControladorEntidades(grilla);
        controladorMonedas = new ControladorMonedas();
        controladorBotin = new ControladorBotin(grilla);
        controladorAparicion = new ControladorAparicion(grilla);
        controladorEnemigos = new ControladorEnemigos();
        fabricaMonedaBronce = new FabricaMonedaBronceUnity();
        fabricaMonedaPlata = new FabricaMonedaPlataUnity();
        fabricaMonedaOro = new FabricaMonedaOroUnity();
        fabricaDiablo = new FabricaEnemigoDiabloUnity(
            vidaEnemigoDiablo,
            velocidadEnemigoDiablo,
            prefabEnemigoDiablo,
            fabricaMonedaPlata
        );
        catalogoEnemigos = new CatalogoEnemigos(new List<IFabricaEnemigoUnity>
        {
            new FabricaEnemigoBasicoUnity(
                vidaEnemigoBasico,
                velocidadEnemigoBasico,
                prefabEnemigoBasico,
                fabricaMonedaBronce
            ),
            new FabricaEnemigoEvasivoUnity(
                vidaEnemigoEvasivo,
                velocidadEnemigoEvasivo,
                prefabEnemigoEvasivo,
                () => presentadorJugador.ObtenerPosicion(),
                fabricaMonedaBronce
            ),
            new FabricaEnemigoAvaroUnity(
                vidaEnemigoAvaro,
                velocidadEnemigoAvaro,
                prefabEnemigoAvaro,
                controladorMonedas,
                fabricaMonedaBronce
            ),
            new FabricaEnemigoTanqueUnity(
                vidaEnemigoTanque,
                velocidadEnemigoTanque,
                prefabEnemigoTanque,
                fabricaMonedaPlata
            ),
            new FabricaEnemigoFantasmaUnity(
                vidaEnemigoFantasma,
                velocidadEnemigoFantasma,
                prefabEnemigoFantasma,
                duracionVisibleEnemigoFantasma,
                duracionInvisibleEnemigoFantasma,
                fabricaMonedaPlata
            ),
            new FabricaEnemigoCuranderoUnity(
                vidaEnemigoCurandero,
                velocidadEnemigoCurandero,
                prefabEnemigoCurandero,
                intervaloCuracionCurandero,
                GenerarBotinCurandero
            ),
            new FabricaEnemigoTeletransportadorUnity(
                vidaEnemigoTeletransportador,
                velocidadEnemigoTeletransportador,
                prefabEnemigoTeletransportador,
                intervaloTeletransporteEnemigoTeletransportador,
                controladorAparicion,
                fabricaMonedaOro
            ),
            new FabricaEnemigoMuerteUnity(
                vidaEnemigoMuerte,
                velocidadEnemigoMuerte,
                prefabEnemigoMuerte,
                EncolarGeneracionDiablos
            ),
            new FabricaEnemigoBossUnity(
                vidaEnemigoBoss,
                velocidadEnemigoBoss,
                prefabEnemigoBoss,
                EncolarExplosionBoss
            )
        });
        progresionImpuestos = new ProgresionImpuestos(
            impuestoBase,
            factorAumentoImpuesto,
            rondasEntreImpuestos
        );

        CrearJugador();
        CrearTienda();

        servicioPartidaGuardada = new ServicioPartidaGuardada(
            new RepositorioPartidaPlayerPrefs(),
            jugador,
            tienda,
            progresionImpuestos,
            rondaFinal
        );

        cargadorPreguntasTrivia = new CargadorPreguntasTrivia();
        BancoPreguntasTrivia bancoPreguntasTrivia = cargadorPreguntasTrivia.Cargar();
        VistaTrivia vistaTrivia = new VistaTrivia();
        presentadorTrivia = new PresentadorTrivia(
            bancoPreguntasTrivia,
            jugador,
            vistaTrivia
        );
        proveedorPreguntasTrivia = ProveedorPreguntasOpenAI.CrearDesdeRecursos();

        ProgresionRondas progresion = new ProgresionRondas(
            () => mejoraTiempo.ValorActual,
            enemigosBasePorHorda,
            incrementoEnemigosPorRonda,
            maximoEnemigosPorHorda
        );

        controladorRondas = new ControladorRondas(progresion, controladorEnemigos);
        presentadorRonda = new PresentadorRonda(controladorRondas, presentadorJugador, new VistaRonda());

        FaseCombate faseCombate = new FaseCombate(
            controladorRondas,
            controladorEnemigos,
            controladorMonedas,
            ActualizarExplosiones
        );
        FaseTienda faseTienda = new FaseTienda(presentadorTienda, GuardarPartidaSiguienteRonda);

        VistaImpuesto vistaImpuesto = new VistaImpuesto();
        PresentadorImpuesto presentadorImpuesto = new PresentadorImpuesto(vistaImpuesto);
        VistaFinPartida vistaFinPartida = new VistaFinPartida();
        PresentadorFinPartida presentadorFinPartida = new PresentadorFinPartida(vistaFinPartida);

        Func<int, FaseTrivia> crearFaseTrivia = numeroRonda => new FaseTrivia(
            numeroRonda,
            jugador.DineroObtenidoEnRonda,
            presentadorTrivia,
            () => controladorPartida.ContinuarDespuesDeTrivia()
        );

        Func<int, FaseImpuesto> crearFaseImpuesto = monto => new FaseImpuesto(
            monto,
            jugador,
            presentadorImpuesto,
            pagado => controladorPartida.ContinuarDespuesDeImpuesto(pagado)
        );

        Func<bool, FaseFinPartida> crearFaseFinPartida = victoria => new FaseFinPartida(
            victoria,
            controladorRondas.NumeroRonda,
            jugador.Dinero,
            presentadorFinPartida,
            ReiniciarPartida
        );

        controladorPartida = new ControladorPartida(
            controladorRondas,
            faseCombate,
            faseTienda,
            progresionImpuestos,
            rondaFinal,
            crearFaseTrivia,
            crearFaseImpuesto,
            crearFaseFinPartida
        );

        controladorRondas.AlIniciarHorda += IniciarHorda;
        controladorRondas.AlIniciarRonda += IniciarRonda;

        presentadorMenu = new PresentadorMenu(
            new VistaMenu(),
            () => servicioPartidaGuardada.HayPartidaGuardada,
            IniciarNuevaPartida,
            ContinuarPartidaGuardada
        );
        presentadorPausa = new PresentadorPausa(
            new VistaPausa(),
            ReanudarPartida,
            VolverAlMenuPrincipal
        );
        presentadorMenu.Mostrar();
    }

    private void OnDestroy()
    {
        GuardarPartidaEnPausa();

        if (controladorRondas != null)
        {
            controladorRondas.AlIniciarHorda -= IniciarHorda;
            controladorRondas.AlIniciarRonda -= IniciarRonda;
        }

        if (vistaTienda != null && presentadorTienda != null)
        {
            vistaTienda.AlComprar -= presentadorTienda.Comprar;
            vistaTienda.AlComprar -= GuardarPartidaDespuesDeCompra;
            vistaTienda.AlContinuar -= presentadorTienda.Continuar;
        }
    }

    private void OnApplicationPause(bool pausa)
    {
        if (pausa)
        {
            GuardarPartidaEnPausa();
        }
    }

    private void OnApplicationFocus(bool tieneFoco)
    {
        if (!tieneFoco)
        {
            GuardarPartidaEnPausa();
        }
    }

    private void Update()
    {
        if (!partidaIniciada)
        {
            return;
        }

        if (pausado)
        {
            return;
        }

        if (controladorPartida.PermiteEntradaJugador)
        {
            ProcesarEntradaJugador();
        }

        controladorPartida.Actualizar(Time.deltaTime);
        controladorMonedas.ActualizarAnimaciones(Time.deltaTime);
        presentadorRonda.ActualizarVista();
        controladorPartida.ActualizarVista();

        if (controladorPartida.EstaFinalizada && !partidaFinalizadaGuardada)
        {
            servicioPartidaGuardada.Eliminar();
            partidaFinalizadaGuardada = true;
        }
    }

    private void CrearJugador()
    {
        Celda celdaInicial = grilla.ObtenerCelda(0, 0);
        jugador = new Jugador(celdaInicial);
        presentadorJugador = new PresentadorJugador(jugador, controladorEntidades);
    }

    private void PrepararJugador()
    {
        if (!jugador.celda.Contiene(jugador))
        {
            jugador.celda.AgregarEntidad(jugador);
        }

        if (vistaJugador == null)
        {
            if (prefabJugador == null)
            {
                Debug.LogWarning("No se asignó el prefab del jugador.");
                return;
            }

            GameObject instancia = Instantiate(prefabJugador);
            instancia.name = "Jugador";
            vistaJugador = new VistaJugador(presentadorJugador, instancia.transform);
        }

        vistaJugador.ActualizarVista();
    }

    private void CrearTienda()
    {
        mejoraRadio = new MejoraRadio(radioExplosion, incrementoRadioExplosion, 120, 1.6, 4);
        mejoraTiempo = new MejoraTiempo(duracionRonda, incrementoTiempoRonda, 100, 1.35, 10);
        mejoraVelocidad = new MejoraVelocidad(
            intervaloExplosion,
            reduccionIntervaloExplosion,
            intervaloMinimoExplosion,
            110,
            1.4,
            8
        );
        mejoraDanio = new MejoraDanio(danioExplosion, incrementoDanioExplosion, 140, 1.4, 9);
        mejoraSuerte = new MejoraSuerte(suerteBase, incrementoSuerte, suerteMaxima, 120, 1.4, 8);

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
            progresionImpuestos,
            () => controladorRondas.NumeroRonda,
            vistaTienda,
            () => controladorPartida.ContinuarDesdeTienda()
        );

        vistaTienda.AlComprar += presentadorTienda.Comprar;
        vistaTienda.AlComprar += GuardarPartidaDespuesDeCompra;
        vistaTienda.AlContinuar += presentadorTienda.Continuar;
    }

    private void IniciarNuevaPartida()
    {
        if (cargandoPreguntas)
        {
            return;
        }

        if (proveedorPreguntasTrivia == null || !proveedorPreguntasTrivia.EstaConfigurado)
        {
            ComenzarNuevaPartida();
            return;
        }

        StartCoroutine(PrepararNuevaPartida());
    }

    private IEnumerator PrepararNuevaPartida()
    {
        cargandoPreguntas = true;
        presentadorMenu.MostrarCargando("Obteniendo preguntas...");

        BancoPreguntasJson bancoApi = null;
        string errorApi = string.Empty;

        yield return proveedorPreguntasTrivia.Obtener(
            50,
            banco => bancoApi = banco,
            error => errorApi = error
        );

        string errorValidacion = string.Empty;
        bool bancoValido = bancoApi != null &&
            ValidadorPreguntasTrivia.EsValido(bancoApi, 50, out errorValidacion);

        if (bancoValido)
        {
            Array.Sort(bancoApi.preguntas, (a, b) => a.ronda.CompareTo(b.ronda));

            if (cargadorPreguntasTrivia.Guardar(bancoApi))
            {
                try
                {
                    presentadorTrivia.EstablecerBanco(cargadorPreguntasTrivia.Cargar());
                }
                catch (Exception excepcion)
                {
                    Debug.LogError(
                        "No se pudo recargar el banco de preguntas actualizado: " +
                        excepcion.Message
                    );
                }
            }
            else
            {
                Debug.LogWarning(
                    "No se pudo guardar el banco de preguntas actualizado. " +
                    "Se usará el banco local."
                );
            }
        }
        else
        {
            string detalle = !string.IsNullOrWhiteSpace(errorApi)
                ? errorApi
                : errorValidacion;

            Debug.LogWarning(
                "No se pudieron obtener preguntas nuevas de la API. " +
                "Se usará el banco local. " + detalle
            );
        }

        cargandoPreguntas = false;
        ComenzarNuevaPartida();
    }

    private void ComenzarNuevaPartida()
    {
        servicioPartidaGuardada.Eliminar();
        jugador.RestaurarDinero(0);

        foreach (Mejora mejora in tienda.Mejoras)
        {
            mejora.EstablecerNivel(0);
        }

        IniciarPartida(1);
    }

    private void ContinuarPartidaGuardada()
    {
        if (!servicioPartidaGuardada.IntentarRestaurar(out int rondaActual))
        {
            presentadorMenu.MostrarError("No se pudo cargar la partida guardada.");
            return;
        }

        IniciarPartida(rondaActual);
    }

    private void IniciarPartida(int rondaActual)
    {
        pausado = false;
        posicionesGeneracionDiablos.Clear();
        posicionesExplosionBoss.Clear();
        PrepararJugador();
        presentadorMenu.Ocultar();
        partidaIniciada = true;
        partidaFinalizadaGuardada = false;
        controladorPartida.Iniciar(rondaActual);
    }

    private void GuardarPartida()
    {
        if (!partidaIniciada || servicioPartidaGuardada == null || controladorPartida == null)
        {
            return;
        }

        if (controladorPartida.EstaFinalizada)
        {
            return;
        }

        servicioPartidaGuardada.Guardar(controladorRondas.NumeroRonda);
    }

    private void GuardarPartidaSiguienteRonda()
    {
        if (!partidaIniciada || servicioPartidaGuardada == null || controladorPartida == null)
        {
            return;
        }

        int siguienteRonda = controladorRondas.NumeroRonda + 1;

        if (siguienteRonda > rondaFinal)
        {
            return;
        }

        servicioPartidaGuardada.Guardar(siguienteRonda);
    }

    private void GuardarPartidaDespuesDeCompra(int indice)
    {
        GuardarPartidaSiguienteRonda();
    }

    private void GuardarPartidaEnPausa()
    {
        if (!partidaIniciada || controladorPartida == null)
        {
            return;
        }

        if (controladorPartida.EstaEnTienda)
        {
            GuardarPartidaSiguienteRonda();
        }
    }

    private void ReiniciarPartida()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void AlternarPausa()
    {
        if (pausado)
        {
            ReanudarPartida();
            return;
        }

        PausarPartida();
    }

    private void PausarPartida()
    {
        pausado = true;
        presentadorPausa.Mostrar();
    }

    private void ReanudarPartida()
    {
        pausado = false;
        presentadorPausa.Ocultar();
    }

    private void VolverAlMenuPrincipal()
    {
        pausado = false;
        presentadorPausa.Ocultar();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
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

        IFabricaMonedaUnity fabricaMonedaBotin = fabrica.FabricaMonedaBotin;
        Action<Posicion, int> alMorir = (posicion, radioBotin) =>
                GenerarMonedasAlrededor(posicion, radioBotin, fabricaMonedaBotin);

        /*if (fabricaMonedaBotin != null)
        {
            alMorir = (posicion, radioBotin) =>
                GenerarMonedasAlrededor(posicion, radioBotin, fabricaMonedaBotin);
        }*/

        ResultadoCreacionEnemigo resultado = fabrica.Crear(
            celda,
            controladorEntidades,
            controladorEnemigos,
            alMorir
        );

        celda.AgregarEntidad(resultado.Enemigo);
        controladorEnemigos.AgregarEnemigo(resultado.Enemigo);
        resultado.Presentador.ActualizarVista();
    }

    private void IniciarRonda(int numeroRonda)
    {
        tiempoExplosion = 0f;
        jugador.IniciarRonda();
        GuardarPartida();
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

        ProcesarExplosionesBoss();
        ProcesarGeneracionDiablos();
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

        Explosion explosion = new Explosion(
            celda,
            mejoraRadio.ValorActual,
            danio,
            FormaExplosion.Cruz
        );

        GameObject objetoExplosion = new GameObject("Explosion");
        VistaExplosion vistaExplosion = new VistaExplosion(
            objetoExplosion.transform,
            duracionExplosion,
            prefabBloqueExplosion,
            FormaExplosion.Cruz
        );
        PresentadorExplosion presentadorExplosion = new PresentadorExplosion(explosion, vistaExplosion, grilla);

        presentadorExplosion.Explotar();
    }

    private void GenerarMonedasAlrededor(Posicion posicion,
                                         int radioBotin,
                                         IFabricaMonedaUnity fabricaMoneda,
                                         int cantidadMaxima = int.MaxValue)
    {
        List<Celda> celdas = controladorBotin.ObtenerCeldasVaciasEnRadio(posicion, radioBotin);
        int cantidad = Math.Min(cantidadMaxima, celdas.Count);

        for (int i = 0; i < cantidad; i++)
        {
            Celda celda = celdas[i];
            ResultadoCreacionMoneda resultado = fabricaMoneda.Crear(celda, controladorMonedas);

            celda.AgregarEntidad(resultado.Moneda);
            controladorMonedas.Registrar(resultado.Moneda);
            resultado.Presentador.ActualizarVista();
        }
    }

    private void EncolarGeneracionDiablos(Posicion posicion)
    {
        posicionesGeneracionDiablos.Add(posicion);
    }

    private void ProcesarGeneracionDiablos()
    {
        if (posicionesGeneracionDiablos.Count == 0)
        {
            return;
        }

        List<Posicion> pendientes = new List<Posicion>(posicionesGeneracionDiablos);
        posicionesGeneracionDiablos.Clear();

        foreach (Posicion posicion in pendientes)
        {
            GenerarDiablos(posicion);
        }
    }

    private void EncolarExplosionBoss(Posicion posicion)
    {
        posicionesExplosionBoss.Add(posicion);
    }

    private void ProcesarExplosionesBoss()
    {
        while (posicionesExplosionBoss.Count > 0)
        {
            Posicion posicion = posicionesExplosionBoss[0];
            posicionesExplosionBoss.RemoveAt(0);
            CrearExplosionBoss(posicion);
        }
    }

    private void CrearExplosionBoss(Posicion posicion)
    {
        Celda celda = grilla.ObtenerCelda(posicion.X, posicion.Y);

        if (celda == null)
        {
            return;
        }

        Explosion explosion = new Explosion(
            celda,
            radioExplosionBoss,
            danioExplosionBoss,
            FormaExplosion.Cuadrada
        );

        GameObject objetoExplosion = new GameObject("ExplosionBoss");
        VistaExplosion vistaExplosion = new VistaExplosion(
            objetoExplosion.transform,
            duracionExplosion,
            prefabExplosionBoss,
            FormaExplosion.Cuadrada
        );
        PresentadorExplosion presentadorExplosion = new PresentadorExplosion(
            explosion,
            vistaExplosion,
            grilla
        );

        presentadorExplosion.Explotar();
    }

    private void GenerarBotinCurandero(Posicion posicion)
    {
        GenerarMonedasAlrededor(posicion, 2, fabricaMonedaOro, 4);
    }

    private void GenerarDiablos(Posicion posicion)
    {
        List<Celda> celdas = controladorAparicion.ObtenerCeldasLibresCercanas(posicion, 2);

        foreach (Celda celda in celdas)
        {
            Action<Posicion, int> alMorir = (posicionMuerte, _) =>
                GenerarMonedasAlrededor(
                    posicionMuerte,
                    2,
                    fabricaDiablo.FabricaMonedaBotin,
                    2
                );

            ResultadoCreacionEnemigo resultado = fabricaDiablo.Crear(
                celda,
                controladorEntidades,
                controladorEnemigos,
                alMorir
            );

            celda.AgregarEntidad(resultado.Enemigo);
            controladorEnemigos.AgregarEnemigo(resultado.Enemigo);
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
        } else if (Input.GetKeyDown(KeyCode.Escape))
        {
            AlternarPausa();
        }
    }
}

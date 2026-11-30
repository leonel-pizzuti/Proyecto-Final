using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

using IncrementalExplosions.Economia;
using IncrementalExplosions.Enemigos;
using IncrementalExplosions.Explosiones;
using IncrementalExplosions.Jugadores;
using IncrementalExplosions.Monedas;
using IncrementalExplosions.Nucleo;
using IncrementalExplosions.Partida;
using IncrementalExplosions.Persistencia;
using IncrementalExplosions.Trivia;
using IncrementalExplosions.UI;

namespace IncrementalExplosions.Aplicacion
{
    public class ControladorJuegoUnity : MonoBehaviour
    {
        private const int CantidadPreguntasTrivia = 50;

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
        private ControladorAparicion controladorAparicion;
        private ControladorRondas controladorRondas;
        private ControladorEnemigos controladorEnemigos;
        private ControladorAparicionEnemigos controladorAparicionEnemigos;
        private ControladorExplosiones controladorExplosiones;
        private IFabricaMonedaUnity fabricaMonedaBronce;
        private IFabricaMonedaUnity fabricaMonedaPlata;
        private IFabricaMonedaUnity fabricaMonedaOro;
        private GeneradorBotin generadorBotin;
        private Jugador jugador;
        private PresentadorJugador presentadorJugador;
        private VistaJugador vistaJugador;
        private PresentadorRonda presentadorRonda;
        private MejorasPartida mejoras;
        private Tienda tienda;
        private PresentadorTienda presentadorTienda;
        private VistaTienda vistaTienda;
        private ProgresionImpuestos progresionImpuestos;
        private ControladorPartida controladorPartida;
        private GestorGuardadoPartida gestorGuardado;
        private PresentadorMenu presentadorMenu;
        private PresentadorTrivia presentadorTrivia;
        private ServicioTriviaJuego servicioTriviaJuego;
        private GestorPausa gestorPausa;
        private EntradaJugadorUnity entradaJugador;
        private bool partidaIniciada;
        private bool partidaFinalizadaGuardada;
        private bool cargandoPreguntas;

        private void Start()
        {
            CrearMundo();
            CrearJugador();
            progresionImpuestos = new ProgresionImpuestos(
                impuestoBase,
                factorAumentoImpuesto,
                rondasEntreImpuestos
            );
            CrearTienda();
            CrearControladorExplosiones();

            GeneradorDiablos generadorDiablos = CrearGeneradorDiablos();
            CatalogoEnemigos catalogoEnemigos = CrearCatalogoEnemigos(generadorDiablos);
            controladorAparicionEnemigos = new ControladorAparicionEnemigos(
                catalogoEnemigos,
                controladorAparicion,
                controladorEntidades,
                controladorEnemigos,
                generadorBotin,
                generadorDiablos,
                () => controladorRondas.NumeroRonda
            );

            CrearServicioGuardado();
            CrearTrivia();
            CrearControladorPartida();
            CrearMenus();
            presentadorMenu.Mostrar();
        }

        private void OnDestroy()
        {
            GuardarPartidaEnPausa();

            if (controladorRondas != null)
            {
                controladorRondas.AlIniciarHorda -= controladorAparicionEnemigos.IniciarHorda;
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

            if (gestorPausa.EstaPausado)
            {
                return;
            }

            if (controladorPartida.PermiteEntradaJugador)
            {
                entradaJugador.Procesar();
            }

            controladorPartida.Actualizar(Time.deltaTime);
            controladorMonedas.ActualizarAnimaciones(Time.deltaTime);
            presentadorRonda.ActualizarVista();
            controladorPartida.ActualizarVista();

            if (controladorPartida.EstaFinalizada && !partidaFinalizadaGuardada)
            {
                gestorGuardado.Eliminar();
                partidaFinalizadaGuardada = true;
            }
        }

        private void CrearMundo()
        {
            grilla = new Grilla();
            controladorEntidades = new ControladorEntidades(grilla);
            controladorMonedas = new ControladorMonedas();
            controladorAparicion = new ControladorAparicion(grilla);
            controladorEnemigos = new ControladorEnemigos();
            fabricaMonedaBronce = new FabricaMonedaBronceUnity();
            fabricaMonedaPlata = new FabricaMonedaPlataUnity();
            fabricaMonedaOro = new FabricaMonedaOroUnity();
            generadorBotin = new GeneradorBotin(new ControladorBotin(grilla), controladorMonedas);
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
            mejoras = new MejorasPartida(
                new MejoraRadio(radioExplosion, incrementoRadioExplosion, 120, 1.6, 4),
                new MejoraTiempo(duracionRonda, incrementoTiempoRonda, 100, 1.35, 10),
                new MejoraVelocidad(
                    intervaloExplosion,
                    reduccionIntervaloExplosion,
                    intervaloMinimoExplosion,
                    110,
                    1.4,
                    8
                ),
                new MejoraDanio(danioExplosion, incrementoDanioExplosion, 140, 1.4, 9),
                new MejoraSuerte(suerteBase, incrementoSuerte, suerteMaxima, 120, 1.4, 8)
            );

            tienda = new Tienda(new List<Mejora>
            {
                mejoras.Radio,
                mejoras.Tiempo,
                mejoras.Velocidad,
                mejoras.Danio,
                mejoras.Suerte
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

        private void CrearControladorExplosiones()
        {
            controladorExplosiones = new ControladorExplosiones(
                grilla,
                () => presentadorJugador.ObtenerPosicion(),
                mejoras,
                new ConfiguracionExplosiones(
                    duracionExplosion,
                    prefabBloqueExplosion,
                    intervaloMinimoExplosion,
                    radioExplosionBoss,
                    danioExplosionBoss,
                    prefabExplosionBoss
                )
            );
        }

        private GeneradorDiablos CrearGeneradorDiablos()
        {
            IFabricaEnemigoUnity fabricaDiablo = new FabricaEnemigoDiabloUnity(
                vidaEnemigoDiablo,
                velocidadEnemigoDiablo,
                prefabEnemigoDiablo,
                fabricaMonedaPlata
            );

            return new GeneradorDiablos(
                fabricaDiablo,
                controladorAparicion,
                controladorEntidades,
                controladorEnemigos,
                generadorBotin,
                new ColaGeneracionDiablos()
            );
        }

        private CatalogoEnemigos CrearCatalogoEnemigos(GeneradorDiablos generadorDiablos)
        {
            return new CatalogoEnemigos(new List<IFabricaEnemigoUnity>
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
                    posicion => generadorBotin.GenerarAlrededor(posicion, 2, fabricaMonedaOro, 4)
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
                    generadorDiablos.Encolar
                ),
                new FabricaEnemigoBossUnity(
                    vidaEnemigoBoss,
                    velocidadEnemigoBoss,
                    prefabEnemigoBoss,
                    posicion => controladorExplosiones.EncolarExplosionBoss(posicion)
                )
            });
        }

        private void CrearServicioGuardado()
        {
        ServicioPartidaGuardada servicioPartidaGuardada = new ServicioPartidaGuardada(
            new RepositorioPartidaPlayerPrefs(),
            jugador,
            tienda,
            progresionImpuestos,
            rondaFinal
        );

        gestorGuardado = new GestorGuardadoPartida(
            servicioPartidaGuardada,
                () => partidaIniciada,
                () => controladorPartida != null && controladorPartida.EstaFinalizada,
                () => controladorRondas.NumeroRonda,
                () => controladorPartida != null && controladorPartida.EstaEnTienda,
                rondaFinal
            );
        }

        private void CrearTrivia()
        {
            CargadorPreguntasTrivia cargadorPreguntasTrivia = new CargadorPreguntasTrivia();
            BancoPreguntasTrivia bancoPreguntasTrivia = cargadorPreguntasTrivia.Cargar();
            VistaTrivia vistaTrivia = new VistaTrivia();
            presentadorTrivia = new PresentadorTrivia(
                bancoPreguntasTrivia,
                jugador,
                vistaTrivia
            );

            servicioTriviaJuego = new ServicioTriviaJuego(
                cargadorPreguntasTrivia,
                ProveedorPreguntasOpenAI.CrearDesdeRecursos(),
                presentadorTrivia,
                CantidadPreguntasTrivia
            );
        }

        private void CrearControladorPartida()
        {
            ProgresionRondas progresion = new ProgresionRondas(
                () => mejoras.Tiempo.ValorActual,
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
                ActualizarCombate
            );
            FaseTienda faseTienda = new FaseTienda(presentadorTienda, gestorGuardado.GuardarSiguienteRonda);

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

            controladorRondas.AlIniciarHorda += controladorAparicionEnemigos.IniciarHorda;
            controladorRondas.AlIniciarRonda += IniciarRonda;
        }

        private void CrearMenus()
        {
            presentadorMenu = new PresentadorMenu(
                new VistaMenu(),
                () => gestorGuardado.HayPartidaGuardada,
                IniciarNuevaPartida,
                ContinuarPartidaGuardada
            );
            gestorPausa = new GestorPausa(new VistaPausa(), VolverAlMenuPrincipal);
            entradaJugador = new EntradaJugadorUnity(() => vistaJugador, gestorPausa.Alternar);
        }

        private void ActualizarCombate(float deltaTiempo)
        {
            controladorExplosiones.Actualizar(deltaTiempo);
            controladorAparicionEnemigos.ProcesarGeneracionDiablos();
        }

        private void IniciarNuevaPartida()
        {
            if (cargandoPreguntas)
            {
                return;
            }

            if (!servicioTriviaJuego.EstaConfigurado)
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

            yield return servicioTriviaJuego.ActualizarBanco();

            cargandoPreguntas = false;
            ComenzarNuevaPartida();
        }

        private void ComenzarNuevaPartida()
        {
            gestorGuardado.Eliminar();
            jugador.RestaurarDinero(0);

            foreach (Mejora mejora in tienda.Mejoras)
            {
                mejora.EstablecerNivel(0);
            }

            IniciarPartida(1);
        }

        private void ContinuarPartidaGuardada()
        {
            if (!gestorGuardado.IntentarRestaurar(out int rondaActual))
            {
                presentadorMenu.MostrarError("No se pudo cargar la partida guardada.");
                return;
            }

            IniciarPartida(rondaActual);
        }

        private void IniciarPartida(int rondaActual)
        {
            gestorPausa.Reanudar();
            controladorExplosiones.Reiniciar();
            controladorAparicionEnemigos.Limpiar();
            PrepararJugador();
            presentadorMenu.Ocultar();
            partidaIniciada = true;
            partidaFinalizadaGuardada = false;
            controladorPartida.Iniciar(rondaActual);
        }

        private void GuardarPartidaDespuesDeCompra(int _)
        {
            gestorGuardado.GuardarSiguienteRonda();
        }

        private void GuardarPartidaEnPausa()
        {
            gestorGuardado?.GuardarEnPausa();
        }

        private void ReiniciarPartida()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        private void VolverAlMenuPrincipal()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        private void IniciarRonda(int _)
        {
            controladorExplosiones.ReiniciarTemporizador();
            jugador.IniciarRonda();
            gestorGuardado.GuardarRondaActual();
        }
    }
}

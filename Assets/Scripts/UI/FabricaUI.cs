using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace IncrementalExplosions.UI
{
    public static class FabricaUI
    {
        private const float GrosorMarco = 22f;
        private const float MargenContenido = 46f;
        private const int LadoTexturaMadera = 128;

        private static readonly Color ColorTextoBoton = new Color(0.1f, 0.07f, 0.04f, 1f);
        private static readonly Color ColorTextoTitulo = new Color(0.97f, 0.93f, 0.78f, 1f);

        private static Canvas lienzo;
        private static EventSystem evento;
        private static Font fuente;
        private static Texture2D texturaMadera;
        private static Texture2D texturaPaisaje;
        private static Sprite spritePaisaje;
        private static Sprite spriteBoton;
        private static Sprite spriteFlecha;

        public static Canvas ObtenerLienzo()
        {
            if (lienzo != null)
            {
                return lienzo;
            }

            lienzo = UnityEngine.Object.FindObjectOfType<Canvas>();

            if (lienzo == null)
            {
                GameObject objeto = new GameObject("LienzoUI");
                lienzo = objeto.AddComponent<Canvas>();
                lienzo.renderMode = RenderMode.ScreenSpaceOverlay;
                lienzo.sortingOrder = 100;

                CanvasScaler escalador = objeto.AddComponent<CanvasScaler>();
                escalador.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                escalador.referenceResolution = new Vector2(1280f, 720f);
                escalador.matchWidthOrHeight = 0.5f;

                objeto.AddComponent<GraphicRaycaster>();
            }

            AsegurarEventSystem();
            return lienzo;
        }

        public static GameObject CrearPanel(string titulo, float ancho, float alto)
        {
            GameObject raiz = CrearContenedor("Ventana " + titulo, ObtenerLienzo().transform);
            Estirar(raiz.GetComponent<RectTransform>());

            GameObject oscurecimiento = CrearImagen("Fondo", raiz.transform, new Color(0f, 0f, 0f, 0.55f));
            Estirar(oscurecimiento.GetComponent<RectTransform>());

            GameObject marcoOscuro = CrearImagen("MarcoOscuro", raiz.transform, new Color(0.12f, 0.06f, 0.03f, 1f));
            ConfigurarRectCentrada(
                marcoOscuro.GetComponent<RectTransform>(),
                ancho + 12f,
                alto + 12f,
                new Vector2(5f, -7f)
            );

            GameObject panel = CrearContenedor("Panel", raiz.transform);
            ConfigurarRectCentrada(panel.GetComponent<RectTransform>(), ancho, alto, Vector2.zero);

            RawImage madera = panel.AddComponent<RawImage>();
            madera.texture = ObtenerTexturaMadera();
            madera.uvRect = new Rect(0f, 0f, ancho / LadoTexturaMadera, alto / LadoTexturaMadera);
            madera.raycastTarget = true;

            GameObject bordeInterior = CrearImagen("BordeInterior", panel.transform, new Color(0.16f, 0.09f, 0.04f, 1f));
            EstirarConMargen(bordeInterior.GetComponent<RectTransform>(), GrosorMarco - 4f);

            GameObject interior = CrearImagen("Interior", panel.transform, Color.white);
            EstirarConMargen(interior.GetComponent<RectTransform>(), GrosorMarco);

            Image imagenInterior = interior.GetComponent<Image>();
            imagenInterior.sprite = ObtenerSpritePaisaje();
            imagenInterior.type = Image.Type.Simple;
            imagenInterior.preserveAspect = false;
            imagenInterior.raycastTarget = false;

            GameObject velo = CrearImagen("VeloInterior", panel.transform, new Color(1f, 0.98f, 0.9f, 0.22f));
            EstirarConMargen(velo.GetComponent<RectTransform>(), GrosorMarco);
            velo.GetComponent<Image>().raycastTarget = false;

            AgregarClavosMarco(panel.transform, ancho, alto);

            GameObject contenido = new GameObject("Contenido", typeof(RectTransform));
            contenido.transform.SetParent(panel.transform, false);

            RectTransform rectContenido = contenido.GetComponent<RectTransform>();
            rectContenido.anchorMin = Vector2.zero;
            rectContenido.anchorMax = Vector2.one;
            rectContenido.offsetMin = new Vector2(MargenContenido, MargenContenido);
            rectContenido.offsetMax = new Vector2(-MargenContenido, -MargenContenido);

            CrearCartelTitulo(raiz.transform, titulo, alto);

            return raiz;
        }

        public static Transform ObtenerContenido(GameObject ventana)
        {
            return ventana.transform.Find("Panel/Contenido");
        }

        public static Text CrearTexto(Transform padre,
                                      string texto,
                                      int tamano,
                                      FontStyle estilo,
                                      TextAnchor alineacion,
                                      Color? color = null)
        {
            GameObject objeto = new GameObject("Texto");
            objeto.transform.SetParent(padre, false);

            Text textoUI = objeto.AddComponent<Text>();
            textoUI.text = texto;
            textoUI.font = ObtenerFuente();
            textoUI.fontSize = tamano;
            textoUI.fontStyle = estilo;
            textoUI.alignment = alineacion;
            textoUI.color = color ?? Color.white;
            textoUI.horizontalOverflow = HorizontalWrapMode.Wrap;
            textoUI.verticalOverflow = VerticalWrapMode.Overflow;
            textoUI.raycastTarget = false;

            return textoUI;
        }

        public static Button CrearBoton(Transform padre,
                                        string texto,
                                        Action accion,
                                        float altura,
                                        bool interactuable)
        {
            GameObject objeto = new GameObject("Boton " + texto);
            objeto.transform.SetParent(padre, false);

            Image imagen = objeto.AddComponent<Image>();
            imagen.sprite = ObtenerSpriteBoton();
            imagen.type = Image.Type.Sliced;
            imagen.color = Color.white;

            Shadow sombraBoton = objeto.AddComponent<Shadow>();
            sombraBoton.effectColor = new Color(0f, 0f, 0f, 0.35f);
            sombraBoton.effectDistance = new Vector2(2f, -3f);

            Button boton = objeto.AddComponent<Button>();
            boton.targetGraphic = imagen;
            boton.interactable = interactuable;
            ConfigurarColores(boton);

            string textoMayusculas = string.IsNullOrEmpty(texto) ? string.Empty : texto.ToUpperInvariant();
            int tamanoFuente = textoMayusculas.Length > 34 ? 15 : 18;

            Text textoUI = CrearTexto(
                objeto.transform,
                textoMayusculas,
                tamanoFuente,
                FontStyle.Bold,
                TextAnchor.MiddleCenter,
                ColorTextoBoton
            );

            RectTransform rectTexto = textoUI.rectTransform;
            Estirar(rectTexto);
            rectTexto.offsetMin = new Vector2(12f, 4f);
            rectTexto.offsetMax = new Vector2(-12f, -4f);

            textoUI.resizeTextForBestFit = true;
            textoUI.resizeTextMinSize = 10;
            textoUI.resizeTextMaxSize = tamanoFuente;
            textoUI.horizontalOverflow = HorizontalWrapMode.Wrap;
            textoUI.verticalOverflow = VerticalWrapMode.Truncate;

            AgregarIndicadorSeleccion(objeto);

            boton.onClick.AddListener(() => accion());

            return boton;
        }

        public static GameObject CrearContenedor(string nombre, Transform padre)
        {
            GameObject objeto = new GameObject(nombre, typeof(RectTransform));
            objeto.transform.SetParent(padre, false);
            return objeto;
        }

        public static void Destruir(GameObject objeto)
        {
            if (objeto == null)
            {
                return;
            }

            objeto.SetActive(false);
            UnityEngine.Object.Destroy(objeto);
        }

        private static void CrearCartelTitulo(Transform padre, string titulo, float altoPanel)
        {
            string tituloMayusculas = string.IsNullOrEmpty(titulo) ? string.Empty : titulo.ToUpperInvariant();
            float anchoCartel = Mathf.Clamp(tituloMayusculas.Length * 17f + 90f, 230f, 470f);
            const float altoCartel = 58f;

            GameObject marcoCartel = CrearImagen("MarcoCartel", padre, new Color(0.12f, 0.06f, 0.03f, 1f));
            RectTransform rectMarcoCartel = marcoCartel.GetComponent<RectTransform>();
            rectMarcoCartel.anchorMin = new Vector2(0.5f, 0.5f);
            rectMarcoCartel.anchorMax = new Vector2(0.5f, 0.5f);
            rectMarcoCartel.pivot = new Vector2(0.5f, 0.5f);
            rectMarcoCartel.sizeDelta = new Vector2(anchoCartel + 10f, altoCartel + 10f);
            rectMarcoCartel.anchoredPosition = new Vector2(0f, altoPanel * 0.5f - 2f);
            marcoCartel.GetComponent<Image>().raycastTarget = false;

            GameObject cartel = CrearContenedor("CartelTitulo", padre);
            RectTransform rectCartel = cartel.GetComponent<RectTransform>();
            rectCartel.anchorMin = new Vector2(0.5f, 0.5f);
            rectCartel.anchorMax = new Vector2(0.5f, 0.5f);
            rectCartel.pivot = new Vector2(0.5f, 0.5f);
            rectCartel.sizeDelta = new Vector2(anchoCartel, altoCartel);
            rectCartel.anchoredPosition = new Vector2(0f, altoPanel * 0.5f);

            RawImage madera = cartel.AddComponent<RawImage>();
            madera.texture = ObtenerTexturaMadera();
            madera.uvRect = new Rect(0f, 0f, anchoCartel / LadoTexturaMadera, altoCartel / LadoTexturaMadera);
            madera.raycastTarget = false;

            Shadow sombraCartel = cartel.AddComponent<Shadow>();
            sombraCartel.effectColor = new Color(0f, 0f, 0f, 0.45f);
            sombraCartel.effectDistance = new Vector2(4f, -6f);

            Text texto = CrearTexto(
                cartel.transform,
                tituloMayusculas,
                26,
                FontStyle.Bold,
                TextAnchor.MiddleCenter,
                ColorTextoTitulo
            );

            Estirar(texto.rectTransform);
            texto.horizontalOverflow = HorizontalWrapMode.Overflow;
            texto.verticalOverflow = VerticalWrapMode.Overflow;

            Outline contorno = texto.gameObject.AddComponent<Outline>();
            contorno.effectColor = new Color(0.07f, 0.04f, 0.02f, 1f);
            contorno.effectDistance = new Vector2(2f, 2f);

            Shadow sombraTexto = texto.gameObject.AddComponent<Shadow>();
            sombraTexto.effectColor = new Color(0f, 0f, 0f, 0.6f);
            sombraTexto.effectDistance = new Vector2(2f, -3f);
        }

        private static void AgregarClavosMarco(Transform panel, float ancho, float alto)
        {
            float x = ancho * 0.5f - 9f;
            float y = alto * 0.5f - 9f;
            Color colorClavo = new Color(0.25f, 0.14f, 0.06f, 1f);

            CrearClavo(panel, new Vector2(-x, y), colorClavo);
            CrearClavo(panel, new Vector2(x, y), colorClavo);
            CrearClavo(panel, new Vector2(-x, -y), colorClavo);
            CrearClavo(panel, new Vector2(x, -y), colorClavo);
        }

        private static void CrearClavo(Transform padre, Vector2 posicion, Color color)
        {
            GameObject clavo = CrearImagen("Clavo", padre, color);
            RectTransform rect = clavo.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(8f, 8f);
            rect.anchoredPosition = posicion;
        }

        private static void AgregarIndicadorSeleccion(GameObject boton)
        {
            GameObject izquierda = CrearFlecha(boton.transform, true);
            GameObject derecha = CrearFlecha(boton.transform, false);

            izquierda.SetActive(false);
            derecha.SetActive(false);

            EventTrigger trigger = boton.AddComponent<EventTrigger>();

            EventTrigger.Entry alSeleccionar = new EventTrigger.Entry();
            alSeleccionar.eventID = EventTriggerType.Select;
            alSeleccionar.callback.AddListener(_ =>
            {
                izquierda.SetActive(true);
                derecha.SetActive(true);
            });
            trigger.triggers.Add(alSeleccionar);

            EventTrigger.Entry alDeseleccionar = new EventTrigger.Entry();
            alDeseleccionar.eventID = EventTriggerType.Deselect;
            alDeseleccionar.callback.AddListener(_ =>
            {
                izquierda.SetActive(false);
                derecha.SetActive(false);
            });
            trigger.triggers.Add(alDeseleccionar);
        }

        private static GameObject CrearFlecha(Transform padre, bool izquierda)
        {
            GameObject flecha = new GameObject(izquierda ? "FlechaIzquierda" : "FlechaDerecha");
            flecha.transform.SetParent(padre, false);

            Image imagen = flecha.AddComponent<Image>();
            imagen.sprite = ObtenerSpriteFlecha();
            imagen.color = new Color(0.97f, 0.93f, 0.78f, 1f);
            imagen.raycastTarget = false;

            RectTransform rect = flecha.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(izquierda ? 0f : 1f, 0.5f);
            rect.anchorMax = new Vector2(izquierda ? 0f : 1f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(12f, 16f);
            rect.anchoredPosition = new Vector2(izquierda ? 16f : -16f, 0f);

            if (izquierda)
            {
                rect.localScale = new Vector3(-1f, 1f, 1f);
            }

            return flecha;
        }

        private static GameObject CrearImagen(string nombre, Transform padre, Color color)
        {
            GameObject objeto = new GameObject(nombre);
            objeto.transform.SetParent(padre, false);

            Image imagen = objeto.AddComponent<Image>();
            imagen.color = color;

            return objeto;
        }

        private static void ConfigurarRectCentrada(RectTransform rect, float ancho, float alto, Vector2 posicion)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(ancho, alto);
            rect.anchoredPosition = posicion;
        }

        private static void Estirar(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static void EstirarConMargen(RectTransform rect, float margen)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(margen, margen);
            rect.offsetMax = new Vector2(-margen, -margen);
        }

        private static Font ObtenerFuente()
        {
            if (fuente == null)
            {
                fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            return fuente;
        }

        private static void AsegurarEventSystem()
        {
            if (evento != null)
            {
                return;
            }

            evento = UnityEngine.Object.FindObjectOfType<EventSystem>();

            if (evento != null)
            {
                return;
            }

            GameObject objeto = new GameObject("EventSystem");
            evento = objeto.AddComponent<EventSystem>();
            objeto.AddComponent<StandaloneInputModule>();
        }

        private static void ConfigurarColores(Button boton)
        {
            ColorBlock colores = boton.colors;
            colores.normalColor = new Color(0.91f, 0.82f, 0.66f, 1f);
            colores.highlightedColor = new Color(0.78f, 0.86f, 1f, 1f);
            colores.pressedColor = new Color(0.55f, 0.68f, 0.92f, 1f);
            colores.selectedColor = new Color(0.28f, 0.5f, 0.9f, 1f);
            colores.disabledColor = new Color(0.55f, 0.5f, 0.45f, 0.55f);
            colores.colorMultiplier = 1f;
            colores.fadeDuration = 0.08f;
            boton.colors = colores;
        }

        private static Texture2D ObtenerTexturaMadera()
        {
            if (texturaMadera != null)
            {
                return texturaMadera;
            }

            int ancho = LadoTexturaMadera;
            int alto = LadoTexturaMadera;

            Texture2D textura = new Texture2D(ancho, alto, TextureFormat.RGBA32, false);
            textura.wrapMode = TextureWrapMode.Repeat;
            textura.filterMode = FilterMode.Point;

            Color32 baseA = new Color32(198, 134, 72, 255);
            Color32 baseB = new Color32(180, 116, 60, 255);
            Color32 baseC = new Color32(212, 150, 88, 255);
            Color32 veta = new Color32(150, 92, 44, 255);
            Color32 vetaOscura = new Color32(116, 70, 32, 255);
            Color32 junta = new Color32(86, 50, 22, 255);

            Color32[] pixeles = new Color32[ancho * alto];
            System.Random random = new System.Random(2024);

            for (int y = 0; y < alto; y++)
            {
                int tablon = y / 32;
                Color32 colorBase = tablon % 3 == 0 ? baseA : (tablon % 3 == 1 ? baseB : baseC);

                for (int x = 0; x < ancho; x++)
                {
                    Color32 color = colorBase;

                    if (random.Next(0, 22) == 0)
                    {
                        color = veta;
                    }
                    else if (random.Next(0, 60) == 0)
                    {
                        color = vetaOscura;
                    }

                    if ((x + tablon * 17) % 41 == 0)
                    {
                        color = vetaOscura;
                    }

                    pixeles[y * ancho + x] = color;
                }
            }

            for (int y = 0; y < alto; y += 32)
            {
                for (int x = 0; x < ancho; x++)
                {
                    pixeles[y * ancho + x] = junta;

                    if (y + 1 < alto)
                    {
                        pixeles[(y + 1) * ancho + x] = new Color32(138, 84, 40, 255);
                    }
                }
            }

            for (int tablon = 0; tablon < alto / 32; tablon++)
            {
                int desplazamiento = tablon % 2 == 0 ? 32 : 96;
                int xJunta = desplazamiento % ancho;

                for (int y = tablon * 32; y < (tablon + 1) * 32 && y < alto; y++)
                {
                    pixeles[y * ancho + xJunta] = junta;
                }
            }

            textura.SetPixels32(pixeles);
            textura.Apply();
            texturaMadera = textura;

            return texturaMadera;
        }

        private static Sprite ObtenerSpritePaisaje()
        {
            if (spritePaisaje != null)
            {
                return spritePaisaje;
            }

            if (texturaPaisaje == null)
            {
                texturaPaisaje = CrearTexturaPaisaje();
            }

            spritePaisaje = Sprite.Create(
                texturaPaisaje,
                new Rect(0f, 0f, texturaPaisaje.width, texturaPaisaje.height),
                new Vector2(0.5f, 0.5f),
                100f
            );

            return spritePaisaje;
        }

        private static Texture2D CrearTexturaPaisaje()
        {
            const int ancho = 384;
            const int alto = 216;

            Texture2D textura = new Texture2D(ancho, alto, TextureFormat.RGBA32, false);
            textura.wrapMode = TextureWrapMode.Clamp;
            textura.filterMode = FilterMode.Point;

            Color32 cieloAlto = new Color32(247, 241, 219, 255);
            Color32 cieloBajo = new Color32(233, 226, 197, 255);
            Color32 colinaLejos = new Color32(172, 198, 140, 255);
            Color32 colinaMedia = new Color32(142, 180, 108, 255);
            Color32 colinaCerca = new Color32(116, 160, 88, 255);
            Color32 pasto = new Color32(96, 142, 72, 255);
            Color32 pastoOscuro = new Color32(74, 114, 56, 255);
            Color32 tronco = new Color32(110, 70, 38, 255);
            Color32 troncoOscuro = new Color32(78, 48, 26, 255);
            Color32 copaOscura = new Color32(58, 104, 52, 255);
            Color32 copaMedia = new Color32(78, 130, 66, 255);
            Color32 copaClara = new Color32(108, 156, 84, 255);
            Color32 gazeboPared = new Color32(226, 212, 180, 255);
            Color32 gazeboTecho = new Color32(152, 100, 56, 255);
            Color32 gazeboDetalle = new Color32(118, 78, 42, 255);

            Color32[] pixeles = new Color32[ancho * alto];

            for (int y = 0; y < alto; y++)
            {
                float t = (float)y / (alto - 1);
                Color32 colorCielo = Mezclar(cieloBajo, cieloAlto, t);

                for (int x = 0; x < ancho; x++)
                {
                    pixeles[y * ancho + x] = colorCielo;
                }
            }

            for (int x = 0; x < ancho; x++)
            {
                int h1 = 96 + (int)(16f * Mathf.Sin(x * 0.018f) + 7f * Mathf.Sin(x * 0.05f + 1.3f));

                for (int y = 0; y <= h1 && y < alto; y++)
                {
                    pixeles[y * ancho + x] = colinaLejos;
                }

                int h2 = 84 + (int)(18f * Mathf.Sin(x * 0.014f + 2.1f) + 6f * Mathf.Sin(x * 0.061f));

                for (int y = 0; y <= h2 && y < alto; y++)
                {
                    pixeles[y * ancho + x] = colinaMedia;
                }

                int h3 = 72 + (int)(12f * Mathf.Sin(x * 0.031f + 4f));

                for (int y = 0; y <= h3 && y < alto; y++)
                {
                    pixeles[y * ancho + x] = colinaCerca;
                }

                int h4 = 62 + (int)(7f * Mathf.Sin(x * 0.05f + 0.7f));

                for (int y = 0; y <= h4 && y < alto; y++)
                {
                    pixeles[y * ancho + x] = pasto;
                }
            }

            System.Random random = new System.Random(77);

            for (int i = 0; i < 260; i++)
            {
                int x = random.Next(0, ancho);
                int y = random.Next(0, 60);
                int largo = random.Next(2, 5);

                for (int j = 0; j < largo && y + j < alto; j++)
                {
                    pixeles[(y + j) * ancho + x] = pastoOscuro;
                }
            }

            int arbolX = 68;
            int arbolBaseY = 58;
            int troncoAncho = 9;
            int troncoAlto = 54;

            for (int y = arbolBaseY; y < arbolBaseY + troncoAlto && y < alto; y++)
            {
                for (int x = arbolX - troncoAncho / 2; x <= arbolX + troncoAncho / 2; x++)
                {
                    if (x < 0 || x >= ancho)
                    {
                        continue;
                    }

                    pixeles[y * ancho + x] = x < arbolX ? tronco : troncoOscuro;
                }
            }

            DibujarCirculo(pixeles, ancho, alto, arbolX, arbolBaseY + troncoAlto + 14, 34, copaOscura);
            DibujarCirculo(pixeles, ancho, alto, arbolX - 22, arbolBaseY + troncoAlto + 28, 24, copaMedia);
            DibujarCirculo(pixeles, ancho, alto, arbolX + 24, arbolBaseY + troncoAlto + 24, 26, copaMedia);
            DibujarCirculo(pixeles, ancho, alto, arbolX, arbolBaseY + troncoAlto + 44, 23, copaClara);

            int gazeboX = 306;
            int gazeboBaseY = 58;
            int anchoGazebo = 52;
            int altoPared = 22;

            for (int y = gazeboBaseY; y < gazeboBaseY + altoPared && y < alto; y++)
            {
                for (int x = gazeboX - anchoGazebo / 2; x <= gazeboX + anchoGazebo / 2; x++)
                {
                    if (x < 0 || x >= ancho)
                    {
                        continue;
                    }

                    pixeles[y * ancho + x] = (x + y) % 7 == 0 ? gazeboDetalle : gazeboPared;
                }
            }

            for (int i = 0; i < 24; i++)
            {
                int y = gazeboBaseY + altoPared + i;
                int mitad = (i * anchoGazebo / 48) + 1;

                for (int x = gazeboX - mitad; x <= gazeboX + mitad; x++)
                {
                    if (x < 0 || x >= ancho || y < 0 || y >= alto)
                    {
                        continue;
                    }

                    pixeles[y * ancho + x] = gazeboTecho;
                }
            }

            for (int p = -1; p <= 1; p += 2)
            {
                int x = gazeboX + p * (anchoGazebo / 2 - 4);

                for (int y = gazeboBaseY; y < gazeboBaseY + altoPared; y++)
                {
                    if (x < 0 || x >= ancho || y < 0 || y >= alto)
                    {
                        continue;
                    }

                    pixeles[y * ancho + x] = gazeboDetalle;
                }
            }

            textura.SetPixels32(pixeles);
            textura.Apply();

            return textura;
        }

        private static void DibujarCirculo(Color32[] pixeles,
                                           int ancho,
                                           int alto,
                                           int centroX,
                                           int centroY,
                                           int radio,
                                           Color32 color)
        {
            int radioCuadrado = radio * radio;

            for (int y = centroY - radio; y <= centroY + radio; y++)
            {
                if (y < 0 || y >= alto)
                {
                    continue;
                }

                for (int x = centroX - radio; x <= centroX + radio; x++)
                {
                    if (x < 0 || x >= ancho)
                    {
                        continue;
                    }

                    int dx = x - centroX;
                    int dy = y - centroY;

                    if (dx * dx + dy * dy <= radioCuadrado)
                    {
                        pixeles[y * ancho + x] = color;
                    }
                }
            }
        }

        private static Color32 Mezclar(Color32 a, Color32 b, float t)
        {
            t = Mathf.Clamp01(t);

            return new Color32(
                (byte)Mathf.RoundToInt(a.r + (b.r - a.r) * t),
                (byte)Mathf.RoundToInt(a.g + (b.g - a.g) * t),
                (byte)Mathf.RoundToInt(a.b + (b.b - a.b) * t),
                (byte)Mathf.RoundToInt(a.a + (b.a - a.a) * t)
            );
        }

        private static Sprite ObtenerSpriteFlecha()
        {
            if (spriteFlecha != null)
            {
                return spriteFlecha;
            }

            const int ancho = 12;
            const int alto = 16;

            Texture2D textura = new Texture2D(ancho, alto, TextureFormat.RGBA32, false);
            textura.wrapMode = TextureWrapMode.Clamp;
            textura.filterMode = FilterMode.Point;

            Color32 visible = new Color32(255, 255, 255, 255);
            Color32 transparente = new Color32(0, 0, 0, 0);
            Color32[] pixeles = new Color32[ancho * alto];

            float mitadAlto = (alto - 1) * 0.5f;

            for (int y = 0; y < alto; y++)
            {
                float t = 1f - Mathf.Abs(y - mitadAlto) / mitadAlto;
                int anchoFila = Mathf.Max(1, Mathf.RoundToInt(t * (ancho - 1)) + 1);

                for (int x = 0; x < ancho; x++)
                {
                    pixeles[y * ancho + x] = x < anchoFila ? visible : transparente;
                }
            }

            textura.SetPixels32(pixeles);
            textura.Apply();

            spriteFlecha = Sprite.Create(
                textura,
                new Rect(0f, 0f, ancho, alto),
                new Vector2(0.5f, 0.5f),
                100f
            );

            return spriteFlecha;
        }

        private static Sprite ObtenerSpriteBoton()
        {
            if (spriteBoton != null)
            {
                return spriteBoton;
            }

            const int lado = 32;

            Texture2D textura = new Texture2D(lado, lado, TextureFormat.RGBA32, false);
            textura.wrapMode = TextureWrapMode.Clamp;
            textura.filterMode = FilterMode.Point;

            Color32 transparente = new Color32(0, 0, 0, 0);
            Color32 borde = new Color32(22, 15, 9, 255);
            Color32 bordeInterior = new Color32(74, 50, 28, 255);
            Color32 relleno = new Color32(246, 238, 219, 255);
            Color32 brillo = new Color32(255, 252, 244, 255);
            Color32 sombra = new Color32(214, 198, 170, 255);

            Color32[] pixeles = new Color32[lado * lado];

            for (int y = 0; y < lado; y++)
            {
                for (int x = 0; x < lado; x++)
                {
                    int bordeX = Mathf.Min(x, lado - 1 - x);
                    int bordeY = Mathf.Min(y, lado - 1 - y);

                    if (bordeX + bordeY < 4)
                    {
                        pixeles[y * lado + x] = transparente;
                        continue;
                    }

                    bool enBorde = bordeX < 4 || bordeY < 4;
                    bool enBordeInterior = bordeX < 6 || bordeY < 6;

                    if (enBorde)
                    {
                        pixeles[y * lado + x] = borde;
                    }
                    else if (enBordeInterior)
                    {
                        pixeles[y * lado + x] = bordeInterior;
                    }
                    else if (y >= lado - 10 && y <= lado - 8)
                    {
                        pixeles[y * lado + x] = brillo;
                    }
                    else if (y <= 7)
                    {
                        pixeles[y * lado + x] = sombra;
                    }
                    else
                    {
                        pixeles[y * lado + x] = relleno;
                    }
                }
            }

            textura.SetPixels32(pixeles);
            textura.Apply();

            spriteBoton = Sprite.Create(
                textura,
                new Rect(0f, 0f, lado, lado),
                new Vector2(0.5f, 0.5f),
                100f,
                0,
                SpriteMeshType.FullRect,
                new Vector4(7f, 7f, 7f, 7f)
            );

            return spriteBoton;
        }
    }
}

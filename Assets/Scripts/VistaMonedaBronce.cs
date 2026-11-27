using UnityEngine;

public class VistaMonedaBronce : VistaMoneda
{
    private const float AlturaBase = 0.18f;
    private const float AmplitudSalto = 0.07f;
    private const float VelocidadGiro = 150f;
    private const float VelocidadSalto = 3f;

    private static readonly Font Fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    private static readonly Material MaterialCuerpo = CrearMaterial(new Color(0.66f, 0.44f, 0.16f), 0.35f);
    private static readonly Material MaterialCara = CrearMaterial(new Color(0.86f, 0.52f, 0.18f), 0.5f);

    private readonly Transform transformMoneda;
    private readonly float fase;
    private Vector3 posicionBase;
    private float tiempo;

    public VistaMonedaBronce(Transform transformMoneda)
    {
        this.transformMoneda = transformMoneda;
        fase = Random.Range(0f, Mathf.PI * 2f);

        CrearCilindro("Cuerpo", new Vector3(0.85f, 0.05f, 0.85f), Vector3.zero, MaterialCuerpo);
        CrearSimbolo();
    }

    public override void ActualizarVista(Posicion posicion)
    {
        posicionBase = new Vector3(posicion.X, AlturaBase, posicion.Y);
        transformMoneda.position = posicionBase;
    }

    public override void ActualizarAnimacion(float deltaTiempo)
    {
        tiempo += deltaTiempo;
        transformMoneda.rotation = Quaternion.Euler(0f, tiempo * VelocidadGiro, 0f);

        float altura = AlturaBase + Mathf.Sin(tiempo * VelocidadSalto + fase) * AmplitudSalto;
        transformMoneda.position = new Vector3(posicionBase.x, altura, posicionBase.z);
    }

    public override void Destruir()
    {
        Object.Destroy(transformMoneda.gameObject);
    }

    private void CrearCilindro(string nombre, Vector3 escala, Vector3 posicion, Material material)
    {
        GameObject cilindro = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cilindro.name = nombre;
        cilindro.transform.SetParent(transformMoneda, false);
        cilindro.transform.localScale = escala;
        cilindro.transform.localPosition = posicion;
        cilindro.GetComponent<Renderer>().sharedMaterial = material;
    }

    private void CrearSimbolo()
    {
        GameObject simbolo = new GameObject("Simbolo");
        simbolo.transform.SetParent(transformMoneda, false);
        simbolo.transform.localPosition = new Vector3(0f, 0.069f, 0f);
        simbolo.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

        TextMesh texto = simbolo.AddComponent<TextMesh>();
        texto.text = "$";
        texto.font = Fuente;
        texto.fontSize = 60;
        texto.characterSize = 0.14f;
        texto.anchor = TextAnchor.MiddleCenter;
        texto.alignment = TextAlignment.Center;
        texto.color = new Color(0.24f, 0.12f, 0.03f);
    }

    private static Material CrearMaterial(Color color, float suavidad)
    {
        Material material = new Material(Shader.Find("Standard"));
        material.color = color;
        material.SetFloat("_Metallic", 0.6f);
        material.SetFloat("_Glossiness", suavidad);
        return material;
    }
}

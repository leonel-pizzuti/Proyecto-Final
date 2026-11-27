using System;
using System.Collections.Generic;
using UnityEngine;

public class CargadorPreguntasTrivia
{
    private const string RutaBanco = "trivia_preguntas";

    public BancoPreguntasTrivia Cargar()
    {
        TextAsset archivo = Resources.Load<TextAsset>(RutaBanco);

        BancoPreguntasJson banco = JsonUtility.FromJson<BancoPreguntasJson>(archivo.text);
        List<PreguntaTrivia> preguntas = new List<PreguntaTrivia>();

        foreach (PreguntaTriviaJson pregunta in banco.preguntas)
        {
            PreguntaTrivia preguntaValida = Convertir(pregunta);

            preguntas.Add(preguntaValida);
        }

        return new BancoPreguntasTrivia(preguntas);
    }

    private static PreguntaTrivia Convertir(PreguntaTriviaJson pregunta)
    {
        return new PreguntaTrivia(
            pregunta.texto,
            pregunta.opciones,
            pregunta.indiceCorrecto,
            pregunta.ronda
        );
    }
}

[Serializable]
public class BancoPreguntasJson
{
    public PreguntaTriviaJson[] preguntas;
}

[Serializable]
public class PreguntaTriviaJson
{
    public string texto;
    public string[] opciones;
    public int indiceCorrecto;
    public int ronda;
}

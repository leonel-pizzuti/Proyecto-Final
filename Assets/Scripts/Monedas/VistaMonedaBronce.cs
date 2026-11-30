using UnityEngine;

namespace IncrementalExplosions.Monedas
{
    public class VistaMonedaBronce : VistaMoneda
    {
        private static readonly Material MaterialCuerpo = CrearMaterial(
            new Color(0.66f, 0.44f, 0.16f),
            0.35f
        );

        public VistaMonedaBronce(Transform transformMoneda) : base(
            transformMoneda,
            MaterialCuerpo,
            new Color(0.24f, 0.12f, 0.03f))
        {
        }
    }
}
